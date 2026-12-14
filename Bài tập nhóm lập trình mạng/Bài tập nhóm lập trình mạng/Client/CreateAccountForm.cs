using System;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chat.Client
{
    internal sealed class CreateAccountForm : Form
    {
        private readonly string _host;
        private readonly int _port;
        private readonly TextBox _nameBox;
        private readonly TextBox _passwordBox;
        private readonly TextBox _confirmBox;
        private readonly Button _createButton;

        public string AccountName { get; private set; }

        public CreateAccountForm(string host, int port, string initialName)
        {
            _host = host;
            _port = port;
            Text = "Tạo tài khoản — NET TALK";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(430, 385);
            BackColor = Color.FromArgb(248, 250, 252);
            Font = new Font("Segoe UI", 9F);

            Controls.Add(new Label { Text = "Tạo tài khoản", AutoSize = true, Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(34, 26) });
            Controls.Add(new Label { Text = "Tài khoản sẽ được lưu trên Server để bạn đăng nhập lại sau.", AutoSize = false, Size = new Size(360, 36), Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(100, 116, 139), Location = new Point(36, 68) });
            Controls.Add(new Label { Text = "Tên người dùng", AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(36, 116) });
            _nameBox = CreateTextBox(new Point(36, 139), new Size(358, 32));
            _nameBox.MaxLength = 24;
            _nameBox.Text = initialName ?? string.Empty;
            Controls.Add(_nameBox);

            Controls.Add(new Label { Text = "Mật khẩu (8–64 ký tự)", AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(36, 185) });
            _passwordBox = CreateTextBox(new Point(36, 208), new Size(358, 32));
            _passwordBox.MaxLength = 64;
            _passwordBox.UseSystemPasswordChar = true;
            Controls.Add(_passwordBox);

            Controls.Add(new Label { Text = "Nhập lại mật khẩu", AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(36, 254) });
            _confirmBox = CreateTextBox(new Point(36, 277), new Size(358, 32));
            _confirmBox.MaxLength = 64;
            _confirmBox.UseSystemPasswordChar = true;
            Controls.Add(_confirmBox);

            var cancelButton = new Button { Text = "Hủy", Size = new Size(94, 38), Location = new Point(190, 326), DialogResult = DialogResult.Cancel, FlatStyle = FlatStyle.Flat, BackColor = Color.White, ForeColor = Color.FromArgb(71, 85, 105), Cursor = Cursors.Hand };
            cancelButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            Controls.Add(cancelButton);
            _createButton = new Button { Text = "Tạo tài khoản", Size = new Size(154, 38), Location = new Point(294, 326), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            _createButton.FlatAppearance.BorderSize = 0;
            _createButton.Click += async (s, e) => await CreateAccountAsync();
            Controls.Add(_createButton);
            AcceptButton = _createButton;
            CancelButton = cancelButton;
        }

        private static TextBox CreateTextBox(Point location, Size size)
        {
            return new TextBox
            {
                Location = location,
                Size = size,
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(15, 23, 42),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
        }

        private async Task CreateAccountAsync()
        {
            var name = _nameBox.Text.Trim();
            var password = _passwordBox.Text;
            if (name.Length < 2 || name.Length > 24 || !name.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '-'))
            {
                MessageBox.Show("Tên cần có 2–24 ký tự chữ, số, dấu gạch dưới hoặc gạch ngang.", "Tên không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _nameBox.Focus();
                return;
            }
            if (password.Length < 8 || password.Length > 64)
            {
                MessageBox.Show("Mật khẩu cần có từ 8 đến 64 ký tự.", "Mật khẩu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _passwordBox.Focus();
                return;
            }
            if (!string.Equals(password, _confirmBox.Text, StringComparison.Ordinal))
            {
                MessageBox.Show("Hai mật khẩu chưa khớp.", "Kiểm tra mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _confirmBox.Focus();
                return;
            }

            _createButton.Enabled = false;
            try
            {
                var error = await ChatClient.RegisterAccountAsync(_host, _port, name, password);
                if (error != null)
                {
                    MessageBox.Show(error, "Không thể tạo tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                AccountName = name;
                MessageBox.Show("Tạo tài khoản thành công. Hãy đăng nhập bằng tên và mật khẩu vừa tạo.", "Đã tạo tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SocketException ex)
            {
                MessageBox.Show("Không kết nối được tới Server: " + ex.Message, "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tạo được tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed) _createButton.Enabled = true;
            }
        }
    }
}
