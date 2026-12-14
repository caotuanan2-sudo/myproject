using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bài_tập_nhóm_lập_trình_mạng.UI
{
    public enum ConnectionVisualState
    {
        Disconnected,
        Connecting,
        Connected
    }

    [DesignerCategory("Code")]
    public class StatusPill : Control
    {
        private ConnectionVisualState _state = ConnectionVisualState.Disconnected;

        public StatusPill()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint,
                true);

            Font = ChatTheme.SmallBoldFont;
            Text = "Chưa kết nối";
            BackColor = ChatTheme.HeaderBackground;
            ForeColor = Color.FromArgb(203, 213, 225);
            Size = new Size(128, 30);
        }

        [DefaultValue(ConnectionVisualState.Disconnected)]
        public ConnectionVisualState State
        {
            get { return _state; }
            set
            {
                _state = value;
                switch (value)
                {
                    case ConnectionVisualState.Connected:
                        Text = "Trực tuyến";
                        break;
                    case ConnectionVisualState.Connecting:
                        Text = "Đang kết nối…";
                        break;
                    default:
                        Text = "Chưa kết nối";
                        break;
                }
                UpdatePreferredWidth();
                Invalidate();
            }
        }

        private void UpdatePreferredWidth()
        {
            using (var g = CreateGraphics())
            {
                var size = TextRenderer.MeasureText(g, Text ?? string.Empty, Font, new Size(400, 40), TextFormatFlags.NoPadding);
                int targetWidth = Math.Max(118, size.Width + 40);
                if (Width != targetWidth)
                {
                    int right = Right;
                    Width = targetWidth;
                    if ((Anchor & AnchorStyles.Right) == AnchorStyles.Right && Parent != null)
                    {
                        Left = right - targetWidth;
                    }
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color pillBack;
            Color pillBorder;
            Color dotColor;
            Color textColor;

            switch (_state)
            {
                case ConnectionVisualState.Connected:
                    pillBack = Color.FromArgb(6, 78, 59);       // Deep emerald tint
                    pillBorder = Color.FromArgb(16, 185, 129);
                    dotColor = ChatTheme.OnlineGreen;
                    textColor = Color.FromArgb(167, 243, 208);
                    break;
                case ConnectionVisualState.Connecting:
                    pillBack = Color.FromArgb(69, 43, 12);
                    pillBorder = Color.FromArgb(217, 119, 6);
                    dotColor = ChatTheme.ConnectingAmber;
                    textColor = Color.FromArgb(253, 230, 138);
                    break;
                default:
                    pillBack = ChatTheme.HeaderInputBack;
                    pillBorder = ChatTheme.HeaderInputBorder;
                    dotColor = ChatTheme.OfflineGray;
                    textColor = Color.FromArgb(203, 213, 225);
                    break;
            }

            var bounds = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            float radius = bounds.Height / 2f;

            using (var path = ChatTheme.CreateRoundedRect(bounds, radius))
            using (var backBrush = new SolidBrush(pillBack))
            using (var borderPen = new Pen(pillBorder, 1f))
            {
                g.FillPath(backBrush, path);
                g.DrawPath(borderPen, path);
            }

            float dotDiameter = 8f;
            float dotX = 12f;
            float dotY = (Height - dotDiameter) / 2f;

            if (_state == ConnectionVisualState.Connected || _state == ConnectionVisualState.Connecting)
            {
                using (var haloBrush = new SolidBrush(Color.FromArgb(70, dotColor)))
                {
                    g.FillEllipse(haloBrush, dotX - 2.5f, dotY - 2.5f, dotDiameter + 5f, dotDiameter + 5f);
                }
            }

            using (var dotBrush = new SolidBrush(dotColor))
            {
                g.FillEllipse(dotBrush, dotX, dotY, dotDiameter, dotDiameter);
            }

            var textRect = new Rectangle(26, 0, Width - 34, Height);
            TextRenderer.DrawText(
                g,
                Text,
                Font,
                textRect,
                textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}
