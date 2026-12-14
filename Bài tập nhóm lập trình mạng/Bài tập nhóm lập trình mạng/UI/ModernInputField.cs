using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bài_tập_nhóm_lập_trình_mạng.UI
{
    public enum InputSurfaceStyle
    {
        Light,
        DarkHeader
    }

    [DesignerCategory("Code")]
    public class ModernInputField : Control
    {
        private readonly TextBox _textBox;
        private readonly Label _placeholderLabel;
        private InputSurfaceStyle _surfaceStyle = InputSurfaceStyle.Light;
        private int _cornerRadius = 8;
        private bool _focused;
        private bool _hovered;
        private bool _editable = true;
        private Padding _innerPadding = new Padding(10, 6, 10, 6);

        public ModernInputField()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint |
                ControlStyles.ContainerControl |
                ControlStyles.SupportsTransparentBackColor,
                true);

            _textBox = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = ChatTheme.InputFont
            };

            _placeholderLabel = new Label
            {
                AutoSize = false,
                BackColor = Color.Transparent,
                Cursor = Cursors.IBeam,
                Font = ChatTheme.InputFont,
                TextAlign = ContentAlignment.MiddleLeft
            };

            Controls.Add(_textBox);
            Controls.Add(_placeholderLabel);
            _placeholderLabel.BringToFront();

            _textBox.GotFocus += (s, e) => { _focused = true; Invalidate(); };
            _textBox.LostFocus += (s, e) => { _focused = false; Invalidate(); };
            _textBox.MouseEnter += (s, e) => { _hovered = true; Invalidate(); };
            _textBox.MouseLeave += (s, e) => { _hovered = false; Invalidate(); };
            _textBox.TextChanged += OnInnerTextChanged;
            _textBox.KeyDown += (s, e) => InputKeyDown?.Invoke(this, e);
            _textBox.KeyPress += (s, e) => InputKeyPress?.Invoke(this, e);

            _placeholderLabel.Click += (s, e) => { if (_editable) _textBox.Focus(); };
            _placeholderLabel.MouseEnter += (s, e) => { _hovered = true; Invalidate(); };
            _placeholderLabel.MouseLeave += (s, e) => { _hovered = false; Invalidate(); };

            Size = new Size(160, 34);
            ApplySurfaceColors();
            LayoutInnerControls();
        }

        public event KeyEventHandler InputKeyDown;
        public event KeyPressEventHandler InputKeyPress;
        public event EventHandler InputTextChanged;

        [Browsable(false)]
        public TextBox InnerTextBox
        {
            get { return _textBox; }
        }

        public override string Text
        {
            get { return _textBox.Text; }
            set { _textBox.Text = value ?? string.Empty; }
        }

        [DefaultValue("")]
        public string PlaceholderText
        {
            get { return _placeholderLabel.Text; }
            set
            {
                _placeholderLabel.Text = value ?? string.Empty;
                UpdatePlaceholderVisibility();
            }
        }

        [DefaultValue(32767)]
        public int MaxLength
        {
            get { return _textBox.MaxLength; }
            set { _textBox.MaxLength = value; }
        }

        [DefaultValue(false)]
        public bool Multiline
        {
            get { return _textBox.Multiline; }
            set
            {
                _textBox.Multiline = value;
                _textBox.AcceptsReturn = value;
                _textBox.WordWrap = true;
                _placeholderLabel.TextAlign = value ? ContentAlignment.TopLeft : ContentAlignment.MiddleLeft;
                LayoutInnerControls();
            }
        }

        [DefaultValue(8)]
        public int CornerRadius
        {
            get { return _cornerRadius; }
            set { _cornerRadius = Math.Max(0, value); Invalidate(); }
        }

        [DefaultValue(InputSurfaceStyle.Light)]
        public InputSurfaceStyle SurfaceStyle
        {
            get { return _surfaceStyle; }
            set
            {
                _surfaceStyle = value;
                ApplySurfaceColors();
                Invalidate();
            }
        }

        [DefaultValue(true)]
        public bool Editable
        {
            get { return _editable; }
            set
            {
                _editable = value;
                _textBox.ReadOnly = !value;
                _textBox.TabStop = value;
                _textBox.Cursor = value ? Cursors.IBeam : Cursors.Default;
                _placeholderLabel.Cursor = value ? Cursors.IBeam : Cursors.Default;
                if (!value)
                {
                    _focused = false;
                }
                ApplySurfaceColors();
                Invalidate();
            }
        }

        public Padding InnerPadding
        {
            get { return _innerPadding; }
            set
            {
                _innerPadding = value;
                LayoutInnerControls();
            }
        }

        public int TextLength
        {
            get { return _textBox.TextLength; }
        }

        public void Clear()
        {
            _textBox.Clear();
        }

        public void FocusInput()
        {
            if (_editable && _textBox.CanFocus)
            {
                _textBox.Focus();
                _textBox.SelectionStart = _textBox.TextLength;
            }
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            if (_textBox != null)
            {
                _textBox.Font = Font;
                _placeholderLabel.Font = Font;
                LayoutInnerControls();
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutInnerControls();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hovered = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (_editable)
            {
                _textBox.Focus();
            }
        }

        private void OnInnerTextChanged(object sender, EventArgs e)
        {
            UpdatePlaceholderVisibility();
            InputTextChanged?.Invoke(this, EventArgs.Empty);
        }

        private void UpdatePlaceholderVisibility()
        {
            _placeholderLabel.Visible = _textBox.TextLength == 0 && !string.IsNullOrEmpty(_placeholderLabel.Text);
        }

        private void LayoutInnerControls()
        {
            if (_textBox == null || Width <= 0 || Height <= 0) return;

            int left = _innerPadding.Left;
            int right = _innerPadding.Right;
            int width = Math.Max(20, Width - left - right);

            if (_textBox.Multiline)
            {
                int top = _innerPadding.Top + 2;
                int height = Math.Max(18, Height - top - _innerPadding.Bottom);
                _textBox.SetBounds(left, top, width, height);
                _placeholderLabel.SetBounds(left + 1, top, width - 2, height);
            }
            else
            {
                int boxHeight = _textBox.PreferredHeight;
                int top = Math.Max(2, (Height - boxHeight) / 2);
                _textBox.SetBounds(left, top, width, boxHeight);
                _placeholderLabel.SetBounds(left + 1, 2, width - 2, Math.Max(16, Height - 4));
            }
        }

        private void ApplySurfaceColors()
        {
            if (_textBox == null) return;

            Color fill = GetCurrentFillColor();
            Color fore;
            Color placeholder;

            if (_surfaceStyle == InputSurfaceStyle.DarkHeader)
            {
                fore = _editable ? ChatTheme.HeaderText : Color.FromArgb(148, 163, 184);
                placeholder = Color.FromArgb(100, 116, 139);
            }
            else
            {
                fore = _editable ? ChatTheme.TextPrimary : ChatTheme.TextSecondary;
                placeholder = ChatTheme.TextMuted;
            }

            _textBox.BackColor = fill;
            _textBox.ForeColor = fore;
            _placeholderLabel.BackColor = fill;
            _placeholderLabel.ForeColor = placeholder;
        }

        private Color GetCurrentFillColor()
        {
            if (_surfaceStyle == InputSurfaceStyle.DarkHeader)
            {
                return _editable ? ChatTheme.HeaderInputBack : ChatTheme.HeaderInputDisabled;
            }

            return _editable ? ChatTheme.CardBackground : ChatTheme.InputDisabledBack;
        }

        private Color GetCurrentBorderColor()
        {
            if (_editable && _focused)
            {
                return ChatTheme.PrimaryBorderFocus;
            }

            if (_surfaceStyle == InputSurfaceStyle.DarkHeader)
            {
                if (_editable && _hovered) return Color.FromArgb(71, 85, 105);
                return ChatTheme.HeaderInputBorder;
            }

            if (_editable && _hovered) return Color.FromArgb(148, 163, 184);
            return ChatTheme.InputBorder;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var bounds = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            if (bounds.Width <= 1 || bounds.Height <= 1) return;

            Color fill = GetCurrentFillColor();
            Color border = GetCurrentBorderColor();
            float borderWidth = (_editable && _focused) ? 1.6f : 1f;

            using (var path = ChatTheme.CreateRoundedRect(bounds, _cornerRadius))
            using (var backBrush = new SolidBrush(fill))
            using (var borderPen = new Pen(border, borderWidth))
            {
                g.FillPath(backBrush, path);
                g.DrawPath(borderPen, path);
            }
        }
    }
}
