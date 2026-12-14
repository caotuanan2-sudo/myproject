using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Chat.Shared;

namespace Chat.Client
{
    public sealed class ChatClient
    {
        private TcpClient _tcp;
        private StreamReader _reader;
        private StreamWriter _writer;
        private readonly SemaphoreSlim _writeLock = new SemaphoreSlim(1, 1);
        private Task _receiveTask;
        private volatile bool _connected;
        public string LastConnectionError { get; private set; }
        public bool IsConnected { get { return _connected; } }
        public string UserName { get; private set; }
        public event Action<ChatMessage> MessageReceived;
        public event Action<string> ErrorReceived;
        public event Action<string> ConnectionClosed;

        public async Task<bool> ConnectAsync(string host, int port, string userName, string password)
        {
            if (_connected) throw new InvalidOperationException("Client đã kết nối.");
            LastConnectionError = null;
            _tcp = new TcpClient();
            try
            {
                await _tcp.ConnectAsync(host, port).ConfigureAwait(false);
                _tcp.NoDelay = true;
                var stream = _tcp.GetStream();
                _reader = new StreamReader(stream, new UTF8Encoding(false), false, 1024, true);
                _writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true, NewLine = "\n" };
                await WriteAsync(new ChatMessage
                {
                    Type = MessageTypes.Login,
                    Sender = userName,
                    Password = password
                }).ConfigureAwait(false);
                var line = await _reader.ReadLineAsync().ConfigureAwait(false);
                if (line == null) throw new IOException("Server đã đóng kết nối.");
                var response = ChatProtocol.Deserialize(line);
                if (response.Type != MessageTypes.LoginResult || !response.Success)
                { LastConnectionError = response.Text; await CloseTransportAsync().ConfigureAwait(false); return false; }
                UserName = userName;
                _connected = true;
                _receiveTask = Task.Run((Func<Task>)ReceiveLoopAsync);
                return true;
            }
            catch
            {
                await CloseTransportAsync().ConfigureAwait(false);
                throw;
            }
        }

        public static async Task<string> RegisterAccountAsync(string host, int port, string userName, string password)
        {
            using (var tcp = new TcpClient())
            {
                await tcp.ConnectAsync(host, port).ConfigureAwait(false);
                tcp.NoDelay = true;
                using (var reader = new StreamReader(tcp.GetStream(), new UTF8Encoding(false), false, 1024, true))
                using (var writer = new StreamWriter(tcp.GetStream(), new UTF8Encoding(false)) { AutoFlush = true, NewLine = "\n" })
                {
                    var request = new ChatMessage { Type = MessageTypes.Register, Sender = userName, Password = password };
                    await writer.WriteLineAsync(ChatProtocol.Serialize(request)).ConfigureAwait(false);
                    var line = await reader.ReadLineAsync().ConfigureAwait(false);
                    if (line == null) return "Server đã đóng kết nối.";
                    var response = ChatProtocol.Deserialize(line);
                    if (response.Type != MessageTypes.LoginResult || !response.Success)
                        return response.Text ?? "Không thể tạo tài khoản.";
                    return null;
                }
            }
        }

        public Task SendChatAsync(string text)
        {
            if (!_connected) throw new InvalidOperationException("Chưa kết nối đến server.");
            return WriteAsync(new ChatMessage { Type = MessageTypes.Chat, Text = text });
        }

        public Task SendPrivateAsync(string recipient, string text)
        {
            if (!_connected) throw new InvalidOperationException("Chưa kết nối đến server.");
            return WriteAsync(new ChatMessage { Type = MessageTypes.Private, Recipient = recipient, Text = text });
        }

        public async Task AcknowledgePrivateAsync(string messageId)
        {
            if (!_connected || string.IsNullOrWhiteSpace(messageId)) return;
            try { await WriteAsync(new ChatMessage { Type = MessageTypes.PrivateAck, Id = messageId }).ConfigureAwait(false); }
            catch { }
        }

        public Task CreateGroupAsync(string room)
        { return SendRoomCommandAsync(MessageTypes.CreateGroup, room); }

        public Task JoinGroupAsync(string room)
        { return SendRoomCommandAsync(MessageTypes.JoinGroup, room); }

        public Task LeaveGroupAsync(string room)
        { return SendRoomCommandAsync(MessageTypes.LeaveGroup, room); }

        public Task SendGroupChatAsync(string room, string text)
        {
            if (!_connected) throw new InvalidOperationException("Chưa kết nối đến server.");
            return WriteAsync(new ChatMessage { Type = MessageTypes.GroupChat, Room = room, Text = text });
        }

        private Task SendRoomCommandAsync(string type, string room)
        {
            if (!_connected) throw new InvalidOperationException("Chưa kết nối đến server.");
            return WriteAsync(new ChatMessage { Type = type, Room = room });
        }

        private async Task WriteAsync(ChatMessage message)
        {
            await _writeLock.WaitAsync().ConfigureAwait(false);
            try { if (_writer == null) throw new IOException("Kết nối đã đóng."); await _writer.WriteLineAsync(ChatProtocol.Serialize(message)).ConfigureAwait(false); }
            finally { _writeLock.Release(); }
        }

        private async Task ReceiveLoopAsync()
        {
            string reason = "Kết nối đến server đã đóng.";
            try
            {
                string line;
                while (_connected && (line = await _reader.ReadLineAsync().ConfigureAwait(false)) != null)
                {
                    try { MessageReceived?.Invoke(ChatProtocol.Deserialize(line)); }
                    catch (Exception ex) { ErrorReceived?.Invoke("Không đọc được thông điệp: " + ex.Message); }
                }
            }
            catch (Exception ex) { reason = "Mất kết nối đến server: " + ex.Message; }
            finally
            {
                var wasConnected = _connected; _connected = false;
                await CloseTransportAsync().ConfigureAwait(false);
                if (wasConnected) ConnectionClosed?.Invoke(reason);
            }
        }

        public async Task DisconnectAsync()
        {
            var wasConnected = _connected; _connected = false;
            await CloseTransportAsync().ConfigureAwait(false);
            if (wasConnected && _receiveTask != null) { try { await _receiveTask.ConfigureAwait(false); } catch { } }
        }

        public Task DisposeAsync() { return DisconnectAsync(); }

        private async Task CloseTransportAsync()
        {
            await Task.Yield();
            try { _writer?.Dispose(); } catch { }
            try { _reader?.Dispose(); } catch { }
            try { _tcp?.Close(); } catch { }
            _writer = null; _reader = null; _tcp = null;
        }
    }
}
