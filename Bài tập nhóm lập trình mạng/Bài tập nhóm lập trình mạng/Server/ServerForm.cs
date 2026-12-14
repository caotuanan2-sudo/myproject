using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net;
using System.Windows.Forms;

namespace Chat.Server
{
    internal sealed class ServerForm : Form
    {
        private readonly Color _navy = Color.FromArgb(24, 38, 61);
        private readonly Color _blue = Color.FromArgb(51, 105, 196);
        private readonly Color _green = Color.FromArgb(30, 142, 95);
        private readonly Color _red = Color.FromArgb(196, 65, 65);
        private readonly TextBox _portBox;
        private readonly Button _startButton;
        private readonly Button _stopButton;
        private readonly Label _stateLabel;
        private readonly Label _countLabel;
        private readonly ListBox _usersList;
        private readonly RichTextBox _logBox;
        private readonly TextBox _broadcastBox;
        private readonly Button _broadcastButton;
        private ChatServer _server;

        public ServerForm()
        {
            Text = "NET TALK — Server Manager";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(940, 620);
            ClientSize = new Size(1080, 700);
            BackColor = Color.FromArgb(241, 245, 250);
            Font = new Font("Segoe UI", 9F);

            var header = new Panel { Dock = DockStyle.Top, Height = 88, BackColor = _navy, Padding = new Padding(26, 14, 24, 10) };
            var title = new Label { Text = "NET TALK  /  SERVER", AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI", 18F, FontStyle.Bold), Location = new Point(24, 14) };
            var subtitle = new Label { Text = "QUAN LY MAY CHU CHAT TCP", AutoSize = true, ForeColor = Color.FromArgb(186, 202, 224), Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(27, 53) };
            header.Controls.Add(title); header.Controls.Add(subtitle);

            var body = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(241, 245, 250) };
            var sidebar = BuildSidebar();
            var main = BuildMainPanel();
            body.Controls.Add(main); body.Controls.Add(sidebar);
            Controls.Add(body); Controls.Add(header);
            _portBox = (TextBox)Controls.Find("portBox", true)[0];
            _startButton = (Button)Controls.Find("startServerButton", true)[0];
            _stopButton = (Button)Controls.Find("stopServerButton", true)[0];
            _stateLabel = (Label)Controls.Find("stateLabel", true)[0];
            _countLabel = (Label)Controls.Find("countLabel", true)[0];
            _usersList = (ListBox)Controls.Find("usersList", true)[0];
            _logBox = (RichTextBox)Controls.Find("logBox", true)[0];
            _broadcastBox = (TextBox)Controls.Find("broadcastBox", true)[0];
            _broadcastButton = (Button)Controls.Find("broadcastButton", true)[0];

            _startButton.Click += StartButton_Click;
            _stopButton.Click += StopButton_Click;
            _broadcastButton.Click += BroadcastButton_Click;
            _broadcastBox.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    BroadcastButton_Click(_broadcastButton, EventArgs.Empty);
                }
            };
            Controls.Find("clearLogButton", true)[0].Click += (s, e) => _logBox.Clear();
            FormClosing += ServerForm_FormClosing;
            SetServerState(false);
            AddLog("San sang. Chon port va bat Server de cho Client ket noi.");
        }

        private Panel BuildSidebar()
        {
            var panel = new Panel { Dock = DockStyle.Left, Width = 320, BackColor = Color.White, Padding = new Padding(22) };
            panel.Controls.Add(new Label { Text = "CAU HINH SERVER", AutoSize = true, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = _navy, Location = new Point(22, 22) });
            panel.Controls.Add(new Label { Text = "Trang thai", AutoSize = true, ForeColor = Color.FromArgb(103, 117, 137), Location = new Point(22, 71) });
            panel.Controls.Add(new Label { Name = "stateLabel", Text = "●  DANG DUNG", AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = _red, Location = new Point(22, 94) });
            panel.Controls.Add(new Label { Text = "Dia chi lang nghe", AutoSize = true, ForeColor = Color.FromArgb(103, 117, 137), Location = new Point(22, 143) });
            var address = new TextBox { Text = "0.0.0.0", ReadOnly = true, Location = new Point(22, 166), Width = 254, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.FromArgb(246, 248, 251), Font = new Font("Segoe UI", 10F) };
            panel.Controls.Add(address);
            panel.Controls.Add(new Label { Text = "Port", AutoSize = true, ForeColor = Color.FromArgb(103, 117, 137), Location = new Point(22, 208) });
            panel.Controls.Add(new TextBox { Name = "portBox", Text = "5000", Location = new Point(22, 231), Width = 254, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10F), MaxLength = 5 });

            var start = new Button { Name = "startServerButton", Text = "BAT SERVER", Location = new Point(22, 278), Size = new Size(254, 42), FlatStyle = FlatStyle.Flat, BackColor = _blue, ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            start.FlatAppearance.BorderSize = 0;
            panel.Controls.Add(start);
            var stop = new Button { Name = "stopServerButton", Text = "DUNG SERVER", Location = new Point(22, 328), Size = new Size(254, 40), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(250, 250, 252), ForeColor = _red, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            stop.FlatAppearance.BorderColor = Color.FromArgb(225, 230, 237);
            panel.Controls.Add(stop);
            panel.Controls.Add(new Label { Text = "NGUOI DUNG TRUC TUYEN", AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = _navy, Location = new Point(22, 397) });
            panel.Controls.Add(new Label { Name = "countLabel", Text = "0", AutoSize = true, Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = _blue, Location = new Point(22, 422) });
            panel.Controls.Add(new ListBox { Name = "usersList", Location = new Point(22, 462), Size = new Size(254, 165), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, BorderStyle = BorderStyle.None, BackColor = Color.FromArgb(248, 250, 252), Font = new Font("Segoe UI", 10F), IntegralHeight = false });
            return panel;
        }

        private Panel BuildMainPanel()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(22), BackColor = Color.FromArgb(241, 245, 250) };
            var logBox = new RichTextBox { Name = "logBox", Dock = DockStyle.Fill, ReadOnly = true, BorderStyle = BorderStyle.None, BackColor = Color.White, ForeColor = Color.FromArgb(46, 58, 75), Font = new Font("Consolas", 10F), DetectUrls = false, WordWrap = true, Padding = new Padding(12) };
            var logHeader = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White };
            logHeader.Controls.Add(new Label { Text = "Nhat ky hoat dong", AutoSize = true, Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = _navy, Location = new Point(18, 17) });
            var clear = new Button { Name = "clearLogButton", Text = "Xoa nhat ky", Size = new Size(100, 30), Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(610, 13), FlatStyle = FlatStyle.Flat, BackColor = Color.White, ForeColor = _blue, Font = new Font("Segoe UI", 8.5F) };
            clear.FlatAppearance.BorderColor = Color.FromArgb(225, 230, 237);
            logHeader.Controls.Add(clear);
            var broadcastPanel = new Panel { Dock = DockStyle.Bottom, Height = 102, BackColor = Color.White, Padding = new Padding(16, 10, 16, 10) };
            broadcastPanel.Controls.Add(new Label { Text = "PHAT THONG BAO DEN TAT CA CLIENT", AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = _navy, Location = new Point(16, 10) });
            var broadcastInput = new TextBox { Name = "broadcastBox", MaxLength = 1000, Font = new Font("Segoe UI", 9F), Location = new Point(16, 39), Size = new Size(520, 30) };
            var broadcast = new Button { Name = "broadcastButton", Text = "GUI THONG BAO", Size = new Size(142, 32), FlatStyle = FlatStyle.Flat, BackColor = _blue, ForeColor = Color.White, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Cursor = Cursors.Hand, Enabled = false };
            broadcast.FlatAppearance.BorderSize = 0;
            broadcastPanel.Controls.Add(broadcastInput);
            broadcastPanel.Controls.Add(broadcast);
            Action layoutBroadcast = () =>
            {
                broadcast.Location = new Point(Math.Max(16, broadcastPanel.ClientSize.Width - 16 - broadcast.Width), 38);
                broadcastInput.Location = new Point(16, 39);
                broadcastInput.Size = new Size(Math.Max(120, broadcast.Left - 12 - broadcastInput.Left), 30);
            };
            broadcastPanel.Resize += (s, e) => layoutBroadcast();
            layoutBroadcast();
            panel.Controls.Add(logBox); panel.Controls.Add(logHeader); panel.Controls.Add(broadcastPanel);
            return panel;
        }

        private async void BroadcastButton_Click(object sender, EventArgs e)
        {
            if (_server == null) return;
            var text = _broadcastBox.Text.Trim();
            if (text.Length == 0)
            {
                MessageBox.Show("Nhap noi dung thong bao.", "Thieu noi dung", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _broadcastBox.Focus();
                return;
            }

            _broadcastButton.Enabled = false;
            try
            {
                var delivered = await _server.BroadcastAnnouncementAsync(text);
                if (delivered == 0)
                    MessageBox.Show("Hien khong co Client nao dang ket noi de nhan thong bao.", "Chua co Client", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    _broadcastBox.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Khong gui duoc thong bao: " + ex.Message, "Broadcast that bai", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _broadcastButton.Enabled = _server != null;
            }
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(_portBox.Text.Trim(), out var port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Port phai nam trong khoang 1-65535.", "Port khong hop le", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _portBox.Focus(); _portBox.SelectAll(); return;
            }

            ChatServer server = null;
            try
            {
                server = new ChatServer(IPAddress.Any, port);
                server.LogMessage += message => PostToUi(() => AddLog(message));
                server.UsersChanged += users => PostToUi(() => UpdateUsers(users));
                server.Start();
                _server = server;
                SetServerState(true);
            }
            catch (Exception ex)
            {
                if (server != null) server.Stop();
                AddLog("Khong the bat Server: " + ex.Message);
                MessageBox.Show("Khong the mo port " + port + ". Hay kiem tra port co dang duoc su dung khong.\n\n" + ex.Message, "Khong the bat Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StopButton_Click(object sender, EventArgs e)
        {
            if (_server == null) return;
            var server = _server; _server = null;
            server.Stop();
            SetServerState(false);
        }

        private void ServerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_server != null) { _server.Stop(); _server = null; }
        }

        private void SetServerState(bool running)
        {
            _startButton.Enabled = !running;
            _portBox.Enabled = !running;
            _stopButton.Enabled = running;
            _broadcastBox.Enabled = running;
            _broadcastButton.Enabled = running;
            _stateLabel.Text = running ? "●  DANG HOAT DONG" : "●  DANG DUNG";
            _stateLabel.ForeColor = running ? _green : _red;
        }

        private void UpdateUsers(List<string> users)
        {
            _usersList.BeginUpdate(); _usersList.Items.Clear();
            if (users != null) _usersList.Items.AddRange(users.ToArray());
            _usersList.EndUpdate();
            _countLabel.Text = (users == null ? 0 : users.Count).ToString();
        }

        private void AddLog(string message)
        {
            _logBox.SelectionStart = _logBox.TextLength;
            _logBox.SelectionColor = Color.FromArgb(46, 58, 75);
            _logBox.AppendText(message + Environment.NewLine);
            _logBox.ScrollToCaret();
        }

        private void PostToUi(Action action)
        {
            if (IsDisposed || !IsHandleCreated) return;
            if (InvokeRequired) { try { BeginInvoke(action); } catch (InvalidOperationException) { } }
            else action();
        }
    }
}
