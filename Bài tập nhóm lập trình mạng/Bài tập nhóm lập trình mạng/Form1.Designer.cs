using System.Drawing;
using System.Windows.Forms;
using Bài_tập_nhóm_lập_trình_mạng.UI;

namespace Bài_tập_nhóm_lập_trình_mạng
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Panel topPanel;
        private PictureBox brandLogoBox;
        private Label titleLabel;
        private Label brandTagLabel;
        private StatusPill statusPill;

        private Label hostLabel;
        private ModernInputField hostBox;
        private Label portLabel;
        private ModernInputField portBox;
        private Label nameLabel;
        private ModernInputField nameBox;
        private Label passwordLabel;
        private ModernInputField passwordBox;
        private Button registerButton;
        private RoundedButton connectButton;

        private OnlineUsersControl usersControl;
        private Panel chatContainerPanel;
        private Panel roomHeaderPanel;
        private Label roomTitleLabel;
        private Label roomSubtitleLabel;
        private RoundedButton clearButton;
        private ComboBox conversationModeBox;
        private ModernInputField conversationTargetBox;
        private Button createGroupButton;
        private Button joinGroupButton;
        private Button leaveGroupButton;

        private ChatFeedControl chatFeed;

        private Panel inputPanel;
        private ModernInputField messageBox;
        private RoundedButton sendButton;
        private Label composerHintLabel;
        private Label charCountLabel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.topPanel = new System.Windows.Forms.Panel();
            this.brandLogoBox = new System.Windows.Forms.PictureBox();
            this.titleLabel = new System.Windows.Forms.Label();
            this.brandTagLabel = new System.Windows.Forms.Label();
            this.statusPill = new Bài_tập_nhóm_lập_trình_mạng.UI.StatusPill();
            this.hostLabel = new System.Windows.Forms.Label();
            this.hostBox = new Bài_tập_nhóm_lập_trình_mạng.UI.ModernInputField();
            this.portLabel = new System.Windows.Forms.Label();
            this.portBox = new Bài_tập_nhóm_lập_trình_mạng.UI.ModernInputField();
            this.nameLabel = new System.Windows.Forms.Label();
            this.nameBox = new Bài_tập_nhóm_lập_trình_mạng.UI.ModernInputField();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.passwordBox = new Bài_tập_nhóm_lập_trình_mạng.UI.ModernInputField();
            this.registerButton = new System.Windows.Forms.Button();
            this.connectButton = new Bài_tập_nhóm_lập_trình_mạng.UI.RoundedButton();
            this.usersControl = new Bài_tập_nhóm_lập_trình_mạng.UI.OnlineUsersControl();
            this.chatContainerPanel = new System.Windows.Forms.Panel();
            this.chatFeed = new Bài_tập_nhóm_lập_trình_mạng.UI.ChatFeedControl();
            this.inputPanel = new System.Windows.Forms.Panel();
            this.messageBox = new Bài_tập_nhóm_lập_trình_mạng.UI.ModernInputField();
            this.sendButton = new Bài_tập_nhóm_lập_trình_mạng.UI.RoundedButton();
            this.composerHintLabel = new System.Windows.Forms.Label();
            this.charCountLabel = new System.Windows.Forms.Label();
            this.roomHeaderPanel = new System.Windows.Forms.Panel();
            this.roomTitleLabel = new System.Windows.Forms.Label();
            this.roomSubtitleLabel = new System.Windows.Forms.Label();
            this.clearButton = new Bài_tập_nhóm_lập_trình_mạng.UI.RoundedButton();
            this.conversationModeBox = new System.Windows.Forms.ComboBox();
            this.conversationTargetBox = new Bài_tập_nhóm_lập_trình_mạng.UI.ModernInputField();
            this.createGroupButton = new System.Windows.Forms.Button();
            this.joinGroupButton = new System.Windows.Forms.Button();
            this.leaveGroupButton = new System.Windows.Forms.Button();
            this.topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.brandLogoBox)).BeginInit();
            this.chatContainerPanel.SuspendLayout();
            this.inputPanel.SuspendLayout();
            this.roomHeaderPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // topPanel
            // 
            this.topPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.topPanel.Controls.Add(this.brandLogoBox);
            this.topPanel.Controls.Add(this.titleLabel);
            this.topPanel.Controls.Add(this.brandTagLabel);
            this.topPanel.Controls.Add(this.statusPill);
            this.topPanel.Controls.Add(this.hostLabel);
            this.topPanel.Controls.Add(this.hostBox);
            this.topPanel.Controls.Add(this.portLabel);
            this.topPanel.Controls.Add(this.portBox);
            this.topPanel.Controls.Add(this.nameLabel);
            this.topPanel.Controls.Add(this.nameBox);
            this.topPanel.Controls.Add(this.passwordLabel);
            this.topPanel.Controls.Add(this.passwordBox);
            this.topPanel.Controls.Add(this.registerButton);
            this.topPanel.Controls.Add(this.connectButton);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Location = new System.Drawing.Point(0, 0);
            this.topPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.topPanel.Name = "topPanel";
            this.topPanel.Size = new System.Drawing.Size(1350, 122);
            this.topPanel.TabIndex = 0;
            // 
            // brandLogoBox
            // 
            this.brandLogoBox.BackColor = System.Drawing.Color.Transparent;
            this.brandLogoBox.Location = new System.Drawing.Point(25, 15);
            this.brandLogoBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.brandLogoBox.Name = "brandLogoBox";
            this.brandLogoBox.Size = new System.Drawing.Size(38, 38);
            this.brandLogoBox.TabIndex = 0;
            this.brandLogoBox.TabStop = false;
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.titleLabel.Location = new System.Drawing.Point(72, 18);
            this.titleLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(112, 30);
            this.titleLabel.TabIndex = 1;
            this.titleLabel.Text = "NET TALK";
            // 
            // brandTagLabel
            // 
            this.brandTagLabel.AutoSize = true;
            this.brandTagLabel.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.brandTagLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.brandTagLabel.Location = new System.Drawing.Point(195, 25);
            this.brandTagLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.brandTagLabel.Name = "brandTagLabel";
            this.brandTagLabel.Size = new System.Drawing.Size(108, 19);
            this.brandTagLabel.TabIndex = 2;
            this.brandTagLabel.Text = "TCP Group Chat";
            // 
            // statusPill
            // 
            this.statusPill.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.statusPill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.statusPill.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.statusPill.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.statusPill.Location = new System.Drawing.Point(1178, 16);
            this.statusPill.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.statusPill.Name = "statusPill";
            this.statusPill.Size = new System.Drawing.Size(155, 35);
            this.statusPill.TabIndex = 3;
            this.statusPill.TabStop = false;
            this.statusPill.Text = "Chưa kết nối";
            // 
            // hostLabel
            // 
            this.hostLabel.AutoSize = true;
            this.hostLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.hostLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.hostLabel.Location = new System.Drawing.Point(25, 75);
            this.hostLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.hostLabel.Name = "hostLabel";
            this.hostLabel.Size = new System.Drawing.Size(63, 19);
            this.hostLabel.TabIndex = 4;
            this.hostLabel.Text = "Server IP";
            // 
            // hostBox
            // 
            this.hostBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.hostBox.InnerPadding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.hostBox.Location = new System.Drawing.Point(102, 65);
            this.hostBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hostBox.MaxLength = 64;
            this.hostBox.Name = "hostBox";
            this.hostBox.PlaceholderText = "127.0.0.1";
            this.hostBox.Size = new System.Drawing.Size(195, 40);
            this.hostBox.SurfaceStyle = Bài_tập_nhóm_lập_trình_mạng.UI.InputSurfaceStyle.DarkHeader;
            this.hostBox.TabIndex = 1;
            this.hostBox.Text = "127.0.0.1";
            // 
            // portLabel
            // 
            this.portLabel.AutoSize = true;
            this.portLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.portLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.portLabel.Location = new System.Drawing.Point(318, 75);
            this.portLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.portLabel.Name = "portLabel";
            this.portLabel.Size = new System.Drawing.Size(34, 19);
            this.portLabel.TabIndex = 5;
            this.portLabel.Text = "Port";
            // 
            // portBox
            // 
            this.portBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.portBox.InnerPadding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.portBox.Location = new System.Drawing.Point(360, 65);
            this.portBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.portBox.MaxLength = 5;
            this.portBox.Name = "portBox";
            this.portBox.PlaceholderText = "5000";
            this.portBox.Size = new System.Drawing.Size(95, 40);
            this.portBox.SurfaceStyle = Bài_tập_nhóm_lập_trình_mạng.UI.InputSurfaceStyle.DarkHeader;
            this.portBox.TabIndex = 2;
            this.portBox.Text = "5000";
            // 
            // nameLabel
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.nameLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.nameLabel.Location = new System.Drawing.Point(475, 75);
            this.nameLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(65, 19);
            this.nameLabel.TabIndex = 6;
            this.nameLabel.Text = "Tài khoản";
            // 
            // nameBox
            // 
            this.nameBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nameBox.InnerPadding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.nameBox.Location = new System.Drawing.Point(540, 65);
            this.nameBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.nameBox.MaxLength = 24;
            this.nameBox.Name = "nameBox";
            this.nameBox.PlaceholderText = "2–24 ký tự…";
            this.nameBox.Size = new System.Drawing.Size(205, 40);
            this.nameBox.SurfaceStyle = Bài_tập_nhóm_lập_trình_mạng.UI.InputSurfaceStyle.DarkHeader;
            this.nameBox.TabIndex = 3;
            // 
            // passwordLabel
            // 
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.passwordLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.passwordLabel.Location = new System.Drawing.Point(940, 75);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Size = new System.Drawing.Size(60, 19);
            this.passwordLabel.TabIndex = 7;
            this.passwordLabel.Text = "Mật khẩu";
            // 
            // passwordBox
            // 
            this.passwordBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.passwordBox.InnerPadding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.passwordBox.Location = new System.Drawing.Point(1005, 65);
            this.passwordBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.passwordBox.MaxLength = 64;
            this.passwordBox.Name = "passwordBox";
            this.passwordBox.PlaceholderText = "Mật khẩu";
            this.passwordBox.Size = new System.Drawing.Size(115, 40);
            this.passwordBox.SurfaceStyle = Bài_tập_nhóm_lập_trình_mạng.UI.InputSurfaceStyle.DarkHeader;
            this.passwordBox.TabIndex = 5;
            // 
            // registerButton
            // 
            this.registerButton.BackColor = System.Drawing.Color.FromArgb(51, 105, 196);
            this.registerButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.registerButton.FlatAppearance.BorderSize = 0;
            this.registerButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.registerButton.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.registerButton.ForeColor = System.Drawing.Color.White;
            this.registerButton.Location = new System.Drawing.Point(1130, 65);
            this.registerButton.Name = "registerButton";
            this.registerButton.Size = new System.Drawing.Size(150, 40);
            this.registerButton.TabIndex = 6;
            this.registerButton.Text = "Tạo tài khoản";
            this.registerButton.UseVisualStyleBackColor = false;
            // 
            // connectButton
            // 
            this.connectButton.BackColor = System.Drawing.Color.Transparent;
            this.connectButton.BorderColor = System.Drawing.Color.Transparent;
            this.connectButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.connectButton.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.connectButton.DisabledForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.connectButton.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.connectButton.ForeColor = System.Drawing.Color.White;
            this.connectButton.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.connectButton.IconKind = Bài_tập_nhóm_lập_trình_mạng.UI.ButtonIconKind.Connect;
            this.connectButton.Location = new System.Drawing.Point(762, 65);
            this.connectButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.connectButton.Name = "connectButton";
            this.connectButton.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.connectButton.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.connectButton.Size = new System.Drawing.Size(172, 40);
            this.connectButton.TabIndex = 4;
            this.connectButton.Text = "Đăng nhập";
            // 
            // usersControl
            // 
            this.usersControl.BackColor = System.Drawing.Color.White;
            this.usersControl.CurrentUserName = "";
            this.usersControl.Dock = System.Windows.Forms.DockStyle.Right;
            this.usersControl.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.usersControl.Location = new System.Drawing.Point(1040, 122);
            this.usersControl.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.usersControl.Name = "usersControl";
            this.usersControl.Size = new System.Drawing.Size(310, 753);
            this.usersControl.TabIndex = 2;
            // 
            // chatContainerPanel
            // 
            this.chatContainerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.chatContainerPanel.Controls.Add(this.chatFeed);
            this.chatContainerPanel.Controls.Add(this.inputPanel);
            this.chatContainerPanel.Controls.Add(this.roomHeaderPanel);
            this.chatContainerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chatContainerPanel.Location = new System.Drawing.Point(0, 122);
            this.chatContainerPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chatContainerPanel.Name = "chatContainerPanel";
            this.chatContainerPanel.Size = new System.Drawing.Size(1040, 753);
            this.chatContainerPanel.TabIndex = 1;
            // 
            // chatFeed
            // 
            this.chatFeed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.chatFeed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chatFeed.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chatFeed.Location = new System.Drawing.Point(0, 60);
            this.chatFeed.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chatFeed.Name = "chatFeed";
            this.chatFeed.Size = new System.Drawing.Size(1040, 578);
            this.chatFeed.TabIndex = 1;
            // 
            // inputPanel
            // 
            this.inputPanel.BackColor = System.Drawing.Color.White;
            this.inputPanel.Controls.Add(this.messageBox);
            this.inputPanel.Controls.Add(this.sendButton);
            this.inputPanel.Controls.Add(this.composerHintLabel);
            this.inputPanel.Controls.Add(this.charCountLabel);
            this.inputPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.inputPanel.Location = new System.Drawing.Point(0, 638);
            this.inputPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.inputPanel.Name = "inputPanel";
            this.inputPanel.Size = new System.Drawing.Size(1040, 115);
            this.inputPanel.TabIndex = 2;
            // 
            // messageBox
            // 
            this.messageBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.messageBox.CornerRadius = 10;
            this.messageBox.Editable = false;
            this.messageBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.messageBox.InnerPadding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.messageBox.Location = new System.Drawing.Point(22, 18);
            this.messageBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.messageBox.MaxLength = 1000;
            this.messageBox.Multiline = true;
            this.messageBox.Name = "messageBox";
            this.messageBox.PlaceholderText = "Kết nối máy chủ để bắt đầu nhắn tin…";
            this.messageBox.Size = new System.Drawing.Size(850, 60);
            this.messageBox.TabIndex = 0;
            // 
            // sendButton
            // 
            this.sendButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.sendButton.BackColor = System.Drawing.Color.Transparent;
            this.sendButton.BorderColor = System.Drawing.Color.Transparent;
            this.sendButton.CornerRadius = 10;
            this.sendButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.sendButton.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.sendButton.DisabledForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.sendButton.Enabled = false;
            this.sendButton.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.sendButton.ForeColor = System.Drawing.Color.White;
            this.sendButton.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.sendButton.IconKind = Bài_tập_nhóm_lập_trình_mạng.UI.ButtonIconKind.Send;
            this.sendButton.Location = new System.Drawing.Point(885, 18);
            this.sendButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.sendButton.Name = "sendButton";
            this.sendButton.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.sendButton.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.sendButton.Size = new System.Drawing.Size(132, 60);
            this.sendButton.TabIndex = 1;
            this.sendButton.Text = "Gửi";
            // 
            // composerHintLabel
            // 
            this.composerHintLabel.AutoSize = true;
            this.composerHintLabel.Font = new System.Drawing.Font("Segoe UI", 7.75F);
            this.composerHintLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.composerHintLabel.Location = new System.Drawing.Point(25, 84);
            this.composerHintLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.composerHintLabel.Name = "composerHintLabel";
            this.composerHintLabel.Size = new System.Drawing.Size(240, 17);
            this.composerHintLabel.TabIndex = 2;
            this.composerHintLabel.Text = "Enter để gửi  •  Shift+Enter xuống dòng";
            // 
            // charCountLabel
            // 
            this.charCountLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.charCountLabel.Font = new System.Drawing.Font("Segoe UI", 7.75F);
            this.charCountLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.charCountLabel.Location = new System.Drawing.Point(905, 84);
            this.charCountLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.charCountLabel.Name = "charCountLabel";
            this.charCountLabel.Size = new System.Drawing.Size(112, 20);
            this.charCountLabel.TabIndex = 3;
            this.charCountLabel.Text = "0 / 1000";
            this.charCountLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // roomHeaderPanel
            // 
            this.roomHeaderPanel.BackColor = System.Drawing.Color.White;
            this.roomHeaderPanel.Controls.Add(this.roomTitleLabel);
            this.roomHeaderPanel.Controls.Add(this.roomSubtitleLabel);
            this.roomHeaderPanel.Controls.Add(this.clearButton);
            this.roomHeaderPanel.Controls.Add(this.conversationModeBox);
            this.roomHeaderPanel.Controls.Add(this.conversationTargetBox);
            this.roomHeaderPanel.Controls.Add(this.createGroupButton);
            this.roomHeaderPanel.Controls.Add(this.joinGroupButton);
            this.roomHeaderPanel.Controls.Add(this.leaveGroupButton);
            this.roomHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.roomHeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.roomHeaderPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.roomHeaderPanel.Name = "roomHeaderPanel";
            this.roomHeaderPanel.Size = new System.Drawing.Size(1040, 108);
            this.roomHeaderPanel.TabIndex = 0;
            // 
            // roomTitleLabel
            // 
            this.roomTitleLabel.AutoSize = true;
            this.roomTitleLabel.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.roomTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.roomTitleLabel.Location = new System.Drawing.Point(25, 8);
            this.roomTitleLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.roomTitleLabel.Name = "roomTitleLabel";
            this.roomTitleLabel.Size = new System.Drawing.Size(183, 25);
            this.roomTitleLabel.TabIndex = 0;
            this.roomTitleLabel.Text = "# Phòng chat chung";
            // 
            // roomSubtitleLabel
            // 
            this.roomSubtitleLabel.AutoSize = true;
            this.roomSubtitleLabel.Font = new System.Drawing.Font("Segoe UI", 7.75F);
            this.roomSubtitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.roomSubtitleLabel.Location = new System.Drawing.Point(26, 34);
            this.roomSubtitleLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.roomSubtitleLabel.Name = "roomSubtitleLabel";
            this.roomSubtitleLabel.Size = new System.Drawing.Size(133, 17);
            this.roomSubtitleLabel.TabIndex = 1;
            this.roomSubtitleLabel.Text = "Chưa kết nối máy chủ";
            // 
            // clearButton
            // 
            this.clearButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.clearButton.BackColor = System.Drawing.Color.Transparent;
            this.clearButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.clearButton.CornerRadius = 7;
            this.clearButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.clearButton.DisabledBackColor = System.Drawing.Color.White;
            this.clearButton.DisabledForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.clearButton.Enabled = false;
            this.clearButton.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.clearButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.clearButton.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.clearButton.IconKind = Bài_tập_nhóm_lập_trình_mạng.UI.ButtonIconKind.Clear;
            this.clearButton.Location = new System.Drawing.Point(880, 12);
            this.clearButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.clearButton.Name = "clearButton";
            this.clearButton.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.clearButton.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.clearButton.Size = new System.Drawing.Size(140, 35);
            this.clearButton.TabIndex = 2;
            this.clearButton.TabStop = false;
            this.clearButton.Text = "Xoá lịch sử";
            //
            // conversationModeBox
            //
            this.conversationModeBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.conversationModeBox.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.conversationModeBox.FormattingEnabled = true;
            this.conversationModeBox.Items.AddRange(new object[] { "Phòng chung", "Chat riêng", "Phòng nhóm" });
            this.conversationModeBox.Location = new System.Drawing.Point(24, 61);
            this.conversationModeBox.Name = "conversationModeBox";
            this.conversationModeBox.Size = new System.Drawing.Size(142, 27);
            this.conversationModeBox.TabIndex = 3;
            this.conversationModeBox.SelectedIndex = 0;
            //
            // conversationTargetBox
            //
            this.conversationTargetBox.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.conversationTargetBox.InnerPadding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.conversationTargetBox.Location = new System.Drawing.Point(176, 57);
            this.conversationTargetBox.Name = "conversationTargetBox";
            this.conversationTargetBox.PlaceholderText = "Tên người nhận hoặc phòng";
            this.conversationTargetBox.Size = new System.Drawing.Size(260, 34);
            this.conversationTargetBox.TabIndex = 4;
            //
            // createGroupButton
            //
            this.createGroupButton.BackColor = System.Drawing.Color.FromArgb(238, 244, 255);
            this.createGroupButton.FlatAppearance.BorderSize = 0;
            this.createGroupButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.createGroupButton.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.createGroupButton.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.createGroupButton.Location = new System.Drawing.Point(447, 58);
            this.createGroupButton.Name = "createGroupButton";
            this.createGroupButton.Size = new System.Drawing.Size(92, 34);
            this.createGroupButton.TabIndex = 5;
            this.createGroupButton.Text = "Tạo nhóm";
            this.createGroupButton.UseVisualStyleBackColor = false;
            //
            // joinGroupButton
            //
            this.joinGroupButton.BackColor = System.Drawing.Color.FromArgb(238, 244, 255);
            this.joinGroupButton.FlatAppearance.BorderSize = 0;
            this.joinGroupButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.joinGroupButton.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.joinGroupButton.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.joinGroupButton.Location = new System.Drawing.Point(546, 58);
            this.joinGroupButton.Name = "joinGroupButton";
            this.joinGroupButton.Size = new System.Drawing.Size(92, 34);
            this.joinGroupButton.TabIndex = 6;
            this.joinGroupButton.Text = "Tham gia";
            this.joinGroupButton.UseVisualStyleBackColor = false;
            //
            // leaveGroupButton
            //
            this.leaveGroupButton.BackColor = System.Drawing.Color.FromArgb(250, 241, 241);
            this.leaveGroupButton.FlatAppearance.BorderSize = 0;
            this.leaveGroupButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.leaveGroupButton.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.leaveGroupButton.ForeColor = System.Drawing.Color.FromArgb(185, 55, 55);
            this.leaveGroupButton.Location = new System.Drawing.Point(645, 58);
            this.leaveGroupButton.Name = "leaveGroupButton";
            this.leaveGroupButton.Size = new System.Drawing.Size(92, 34);
            this.leaveGroupButton.TabIndex = 7;
            this.leaveGroupButton.Text = "Rời nhóm";
            this.leaveGroupButton.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1350, 875);
            this.Controls.Add(this.chatContainerPanel);
            this.Controls.Add(this.usersControl);
            this.Controls.Add(this.topPanel);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MinimumSize = new System.Drawing.Size(1320, 688);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "%";
            this.topPanel.ResumeLayout(false);
            this.topPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.brandLogoBox)).EndInit();
            this.chatContainerPanel.ResumeLayout(false);
            this.inputPanel.ResumeLayout(false);
            this.inputPanel.PerformLayout();
            this.roomHeaderPanel.ResumeLayout(false);
            this.roomHeaderPanel.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
