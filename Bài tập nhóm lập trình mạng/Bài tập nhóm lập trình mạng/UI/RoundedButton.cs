using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bài_tập_nhóm_lập_trình_mạng.UI
{
    public enum ButtonIconKind
    {
        None,
        Connect,
        Disconnect,
        Send,
        Clear
    }

    [DesignerCategory("Code")]
    public class RoundedButton : Control
    {
        private bool _hovered;
        private bool _pressed;
        private int _cornerRadius = 8;
        private ButtonIconKind _iconKind = ButtonIconKind.None;
        private Color _normalColor = ChatTheme.Primary;
        private Color _hoverColor = ChatTheme.PrimaryHover;
        private Color _pressedColor = ChatTheme.PrimaryPressed;
        private Color _disabledBackColor = Color.FromArgb(203, 213, 225);
        private Color _disabledForeColor = Color.FromArgb(148, 163, 184);
        private Color _borderColor = Color.Transparent;

        public RoundedButton()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint |
                ControlStyles.Selectable |
                ControlStyles.SupportsTransparentBackColor,
                true);

            Font = ChatTheme.BodyBoldFont;
            ForeColor = Color.White;
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Size = new Size(110, 36);
        }

        [DefaultValue(8)]
        public int CornerRadius
        {
            get { return _cornerRadius; }
            set { _cornerRadius = Math.Max(0, value); Invalidate(); }
        }

        [DefaultValue(ButtonIconKind.None)]
        public ButtonIconKind IconKind
        {
            get { return _iconKind; }
            set { _iconKind = value; Invalidate(); }
        }

        public Color NormalColor
        {
            get { return _normalColor; }
            set { _normalColor = value; Invalidate(); }
        }

        public Color HoverColor
        {
            get { return _hoverColor; }
            set { _hoverColor = value; Invalidate(); }
        }

        public Color PressedColor
        {
            get { return _pressedColor; }
            set { _pressedColor = value; Invalidate(); }
        }

        public Color DisabledBackColor
        {
            get { return _disabledBackColor; }
            set { _disabledBackColor = value; Invalidate(); }
        }

        public Color DisabledForeColor
        {
            get { return _disabledForeColor; }
            set { _disabledForeColor = value; Invalidate(); }
        }

        public Color BorderColor
        {
            get { return _borderColor; }
            set { _borderColor = value; Invalidate(); }
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            if (!Enabled)
            {
                _hovered = false;
                _pressed = false;
                Cursor = Cursors.Default;
            }
            else
            {
                Cursor = Cursors.Hand;
            }
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            if (Enabled)
            {
                _hovered = true;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hovered = false;
            _pressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (Enabled && e.Button == MouseButtons.Left)
            {
                _pressed = true;
                Focus();
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_pressed)
            {
                _pressed = false;
                Invalidate();
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (Enabled && (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space))
            {
                e.Handled = true;
                OnClick(EventArgs.Empty);
            }
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            var bounds = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            if (bounds.Width <= 1 || bounds.Height <= 1) return;

            Color fill;
            Color textColor;
            if (!Enabled)
            {
                fill = _disabledBackColor;
                textColor = _disabledForeColor;
            }
            else if (_pressed)
            {
                fill = _pressedColor;
                textColor = ForeColor;
            }
            else if (_hovered)
            {
                fill = _hoverColor;
                textColor = ForeColor;
            }
            else
            {
                fill = _normalColor;
                textColor = ForeColor;
            }

            using (var path = ChatTheme.CreateRoundedRect(bounds, _cornerRadius))
            {
                using (var brush = new SolidBrush(fill))
                {
                    g.FillPath(brush, path);
                }

                if (_borderColor != Color.Transparent && _borderColor.A > 0)
                {
                    using (var pen = new Pen(_borderColor, 1f))
                    {
                        g.DrawPath(pen, path);
                    }
                }

                if (Focused && ShowFocusCues && Enabled)
                {
                    var inner = new RectangleF(bounds.X + 2f, bounds.Y + 2f, bounds.Width - 4f, bounds.Height - 4f);
                    using (var focusPath = ChatTheme.CreateRoundedRect(inner, Math.Max(2f, _cornerRadius - 2f)))
                    using (var focusPen = new Pen(Color.FromArgb(140, Color.White), 1.2f))
                    {
                        g.DrawPath(focusPen, focusPath);
                    }
                }
            }

            var textSize = TextRenderer.MeasureText(g, Text ?? string.Empty, Font, Size, TextFormatFlags.NoPadding);
            bool hasIcon = _iconKind != ButtonIconKind.None;
            int iconSize = 14;
            int gap = hasIcon && !string.IsNullOrEmpty(Text) ? 7 : 0;
            int contentWidth = (hasIcon ? iconSize : 0) + gap + textSize.Width;
            int startX = (Width - contentWidth) / 2;

            if (hasIcon)
            {
                float iconX = startX;
                float iconY = (Height - iconSize) / 2f;
                DrawIcon(g, _iconKind, new RectangleF(iconX, iconY, iconSize, iconSize), textColor);
                startX += iconSize + gap;
            }

            if (!string.IsNullOrEmpty(Text))
            {
                var textRect = new Rectangle(startX, 0, Math.Max(1, Width - startX), Height);
                TextRenderer.DrawText(
                    g,
                    Text,
                    Font,
                    textRect,
                    textColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        private static void DrawIcon(Graphics g, ButtonIconKind kind, RectangleF rect, Color color)
        {
            using (var pen = new Pen(color, 1.7f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            using (var brush = new SolidBrush(color))
            {
                switch (kind)
                {
                    case ButtonIconKind.Send:
                        {
                            // Crisp paper-plane icon
                            var p1 = new PointF(rect.Left + 1f, rect.Top + rect.Height * 0.45f);
                            var p2 = new PointF(rect.Right - 1f, rect.Top + 1.5f);
                            var p3 = new PointF(rect.Left + rect.Width * 0.58f, rect.Bottom - 1.5f);
                            var mid = new PointF(rect.Left + rect.Width * 0.45f, rect.Top + rect.Height * 0.58f);
                            g.DrawPolygon(pen, new[] { p1, p2, p3, mid });
                            g.DrawLine(pen, mid, p2);
                            break;
                        }
                    case ButtonIconKind.Connect:
                        {
                            // Clean link/connect icon
                            float y = rect.Top + rect.Height / 2f;
                            g.DrawArc(pen, rect.Left + 1f, y - 3.5f, 7f, 7f, 65, 230);
                            g.DrawArc(pen, rect.Right - 8f, y - 3.5f, 7f, 7f, 245, 230);
                            g.DrawLine(pen, rect.Left + 4.5f, y, rect.Right - 4.5f, y);
                            break;
                        }
                    case ButtonIconKind.Disconnect:
                        {
                            // Power / X circle
                            g.DrawArc(pen, rect.Left + 2f, rect.Top + 2.5f, rect.Width - 4f, rect.Height - 4f, -55, 290);
                            g.DrawLine(pen, rect.Left + rect.Width / 2f, rect.Top + 1f, rect.Left + rect.Width / 2f, rect.Top + rect.Height * 0.48f);
                            break;
                        }
                    case ButtonIconKind.Clear:
                        {
                            // Trash / sweep icon
                            float l = rect.Left + 2.5f;
                            float r = rect.Right - 2.5f;
                            g.DrawLine(pen, l - 1f, rect.Top + 3.5f, r + 1f, rect.Top + 3.5f);
                            g.DrawLine(pen, rect.Left + rect.Width * 0.38f, rect.Top + 1.5f, rect.Left + rect.Width * 0.62f, rect.Top + 1.5f);
                            g.DrawLine(pen, l + 1f, rect.Top + 3.5f, l + 1.8f, rect.Bottom - 1.5f);
                            g.DrawLine(pen, r - 1f, rect.Top + 3.5f, r - 1.8f, rect.Bottom - 1.5f);
                            g.DrawLine(pen, l + 1.8f, rect.Bottom - 1.5f, r - 1.8f, rect.Bottom - 1.5f);
                            break;
                        }
                }
            }
        }
    }
}
