using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;
using Bài_tập_nhóm_lập_trình_mạng.UI;
using Chat.Client;
using Chat.Shared;

namespace Bài_tập_nhóm_lập_trình_mạng
{
    public partial class Form1 : Form
    {
        private enum ConversationMode { Public, Private, Group }

        private readonly ChatClient _client = new ChatClient();
        private readonly Icon _appIcon;
        private readonly List<ChatMessage> _publicHistory = new List<ChatMessage>();
        private readonly Dictionary<string, List<ChatMessage>> _privateHistory = new Dictionary<string, List<ChatMessage>>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, List<ChatMessage>> _groupHistory = new Dictionary<string, List<ChatMessage>>(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _joinedGroups = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private bool _closing;

        public Form1()
        {
            InitializeComponent();
            passwordBox.InnerTextBox.UseSystemPasswordChar = true;

            _appIcon = ChatTheme.CreateAppIcon();
            Icon = _appIcon;

            WireUiEvents();
            WireClientEvents();
            SetConnected(false);
        }

        private void WireUiEvents()
        {
            connectButton.Click += ConnectButton_Click;
            registerButton.Click += RegisterButton_Click;
            sendButton.Click += SendButton_Click;
            clearButton.Click += (s, e) => ClearCurrentHistory();
            usersControl.UserSelected += name =>
            {
                conversationModeBox.SelectedIndex = (int)ConversationMode.Private;
                conversationTargetBox.Text = name;
                conversationTargetBox.FocusInput();
            };
            usersControl.GroupSelected += async (name, isJoined) =>
            {
                conversationModeBox.SelectedIndex = (int)ConversationMode.Group;
                conversationTargetBox.Text = name;
                if (isJoined) RefreshConversation();
                else await JoinGroupAsync();
            };
            conversationModeBox.SelectedIndexChanged += (s, e) => RefreshConversation();
            conversationTargetBox.InputTextChanged += (s, e) => UpdateConversationHeader();
            createGroupButton.Click += async (s, e) => await CreateGroupAsync();
            joinGroupButton.Click += async (s, e) => await JoinGroupAsync();
            leaveGroupButton.Click += async (s, e) => await LeaveGroupAsync();

            hostBox.InputKeyDown += ConnectionInput_KeyDown;
            portBox.InputKeyDown += ConnectionInput_KeyDown;
            nameBox.InputKeyDown += ConnectionInput_KeyDown;
            passwordBox.InputKeyDown += ConnectionInput_KeyDown;

            messageBox.InputKeyDown += MessageBox_KeyDown;
            messageBox.InputTextChanged += (s, e) =>
            {
                UpdateCharCounter();
                UpdateSendButtonState();
            };

            chatFeed.EntryCountChanged += (s, e) =>
            {
                clearButton.Enabled = chatFeed.EntryCount > 0;
            };

            topPanel.Paint += TopPanel_Paint;
            roomHeaderPanel.Paint += RoomHeaderPanel_Paint;
            inputPanel.Paint += InputPanel_Paint;
            brandLogoBox.Paint += BrandLogoBox_Paint;
        }

        private void WireClientEvents()
        {
            _client.MessageReceived += OnMessageReceived;
            _client.ConnectionClosed += OnConnectionClosed;
            _client.ErrorReceived += message =>
            {
                if (IsDisposed || _closing) return;
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => chatFeed.AddSystemMessage("Lỗi: " + message, isError: true)));
                }
                else
                {
                    chatFeed.AddSystemMessage("Lỗi: " + message, isError: true);
                }
            };
        }

        private void TopPanel_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(ChatTheme.HeaderBorder, 1f))
            {
                e.Graphics.DrawLine(pen, 0, topPanel.Height - 1, topPanel.Width, topPanel.Height - 1);
            }
        }

        private void RoomHeaderPanel_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(ChatTheme.Divider, 1f))
            {
                e.Graphics.DrawLine(pen, 0, roomHeaderPanel.Height - 1, roomHeaderPanel.Width, roomHeaderPanel.Height - 1);
            }
        }

        private void InputPanel_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(ChatTheme.Divider, 1f))
            {
                e.Graphics.DrawLine(pen, 0, 0, inputPanel.Width, 0);
            }
        }

        private void BrandLogoBox_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new RectangleF(0.5f, 0.5f, brandLogoBox.Width - 1.5f, brandLogoBox.Height - 1.5f);
            using (var bgPath = ChatTheme.CreateRoundedRect(rect, 8f))
            using (var bgBrush = new LinearGradientBrush(rect, ChatTheme.Primary, Color.FromArgb(79, 70, 229), 45f))
            {
                g.FillPath(bgBrush, bgPath);
            }

            using (var bubblePath = ChatTheme.CreateRoundedRect(new RectangleF(6.5f, 7.5f, 16.5f, 11.5f), 4f))
            using (var whiteBrush = new SolidBrush(Color.White))
            {
                g.FillPath(whiteBrush, bubblePath);
                g.FillPolygon(whiteBrush, new[]
                {
                    new PointF(10f, 18.5f),
                    new PointF(9f, 23f),
                    new PointF(14.5f, 18.5f)
                });
            }

            using (var dotBrush = new SolidBrush(ChatTheme.Primary))
            {
                g.FillEllipse(dotBrush, 9.5f, 12f, 2.2f, 2.2f);
                g.FillEllipse(dotBrush, 13.6f, 12f, 2.2f, 2.2f);
                g.FillEllipse(dotBrush, 17.7f, 12f, 2.2f, 2.2f);
            }
        }

        private void ConnectionInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                if (connectButton.Enabled)
                {
                    ConnectButton_Click(connectButton, EventArgs.Empty);
                }
            }
        }

        private async void ConnectButton_Click(object sender, EventArgs e)
        {
            if (_client.IsConnected)
            {
                await DisconnectAsync();
                return;
            }

            await ConnectToServerAsync();
        }

        private void RegisterButton_Click(object sender, EventArgs e)
        {
            if (_client.IsConnected) return;
            if (string.IsNullOrWhiteSpace(hostBox.Text))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ Server IP trước.", "Thiếu địa chỉ Server", MessageBoxButtons.OK, MessageBoxIcon.Information);
                hostBox.FocusInput();
                return;
            }
            if (!int.TryParse(portBox.Text.Trim(), out var port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Port phải nằm trong khoảng 1–65535.", "Port không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                portBox.FocusInput();
                return;
            }
            using (var form = new Chat.Client.CreateAccountForm(hostBox.Text.Trim(), port, nameBox.Text.Trim()))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    nameBox.Text = form.AccountName;
                    passwordBox.Clear();
                    passwordBox.FocusInput();
                }
            }
        }

        private async Task ConnectToServerAsync()
        {

            var host = hostBox.Text.Trim();
            if (host.Length == 0)
            {
                MessageBox.Show("Vui lòng nhập địa chỉ Server IP.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                hostBox.FocusInput();
                return;
            }

            if (!int.TryParse(portBox.Text.Trim(), out var port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Port phải nằm trong khoảng 1–65535.", "Port không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                portBox.FocusInput();
                return;
            }

            var name = nameBox.Text.Trim();
            if (name.Length < 2 || name.Length > 24)
            {
                MessageBox.Show("Tên cần có từ 2 đến 24 ký tự.", "Tên người dùng", MessageBoxButtons.OK, MessageBoxIcon.Information);
                nameBox.FocusInput();
                return;
            }

            var password = passwordBox.Text;
            if (password.Length == 0)
            {
                MessageBox.Show("Vui lòng nhập mật khẩu.", "Thiếu mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                passwordBox.FocusInput();
                return;
            }

            if (!name.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '-'))
            {
                MessageBox.Show("Tên chỉ được gồm chữ cái, chữ số, dấu gạch dưới (_) hoặc gạch ngang (-).", "Tên không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                nameBox.FocusInput();
                return;
            }

            SetConnecting(true);
            try
            {
                var accepted = await _client.ConnectAsync(host, port, name, password);
                if (!accepted)
                {
                    SetConnecting(false);
                    MessageBox.Show(_client.LastConnectionError ?? "Không thể xác thực tài khoản.", "Không thể đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    passwordBox.FocusInput();
                    return;
                }

                Text = "NET TALK — " + name;
                usersControl.CurrentUserName = name;
                SetConnected(true);
                conversationModeBox.SelectedIndex = (int)ConversationMode.Public;
                conversationTargetBox.Text = string.Empty;
                chatFeed.AddSystemMessage("Đã đăng nhập vào " + host + ":" + port);
                messageBox.FocusInput();
            }
            catch (SocketException ex)
            {
                chatFeed.AddSystemMessage("Không kết nối được: " + ex.Message, isError: true);
                SetConnecting(false);
            }
            catch (Exception ex)
            {
                chatFeed.AddSystemMessage("Kết nối thất bại: " + ex.Message, isError: true);
                SetConnecting(false);
            }
        }

        private void OnMessageReceived(ChatMessage message)
        {
            if (IsDisposed || _closing) return;
            BeginInvoke(new Action(() =>
            {
                if (IsDisposed || _closing) return;
                if (message.Type == MessageTypes.GroupResult)
                {
                    HandleGroupResult(message);
                    return;
                }
                if (message.Type == MessageTypes.GroupList)
                {
                    _joinedGroups.Clear();
                    if (message.JoinedRooms != null) foreach (var room in message.JoinedRooms) _joinedGroups.Add(room);
                    usersControl.SetGroups(message.Rooms, message.JoinedRooms);
                    UpdateConversationHeader();
                    return;
                }
                if (message.Type == MessageTypes.UserList)
                {
                    UpdateUsers(message.Users);
                    return;
                }
                if (message.Type == MessageTypes.ContactList)
                {
                    usersControl.SetContacts(message.Users);
                    return;
                }

                if (message.Type == MessageTypes.System)
                {
                    chatFeed.AddSystemMessage(message.Text);
                    return;
                }
                if (message.Type == MessageTypes.Broadcast)
                {
                    chatFeed.AddBroadcastMessage(message.Text);
                    return;
                }

                if (message.Type == MessageTypes.Chat)
                {
                    _publicHistory.Add(message);
                    if (CurrentMode == ConversationMode.Public) DisplayChatMessage(message);
                    return;
                }
                if (message.Type == MessageTypes.Private || message.Type == MessageTypes.PrivateQueued)
                {
                    var peer = string.Equals(message.Sender, _client.UserName, StringComparison.OrdinalIgnoreCase) ? message.Recipient : message.Sender;
                    if (string.IsNullOrWhiteSpace(peer)) return;
                    var history = GetHistory(_privateHistory, peer);
                    if (string.IsNullOrEmpty(message.Id) || !history.Any(item => item.Id == message.Id)) history.Add(message);
                    if (message.IsOffline)
                    {
                        conversationModeBox.SelectedIndex = (int)ConversationMode.Private;
                        conversationTargetBox.Text = peer;
                        RefreshConversation();
                        var sentTime = message.SentAtUtc == DateTime.MinValue ? string.Empty : ", gửi lúc " + message.SentAtUtc.ToLocalTime().ToString("dd/MM HH:mm");
                        chatFeed.AddSystemMessage("Bạn nhận được tin nhắn ngoại tuyến từ " + peer + sentTime + ".");
                    }
                    else if (message.Type == MessageTypes.PrivateQueued)
                        chatFeed.AddSystemMessage("Tin nhắn đã được lưu và sẽ gửi khi " + peer + " đăng nhập.");
                    if (!message.IsOffline && CurrentMode == ConversationMode.Private && string.Equals(conversationTargetBox.Text.Trim(), peer, StringComparison.OrdinalIgnoreCase))
                        DisplayChatMessage(message);
                    if (message.Type == MessageTypes.Private && string.Equals(message.Recipient, _client.UserName, StringComparison.OrdinalIgnoreCase))
                        _ = _client.AcknowledgePrivateAsync(message.Id);
                    return;
                }
                if (message.Type == MessageTypes.GroupChat)
                {
                    if (string.IsNullOrWhiteSpace(message.Room)) return;
                    GetHistory(_groupHistory, message.Room).Add(message);
                    if (CurrentMode == ConversationMode.Group && string.Equals(conversationTargetBox.Text.Trim(), message.Room, StringComparison.OrdinalIgnoreCase))
                        DisplayChatMessage(message);
                }
            }));
        }

        private void OnConnectionClosed(string reason)
        {
            if (IsDisposed || _closing) return;
            BeginInvoke(new Action(() =>
            {
                if (IsDisposed || _closing) return;
                chatFeed.AddSystemMessage(reason, isError: true);
                SetConnected(false);
            }));
        }

        private async void SendButton_Click(object sender, EventArgs e)
        {
            await SendMessageAsync();
        }

        private async void MessageBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                await SendMessageAsync();
            }
        }

        private async Task SendMessageAsync()
        {
            var text = messageBox.Text.Trim();
            if (text.Length == 0 || !_client.IsConnected) return;
            if (CurrentMode == ConversationMode.Private && conversationTargetBox.Text.Trim().Length == 0)
            { chatFeed.AddSystemMessage("Chọn người nhận bằng cách bấm vào tên trong danh sách trực tuyến.", isError: true); return; }
            if (CurrentMode == ConversationMode.Group &&
                (conversationTargetBox.Text.Trim().Length == 0 || !_joinedGroups.Contains(conversationTargetBox.Text.Trim())))
            { chatFeed.AddSystemMessage("Hãy tạo hoặc tham gia phòng nhóm trước khi gửi tin.", isError: true); return; }
            messageBox.Clear();
            UpdateCharCounter();
            UpdateSendButtonState();
            try
            {
                if (CurrentMode == ConversationMode.Public)
                    await _client.SendChatAsync(text);
                else if (CurrentMode == ConversationMode.Private)
                {
                    var recipient = conversationTargetBox.Text.Trim();
                    await _client.SendPrivateAsync(recipient, text);
                }
                else
                {
                    var room = conversationTargetBox.Text.Trim();
                    await _client.SendGroupChatAsync(room, text);
                }
            }
            catch (Exception ex)
            {
                chatFeed.AddSystemMessage("Không gửi được tin nhắn: " + ex.Message, isError: true);
            }
        }

        private async Task DisconnectAsync()
        {
            await _client.DisconnectAsync();
            SetConnected(false);
            chatFeed.AddSystemMessage("Đã ngắt kết nối.");
        }

        private void SetConnecting(bool value)
        {
            connectButton.Enabled = !value;
            hostBox.Editable = !value;
            portBox.Editable = !value;
            nameBox.Editable = !value;
            passwordBox.Editable = !value;
            registerButton.Enabled = !value;
            statusPill.State = value ? ConnectionVisualState.Connecting : ConnectionVisualState.Disconnected;
            roomSubtitleLabel.Text = value ? "Đang kết nối tới máy chủ…" : "Chưa kết nối máy chủ";
        }

        private void SetConnected(bool value)
        {
            connectButton.Text = value ? "Ngắt kết nối" : "Đăng nhập";
            connectButton.IconKind = value ? ButtonIconKind.Disconnect : ButtonIconKind.Connect;
            connectButton.NormalColor = value ? ChatTheme.Danger : ChatTheme.Primary;
            connectButton.HoverColor = value ? ChatTheme.DangerHover : ChatTheme.PrimaryHover;
            connectButton.PressedColor = value ? ChatTheme.DangerPressed : ChatTheme.PrimaryPressed;
            connectButton.Enabled = true;

            hostBox.Editable = !value;
            portBox.Editable = !value;
            nameBox.Editable = !value;
            passwordBox.Editable = !value;
            registerButton.Enabled = !value;

            messageBox.Editable = value;
            messageBox.PlaceholderText = value
                ? "Nhập tin nhắn… (Enter để gửi, Shift+Enter xuống dòng)"
                : "Kết nối máy chủ để bắt đầu nhắn tin…";

            statusPill.State = value ? ConnectionVisualState.Connected : ConnectionVisualState.Disconnected;
            conversationModeBox.Enabled = value;
            conversationTargetBox.Editable = value;
            createGroupButton.Enabled = value;
            joinGroupButton.Enabled = value;
            leaveGroupButton.Enabled = value && CurrentMode == ConversationMode.Group &&
                _joinedGroups.Contains(conversationTargetBox.Text.Trim());
            UpdateSendButtonState();

            if (!value)
            {
                usersControl.SetUsers(null);
                usersControl.ClearGroups();
                usersControl.CurrentUserName = nameBox.Text.Trim();
                _joinedGroups.Clear();
                conversationTargetBox.Text = string.Empty;
                conversationModeBox.SelectedIndex = (int)ConversationMode.Public;
                roomSubtitleLabel.Text = "Chưa kết nối máy chủ";
                Text = "NET TALK — Chat Client";
            }

            UpdateConversationHeader();
        }

        private void UpdateSendButtonState()
        {
            sendButton.Enabled = _client.IsConnected && messageBox.Text.Trim().Length > 0;
        }

        private void UpdateCharCounter()
        {
            int len = messageBox.TextLength;
            charCountLabel.Text = len + " / 1000";
            if (len >= 980)
            {
                charCountLabel.ForeColor = ChatTheme.Danger;
            }
            else if (len >= 850)
            {
                charCountLabel.ForeColor = ChatTheme.ConnectingAmber;
            }
            else
            {
                charCountLabel.ForeColor = ChatTheme.TextMuted;
            }
        }

        private void UpdateUsers(List<string> users)
        {
            usersControl.SetUsers(users);
        }

        private ConversationMode CurrentMode
        {
            get { return (ConversationMode)Math.Max(0, conversationModeBox.SelectedIndex); }
        }

        private void RefreshConversation()
        {
            if (chatFeed == null) return;
            chatFeed.ClearEntries();
            UpdateConversationHeader();
            IEnumerable<ChatMessage> history = null;
            var target = conversationTargetBox.Text.Trim();
            if (CurrentMode == ConversationMode.Public) history = _publicHistory;
            else if (CurrentMode == ConversationMode.Private && target.Length > 0)
            { List<ChatMessage> items; if (_privateHistory.TryGetValue(target, out items)) history = items; }
            else if (CurrentMode == ConversationMode.Group && target.Length > 0)
            { List<ChatMessage> items; if (_groupHistory.TryGetValue(target, out items)) history = items; }
            if (history != null) foreach (var item in history) DisplayChatMessage(item);
        }

        private void UpdateConversationHeader()
        {
            if (roomTitleLabel == null) return;
            var target = conversationTargetBox.Text.Trim();
            if (CurrentMode == ConversationMode.Public)
            {
                roomTitleLabel.Text = "# Phòng chat chung";
                roomSubtitleLabel.Text = _client.IsConnected ? "Tin nhắn được phát đến mọi người đang trực tuyến" : "Chưa kết nối máy chủ";
            }
            else if (CurrentMode == ConversationMode.Private)
            {
                roomTitleLabel.Text = target.Length == 0 ? "Chat riêng" : "Chat riêng — " + target;
                roomSubtitleLabel.Text = target.Length == 0 ? "Bấm vào một thành viên trực tuyến để chọn người nhận" : "Chỉ bạn và người nhận thấy cuộc trò chuyện này";
            }
            else
            {
                roomTitleLabel.Text = target.Length == 0 ? "Phòng nhóm" : "# " + target;
                roomSubtitleLabel.Text = target.Length == 0 ? "Nhập tên phòng để tạo hoặc tham gia" :
                    (_joinedGroups.Contains(target) ? "Bạn đang ở trong phòng này" : "Tạo phòng mới hoặc tham gia phòng đã có");
            }
            createGroupButton.Enabled = _client.IsConnected;
            joinGroupButton.Enabled = _client.IsConnected;
            leaveGroupButton.Enabled = _client.IsConnected && CurrentMode == ConversationMode.Group && _joinedGroups.Contains(target);
        }

        private List<ChatMessage> GetHistory(Dictionary<string, List<ChatMessage>> histories, string key)
        {
            List<ChatMessage> items;
            if (!histories.TryGetValue(key, out items)) { items = new List<ChatMessage>(); histories.Add(key, items); }
            return items;
        }

        private void DisplayChatMessage(ChatMessage message)
        {
            bool isOwn = string.Equals(message.Sender, _client.UserName, StringComparison.OrdinalIgnoreCase);
            chatFeed.AddChatMessage(message.Sender, message.Text, isOwn);
        }

        private void HandleGroupResult(ChatMessage message)
        {
            chatFeed.AddSystemMessage(message.Text, isError: !message.Success);
            if (!message.Success) return;
            if (message.Action == "create" || message.Action == "join")
            {
                _joinedGroups.Add(message.Room);
                conversationModeBox.SelectedIndex = (int)ConversationMode.Group;
                conversationTargetBox.Text = message.Room;
                RefreshConversation();
            }
            else if (message.Action == "leave")
            {
                _joinedGroups.Remove(message.Room);
                RefreshConversation();
            }
        }

        private async Task CreateGroupAsync()
        {
            if (CurrentMode != ConversationMode.Group)
                conversationModeBox.SelectedIndex = (int)ConversationMode.Group;
            var room = conversationTargetBox.Text.Trim();
            if (room.Length == 0) { chatFeed.AddSystemMessage("Nhập tên phòng muốn tạo.", isError: true); return; }
            try { await _client.CreateGroupAsync(room); }
            catch (Exception ex) { chatFeed.AddSystemMessage("Không tạo được phòng: " + ex.Message, isError: true); }
        }

        private async Task JoinGroupAsync()
        {
            if (CurrentMode != ConversationMode.Group)
                conversationModeBox.SelectedIndex = (int)ConversationMode.Group;
            var room = conversationTargetBox.Text.Trim();
            if (room.Length == 0) { chatFeed.AddSystemMessage("Nhập tên phòng muốn tham gia.", isError: true); return; }
            try { await _client.JoinGroupAsync(room); }
            catch (Exception ex) { chatFeed.AddSystemMessage("Không tham gia được phòng: " + ex.Message, isError: true); }
        }

        private async Task LeaveGroupAsync()
        {
            var room = conversationTargetBox.Text.Trim();
            if (!_joinedGroups.Contains(room)) return;
            try { await _client.LeaveGroupAsync(room); }
            catch (Exception ex) { chatFeed.AddSystemMessage("Không rời được phòng: " + ex.Message, isError: true); }
        }

        private void ClearCurrentHistory()
        {
            var target = conversationTargetBox.Text.Trim();
            if (CurrentMode == ConversationMode.Public) _publicHistory.Clear();
            else if (CurrentMode == ConversationMode.Private && target.Length > 0) _privateHistory.Remove(target);
            else if (CurrentMode == ConversationMode.Group && target.Length > 0) _groupHistory.Remove(target);
            chatFeed.ClearEntries();
        }

        protected override async void OnFormClosing(FormClosingEventArgs e)
        {
            _closing = true;
            await _client.DisposeAsync();
            _appIcon?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
