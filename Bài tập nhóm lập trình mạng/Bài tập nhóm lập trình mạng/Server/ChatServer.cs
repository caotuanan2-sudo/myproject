using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using Chat.Shared;

namespace Chat.Server
{
    internal sealed class ChatServer
    {
        private readonly TcpListener _listener;
        private readonly object _gate = new object();
        private readonly Dictionary<string, ClientSession> _sessions = new Dictionary<string, ClientSession>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, ChatRoom> _rooms = new Dictionary<string, ChatRoom>(StringComparer.OrdinalIgnoreCase);
        private readonly ServerStore _store = new ServerStore();
        private volatile bool _stopping;

        public event Action<string> LogMessage;
        public event Action<List<string>> UsersChanged;

        public ChatServer(IPAddress address, int port) { _listener = new TcpListener(address, port); }

        public void Start()
        {
            _listener.Start();
            _stopping = false;
            WriteLog("Server dang lang nghe tai " + _listener.LocalEndpoint + ".");
            _ = AcceptClientsAsync();
        }

        public void Stop()
        {
            if (_stopping) return;
            _stopping = true;
            try { _listener.Stop(); } catch { }
            ClientSession[] sessions;
            lock (_gate) { sessions = _sessions.Values.ToArray(); _sessions.Clear(); }
            foreach (var session in sessions) session.Dispose();
            RaiseUsersChanged();
            WriteLog("Server da dung.");
        }

        public async Task<int> BroadcastAnnouncementAsync(string text)
        {
            var body = (text ?? string.Empty).Trim();
            if (body.Length == 0 || body.Length > 1000)
                throw new ArgumentException("Thông báo phải có từ 1 đến 1000 ký tự.", nameof(text));
            if (_stopping) throw new InvalidOperationException("Server hiện không hoạt động.");

            ClientSession[] recipients;
            lock (_gate) { recipients = _sessions.Values.ToArray(); }
            var message = new ChatMessage { Type = MessageTypes.Broadcast, Sender = "SERVER", Text = body };
            var delivered = 0;
            var sends = recipients.Select(async target =>
            {
                try
                {
                    await target.SendAsync(message).ConfigureAwait(false);
                    System.Threading.Interlocked.Increment(ref delivered);
                }
                catch { }
            });
            await Task.WhenAll(sends).ConfigureAwait(false);
            WriteLog("Server broadcast da gui toi " + delivered + "/" + recipients.Length + " Client.");
            return delivered;
        }

        private async Task AcceptClientsAsync()
        {
            try
            {
                while (!_stopping)
                {
                    TcpClient client;
                    try { client = await _listener.AcceptTcpClientAsync().ConfigureAwait(false); }
                    catch (SocketException) { if (_stopping) break; throw; }
                    catch (ObjectDisposedException) { if (_stopping) break; throw; }
                    WriteLog("Client moi tu " + client.Client.RemoteEndPoint + ".");
                    _ = Task.Run(() => HandleClientAsync(client));
                }
            }
            catch (Exception ex) { if (!_stopping) WriteLog("Loi Server: " + ex.Message); }
            finally { _stopping = true; try { _listener.Stop(); } catch { } }
        }

        private async Task HandleClientAsync(TcpClient client)
        {
            ClientSession session = null;
            var joined = false;
            try
            {
                session = new ClientSession(client);
                var firstLine = await session.ReadLineAsync().ConfigureAwait(false);
                if (firstLine == null) return;
                ChatMessage login;
                try { login = ChatProtocol.Deserialize(firstLine); }
                catch { await RejectAsync(session, "Du lieu dang nhap khong hop le.").ConfigureAwait(false); return; }
                if ((login.Type != MessageTypes.Login && login.Type != MessageTypes.Register) || !IsValidName(login.Sender))
                { await RejectAsync(session, "Tên cần có 2–24 ký tự chữ, số, dấu gạch ngang hoặc gạch dưới.").ConfigureAwait(false); return; }

                if (login.Type == MessageTypes.Register)
                {
                    string registrationError;
                    if (!_store.Register(login.Sender.Trim(), login.Password, out registrationError))
                    { await RejectAsync(session, registrationError).ConfigureAwait(false); return; }
                    await session.SendAsync(new ChatMessage { Type = MessageTypes.LoginResult, Success = true, Text = "Tài khoản đã được tạo. Hãy đăng nhập bằng tài khoản này." }).ConfigureAwait(false);
                    await BroadcastContactListsAsync().ConfigureAwait(false);
                    WriteLog("Da tao tai khoan " + login.Sender.Trim() + ".");
                    return;
                }
                else if (!_store.Authenticate(login.Sender.Trim(), login.Password))
                { await RejectAsync(session, "Tên tài khoản hoặc mật khẩu không đúng. Tài khoản mới cần được tạo trước.").ConfigureAwait(false); return; }

                lock (_gate)
                {
                    if (!_stopping && !_sessions.ContainsKey(login.Sender))
                    { session.UserName = login.Sender.Trim(); _sessions.Add(session.UserName, session); joined = true; }
                }
                if (!joined) { await RejectAsync(session, "Ten nguoi dung dang truc tuyen hoac khong hop le.").ConfigureAwait(false); return; }
                RaiseUsersChanged();
                await session.SendAsync(new ChatMessage { Type = MessageTypes.LoginResult, Success = true, Text = "Dang nhap thanh cong." }).ConfigureAwait(false);
                WriteLog(session.UserName + " da dang nhap.");
                await BroadcastAsync(new ChatMessage { Type = MessageTypes.System, Text = session.UserName + " đã tham gia phòng chat." }).ConfigureAwait(false);
                await SendUserListAsync().ConfigureAwait(false);
                await SendContactListAsync(session).ConfigureAwait(false);
                await SendGroupListAsync(session).ConfigureAwait(false);
                await DeliverPendingMessagesAsync(session).ConfigureAwait(false);

                string line;
                while (!_stopping && (line = await session.ReadLineAsync().ConfigureAwait(false)) != null)
                {
                    ChatMessage message;
                    try { message = ChatProtocol.Deserialize(line); }
                    catch { await session.SendAsync(new ChatMessage { Type = MessageTypes.System, Text = "Thông điệp không hợp lệ." }).ConfigureAwait(false); continue; }
                    if (message.Type == MessageTypes.Chat)
                    {
                        var body = (message.Text ?? string.Empty).Trim();
                        if (body.Length == 0 || body.Length > 1000)
                        { await session.SendAsync(new ChatMessage { Type = MessageTypes.System, Text = "Tin nhắn phải có từ 1 đến 1000 ký tự." }).ConfigureAwait(false); continue; }
                        await BroadcastAsync(new ChatMessage { Type = MessageTypes.Chat, Sender = session.UserName, Text = body }).ConfigureAwait(false);
                    }
                    else if (message.Type == MessageTypes.Private)
                        await HandlePrivateMessageAsync(session, message).ConfigureAwait(false);
                    else if (message.Type == MessageTypes.PrivateAck)
                    {
                        try { _store.AcknowledgePrivateMessage(session.UserName, message.Id); }
                        catch (Exception ex) { WriteLog("Khong xoa duoc tin da giao: " + ex.Message); }
                    }
                    else if (message.Type == MessageTypes.CreateGroup)
                        await HandleCreateGroupAsync(session, message.Room).ConfigureAwait(false);
                    else if (message.Type == MessageTypes.JoinGroup)
                        await HandleJoinGroupAsync(session, message.Room).ConfigureAwait(false);
                    else if (message.Type == MessageTypes.LeaveGroup)
                        await HandleLeaveGroupAsync(session, message.Room).ConfigureAwait(false);
                    else if (message.Type == MessageTypes.GroupChat)
                        await HandleGroupMessageAsync(session, message).ConfigureAwait(false);
                    else await SendSystemAsync(session, "Loại thông điệp chưa được hỗ trợ.").ConfigureAwait(false);
                }
            }
            catch (Exception ex) { if (!_stopping) WriteLog("Loi ket noi: " + ex.Message); }
            finally
            {
                if (session != null && joined)
                {
                    var removed = false;
                    lock (_gate)
                    {
                        ClientSession current;
                        if (_sessions.TryGetValue(session.UserName, out current) && ReferenceEquals(current, session))
                        { _sessions.Remove(session.UserName); removed = true; }
                    }
                    if (removed)
                    {
                        await RemoveFromGroupsAsync(session.UserName).ConfigureAwait(false);
                        RaiseUsersChanged();
                        WriteLog(session.UserName + " da roi phong chat.");
                        try
                        {
                            if (!_stopping)
                            {
                                await BroadcastAsync(new ChatMessage { Type = MessageTypes.System, Text = session.UserName + " đã rời phòng chat." }).ConfigureAwait(false);
                                await SendUserListAsync().ConfigureAwait(false);
                            }
                        }
                        catch { }
                    }
                }
                if (session != null) session.Dispose(); else client.Close();
            }
        }

        private static bool IsValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            name = name.Trim();
            return name.Length >= 2 && name.Length <= 24 && name.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '-');
        }

        private static bool IsValidRoomName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            name = name.Trim();
            return name.Length >= 2 && name.Length <= 32 && name.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '-');
        }

        private async Task HandlePrivateMessageAsync(ClientSession sender, ChatMessage request)
        {
            var recipientName = (request.Recipient ?? string.Empty).Trim();
            var body = (request.Text ?? string.Empty).Trim();
            if (!IsValidName(recipientName) || body.Length == 0 || body.Length > 1000)
            { await SendSystemAsync(sender, "Tên người nhận hoặc nội dung tin nhắn riêng không hợp lệ.").ConfigureAwait(false); return; }
            if (string.Equals(sender.UserName, recipientName, StringComparison.OrdinalIgnoreCase))
            { await SendSystemAsync(sender, "Bạn không thể gửi tin nhắn riêng cho chính mình.").ConfigureAwait(false); return; }
            if (!_store.AccountExists(recipientName))
            { await SendSystemAsync(sender, "Người nhận chưa có tài khoản trên Server.").ConfigureAwait(false); return; }

            ClientSession recipient;
            lock (_gate) { _sessions.TryGetValue(recipientName, out recipient); }

            var packet = new ChatMessage
            {
                Type = MessageTypes.Private,
                Id = Guid.NewGuid().ToString("N"),
                Sender = sender.UserName,
                Recipient = recipientName,
                Text = body,
                SentAtUtc = DateTime.UtcNow
            };
            if (recipient == null)
            {
                await QueueAndConfirmOfflineMessageAsync(sender, packet).ConfigureAwait(false);
                return;
            }
            try
            {
                await recipient.SendAsync(packet).ConfigureAwait(false);
            }
            catch
            {
                await QueueAndConfirmOfflineMessageAsync(sender, packet).ConfigureAwait(false);
                return;
            }
            try { await sender.SendAsync(packet).ConfigureAwait(false); } catch { }
        }

        private async Task QueueAndConfirmOfflineMessageAsync(ClientSession sender, ChatMessage packet)
        {
            try
            {
                _store.QueuePrivateMessage(new ServerStore.PendingMessage
                {
                    Id = packet.Id,
                    Sender = packet.Sender,
                    Recipient = packet.Recipient,
                    Text = packet.Text,
                    SentAtUtc = packet.SentAtUtc
                });
                await SendQueuedMessageAsync(sender, packet).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                await SendSystemAsync(sender, "Không lưu được tin nhắn ngoại tuyến: " + ex.Message).ConfigureAwait(false);
            }
        }

        private static async Task SendQueuedMessageAsync(ClientSession sender, ChatMessage packet)
        {
            await sender.SendAsync(new ChatMessage
            {
                Type = MessageTypes.PrivateQueued,
                Id = packet.Id,
                Sender = packet.Sender,
                Recipient = packet.Recipient,
                Text = packet.Text,
                SentAtUtc = packet.SentAtUtc
            }).ConfigureAwait(false);
        }

        private async Task DeliverPendingMessagesAsync(ClientSession recipient)
        {
            foreach (var pending in _store.GetPendingMessages(recipient.UserName))
            {
                await recipient.SendAsync(new ChatMessage
                {
                    Type = MessageTypes.Private,
                    Id = pending.Id,
                    Sender = pending.Sender,
                    Recipient = pending.Recipient,
                    Text = pending.Text,
                    SentAtUtc = pending.SentAtUtc,
                    IsOffline = true
                }).ConfigureAwait(false);
            }
        }

        private async Task HandleCreateGroupAsync(ClientSession creator, string requestedName)
        {
            var name = (requestedName ?? string.Empty).Trim();
            if (!IsValidRoomName(name))
            { await SendGroupResultAsync(creator, "create", name, false, "Tên phòng cần có 2–32 ký tự chữ, số, dấu gạch dưới hoặc gạch ngang.").ConfigureAwait(false); return; }

            ChatRoom room;
            lock (_gate)
            {
                if (_rooms.ContainsKey(name)) room = null;
                else { room = new ChatRoom(name); room.Members.Add(creator.UserName); _rooms.Add(name, room); }
            }
            if (room == null)
            { await SendGroupResultAsync(creator, "create", name, false, "Phòng đã tồn tại. Hãy chọn Tham gia để vào phòng đó.").ConfigureAwait(false); return; }
            await SendGroupResultAsync(creator, "create", name, true, "Đã tạo phòng " + name + " và thêm bạn vào phòng.").ConfigureAwait(false);
            await BroadcastAsync(new ChatMessage { Type = MessageTypes.System, Text = "Phòng nhóm " + name + " đã được tạo." }).ConfigureAwait(false);
            await BroadcastRoomAsync(room, new ChatMessage { Type = MessageTypes.System, Room = name, Text = creator.UserName + " đã tạo phòng nhóm." }).ConfigureAwait(false);
            await BroadcastGroupListsAsync().ConfigureAwait(false);
            WriteLog(creator.UserName + " created group " + name + ".");
        }

        private async Task HandleJoinGroupAsync(ClientSession member, string requestedName)
        {
            var name = (requestedName ?? string.Empty).Trim();
            ChatRoom room;
            lock (_gate)
            {
                if (_rooms.TryGetValue(name, out room)) room.Members.Add(member.UserName);
            }
            if (room == null)
            { await SendGroupResultAsync(member, "join", name, false, "Không tìm thấy phòng. Hãy kiểm tra tên hoặc tạo phòng mới.").ConfigureAwait(false); return; }
            await SendGroupResultAsync(member, "join", room.Name, true, "Đã tham gia phòng " + room.Name + ".").ConfigureAwait(false);
            await BroadcastRoomAsync(room, new ChatMessage { Type = MessageTypes.System, Room = room.Name, Text = member.UserName + " đã tham gia phòng nhóm." }).ConfigureAwait(false);
            await SendGroupListAsync(member).ConfigureAwait(false);
            WriteLog(member.UserName + " joined group " + room.Name + ".");
        }

        private async Task HandleLeaveGroupAsync(ClientSession member, string requestedName)
        {
            ChatRoom room;
            bool removed;
            lock (_gate)
            {
                removed = _rooms.TryGetValue(requestedName ?? string.Empty, out room) && room.Members.Remove(member.UserName);
            }
            if (!removed)
            { await SendGroupResultAsync(member, "leave", requestedName, false, "Bạn chưa tham gia phòng này.").ConfigureAwait(false); return; }
            await SendGroupResultAsync(member, "leave", room.Name, true, "Đã rời phòng " + room.Name + ".").ConfigureAwait(false);
            await BroadcastRoomAsync(room, new ChatMessage { Type = MessageTypes.System, Room = room.Name, Text = member.UserName + " đã rời phòng nhóm." }).ConfigureAwait(false);
            await SendGroupListAsync(member).ConfigureAwait(false);
            WriteLog(member.UserName + " left group " + room.Name + ".");
        }

        private async Task HandleGroupMessageAsync(ClientSession sender, ChatMessage request)
        {
            var body = (request.Text ?? string.Empty).Trim();
            if (body.Length == 0 || body.Length > 1000)
            { await SendSystemAsync(sender, "Tin nhắn phải có từ 1 đến 1000 ký tự.").ConfigureAwait(false); return; }
            ChatRoom room;
            lock (_gate)
            {
                if (!_rooms.TryGetValue(request.Room ?? string.Empty, out room) || !room.Members.Contains(sender.UserName)) room = null;
            }
            if (room == null)
            { await SendSystemAsync(sender, "Bạn cần tham gia phòng nhóm trước khi gửi tin.").ConfigureAwait(false); return; }
            await BroadcastRoomAsync(room, new ChatMessage { Type = MessageTypes.GroupChat, Sender = sender.UserName, Room = room.Name, Text = body }).ConfigureAwait(false);
        }

        private async Task RemoveFromGroupsAsync(string userName)
        {
            ChatRoom[] changed;
            lock (_gate)
            {
                changed = _rooms.Values.Where(room => room.Members.Remove(userName)).ToArray();
            }
            foreach (var room in changed)
            {
                await BroadcastRoomAsync(room, new ChatMessage { Type = MessageTypes.System, Room = room.Name, Text = userName + " đã ngắt kết nối khỏi phòng nhóm." }).ConfigureAwait(false);
            }
        }

        private async Task BroadcastRoomAsync(ChatRoom room, ChatMessage message)
        {
            ClientSession[] recipients;
            lock (_gate) { recipients = room.Members.Select(name => { ClientSession found; return _sessions.TryGetValue(name, out found) ? found : null; }).Where(session => session != null).ToArray(); }
            var sends = recipients.Select(async target => { try { await target.SendAsync(message).ConfigureAwait(false); } catch { } });
            await Task.WhenAll(sends).ConfigureAwait(false);
        }

        private static Task SendSystemAsync(ClientSession session, string text)
        { return session.SendAsync(new ChatMessage { Type = MessageTypes.System, Text = text }); }

        private static Task SendGroupResultAsync(ClientSession session, string action, string room, bool success, string text)
        { return session.SendAsync(new ChatMessage { Type = MessageTypes.GroupResult, Action = action, Room = room, Success = success, Text = text }); }

        private Task SendGroupListAsync(ClientSession session)
        {
            List<string> rooms;
            List<string> joinedRooms;
            lock (_gate)
            {
                rooms = _rooms.Values.Select(room => room.Name).OrderBy(name => name, StringComparer.OrdinalIgnoreCase).ToList();
                joinedRooms = _rooms.Values.Where(room => room.Members.Contains(session.UserName)).Select(room => room.Name).OrderBy(name => name, StringComparer.OrdinalIgnoreCase).ToList();
            }
            return session.SendAsync(new ChatMessage { Type = MessageTypes.GroupList, Rooms = rooms, JoinedRooms = joinedRooms });
        }

        private async Task BroadcastGroupListsAsync()
        {
            ClientSession[] sessions;
            lock (_gate) { sessions = _sessions.Values.ToArray(); }
            await Task.WhenAll(sessions.Select(SendGroupListAsync)).ConfigureAwait(false);
        }

        private Task SendContactListAsync(ClientSession session)
        {
            return session.SendAsync(new ChatMessage { Type = MessageTypes.ContactList, Users = _store.GetAccountNames() });
        }

        private async Task BroadcastContactListsAsync()
        {
            ClientSession[] sessions;
            lock (_gate) { sessions = _sessions.Values.ToArray(); }
            await Task.WhenAll(sessions.Select(async session =>
            {
                try { await SendContactListAsync(session).ConfigureAwait(false); }
                catch { }
            })).ConfigureAwait(false);
        }

        private static async Task RejectAsync(ClientSession session, string reason)
        { await session.SendAsync(new ChatMessage { Type = MessageTypes.LoginResult, Success = false, Text = reason }).ConfigureAwait(false); }

        private async Task BroadcastAsync(ChatMessage message)
        {
            ClientSession[] recipients;
            lock (_gate) { recipients = _sessions.Values.ToArray(); }
            var sends = recipients.Select(async target => { try { await target.SendAsync(message).ConfigureAwait(false); } catch { } });
            await Task.WhenAll(sends).ConfigureAwait(false);
        }

        private async Task SendUserListAsync()
        {
            ClientSession[] recipients;
            List<string> users;
            lock (_gate) { recipients = _sessions.Values.ToArray(); users = _sessions.Keys.OrderBy(name => name, StringComparer.OrdinalIgnoreCase).ToList(); }
            var sends = recipients.Select(async target => { try { await target.SendAsync(new ChatMessage { Type = MessageTypes.UserList, Users = users }).ConfigureAwait(false); } catch { } });
            await Task.WhenAll(sends).ConfigureAwait(false);
        }

        private void RaiseUsersChanged()
        {
            List<string> users;
            lock (_gate) { users = _sessions.Keys.OrderBy(name => name, StringComparer.OrdinalIgnoreCase).ToList(); }
            UsersChanged?.Invoke(users);
        }

        private void WriteLog(string message) { LogMessage?.Invoke(DateTime.Now.ToString("HH:mm:ss") + "  " + message); }

        private sealed class ChatRoom
        {
            public ChatRoom(string name) { Name = name; Members = new HashSet<string>(StringComparer.OrdinalIgnoreCase); }
            public string Name { get; private set; }
            public HashSet<string> Members { get; private set; }
        }
    }
}
