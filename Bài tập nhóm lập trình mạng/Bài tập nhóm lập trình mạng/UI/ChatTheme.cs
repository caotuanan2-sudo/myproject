using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Bài_tập_nhóm_lập_trình_mạng.UI
{
    /// <summary>
    /// Centralized color palette, typography, and GDI+ drawing helpers for the chat UI.
    /// </summary>
    internal static class ChatTheme
    {
        // Surface & Background Colors
        public static readonly Color WindowBackground = Color.FromArgb(241, 245, 249);      // #F1F5F9
        public static readonly Color HeaderBackground = Color.FromArgb(15, 23, 42);         // #0F172A
        public static readonly Color HeaderBorder = Color.FromArgb(30, 41, 59);             // #1E293B
        public static readonly Color HeaderInputBack = Color.FromArgb(30, 41, 59);          // #1E293B
        public static readonly Color HeaderInputBorder = Color.FromArgb(51, 65, 85);        // #334155
        public static readonly Color HeaderInputDisabled = Color.FromArgb(22, 32, 50);

        public static readonly Color CardBackground = Color.White;
        public static readonly Color ChatCanvasBackground = Color.FromArgb(248, 250, 252);  // #F8FAFC
        public static readonly Color Divider = Color.FromArgb(226, 232, 240);               // #E2E8F0
        public static readonly Color InputBorder = Color.FromArgb(203, 213, 225);           // #CBD5E1
        public static readonly Color InputDisabledBack = Color.FromArgb(241, 245, 249);     // #F1F5F9
        public static readonly Color HoverRow = Color.FromArgb(241, 245, 249);              // #F1F5F9

        // Text Colors
        public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);              // #0F172A
        public static readonly Color TextSecondary = Color.FromArgb(71, 85, 105);           // #475569
        public static readonly Color TextMuted = Color.FromArgb(148, 163, 184);             // #94A3B8
        public static readonly Color HeaderText = Color.FromArgb(248, 250, 252);            // #F8FAFC
        public static readonly Color HeaderLabel = Color.FromArgb(148, 163, 184);           // #94A3B8

        // Brand & Semantic Accents
        public static readonly Color Primary = Color.FromArgb(37, 99, 235);                 // #2563EB
        public static readonly Color PrimaryHover = Color.FromArgb(29, 78, 216);            // #1D4ED8
        public static readonly Color PrimaryPressed = Color.FromArgb(30, 64, 175);          // #1E40AF
        public static readonly Color PrimarySoft = Color.FromArgb(239, 246, 255);           // #EFF6FF
        public static readonly Color PrimaryBorderFocus = Color.FromArgb(59, 130, 246);     // #3B82F6

        public static readonly Color Danger = Color.FromArgb(220, 38, 38);                  // #DC2626
        public static readonly Color DangerHover = Color.FromArgb(185, 28, 28);             // #B91C1C
        public static readonly Color DangerPressed = Color.FromArgb(153, 27, 27);           // #991B1B
        public static readonly Color DangerSoft = Color.FromArgb(254, 242, 242);            // #FEF2F2
        public static readonly Color DangerBorder = Color.FromArgb(254, 202, 202);          // #FECACA

        public static readonly Color OnlineGreen = Color.FromArgb(16, 185, 129);            // #10B981
        public static readonly Color ConnectingAmber = Color.FromArgb(245, 158, 11);        // #F59E0B
        public static readonly Color OfflineGray = Color.FromArgb(148, 163, 184);           // #94A3B8

        // Bubbles & Notices
        public static readonly Color OwnBubbleTop = Color.FromArgb(37, 99, 235);            // #2563EB
        public static readonly Color OwnBubbleBottom = Color.FromArgb(29, 78, 216);         // #1D4ED8
        public static readonly Color OwnBubbleTimestamp = Color.FromArgb(191, 219, 254);    // #BFDBFE
        public static readonly Color OtherBubbleBack = Color.White;
        public static readonly Color OtherBubbleHover = Color.FromArgb(248, 250, 252);
        public static readonly Color OtherBubbleBorder = Color.FromArgb(226, 232, 240);     // #E2E8F0
        public static readonly Color SystemPillBack = Color.FromArgb(226, 232, 240);        // #E2E8F0

        // Typography
        public static readonly Font BrandFont = new Font("Segoe UI", 13F, FontStyle.Bold);
        public static readonly Font BrandSubFont = new Font("Segoe UI", 8F, FontStyle.Regular);
        public static readonly Font SectionTitleFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        public static readonly Font RoomTitleFont = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        public static readonly Font BodyFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font BodyBoldFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font InputFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font SmallFont = new Font("Segoe UI", 8.25F, FontStyle.Regular);
        public static readonly Font SmallBoldFont = new Font("Segoe UI", 8.25F, FontStyle.Bold);
        public static readonly Font CaptionFont = new Font("Segoe UI", 7.75F, FontStyle.Regular);

        private static readonly Color[] AvatarPalette = new[]
        {
            Color.FromArgb(79, 70, 229),   // Indigo
            Color.FromArgb(13, 148, 136),  // Teal
            Color.FromArgb(147, 51, 234),  // Purple
            Color.FromArgb(217, 119, 6),   // Amber
            Color.FromArgb(225, 29, 72),   // Rose
            Color.FromArgb(5, 150, 105),   // Emerald
            Color.FromArgb(2, 132, 199),   // Sky
            Color.FromArgb(234, 88, 12)    // Orange
        };

        public static GraphicsPath CreateRoundedRect(RectangleF bounds, float radius)
        {
            var path = new GraphicsPath();
            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                return path;
            }

            var diameter = Math.Min(radius * 2f, Math.Min(bounds.Width, bounds.Height));
            if (diameter <= 0.5f)
            {
                path.AddRectangle(bounds);
                return path;
            }

            var arc = new RectangleF(bounds.X, bounds.Y, diameter, diameter);
            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static GraphicsPath CreateBubblePath(RectangleF bounds, float radius, bool isOwn)
        {
            // Asymmetric subtle tail corner for a modern chat bubble feel
            var path = new GraphicsPath();
            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                return path;
            }

            var r = Math.Min(radius, Math.Min(bounds.Width, bounds.Height) / 2f);
            var tailR = Math.Min(4f, r);

            float tl = r;
            float tr = r;
            float br = isOwn ? tailR : r;
            float bl = isOwn ? r : tailR;

            path.AddArc(bounds.Left, bounds.Top, tl * 2f, tl * 2f, 180, 90);
            path.AddArc(bounds.Right - tr * 2f, bounds.Top, tr * 2f, tr * 2f, 270, 90);
            path.AddArc(bounds.Right - br * 2f, bounds.Bottom - br * 2f, br * 2f, br * 2f, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - bl * 2f, bl * 2f, bl * 2f, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static Color GetAvatarColor(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return AvatarPalette[0];
            }

            unchecked
            {
                int hash = 17;
                for (int i = 0; i < name.Length; i++)
                {
                    hash = hash * 31 + char.ToUpperInvariant(name[i]);
                }
                int index = (hash & 0x7FFFFFFF) % AvatarPalette.Length;
                return AvatarPalette[index];
            }
        }

        public static string GetInitials(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "?";
            }

            var trimmed = name.Trim();
            var parts = trimmed.Split(new[] { ' ', '_', '-' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
            {
                return (char.ToUpperInvariant(parts[0][0]).ToString() + char.ToUpperInvariant(parts[1][0]).ToString());
            }

            return char.ToUpperInvariant(trimmed[0]).ToString();
        }

        /// <summary>
        /// Generates a crisp vector-rendered application icon at runtime.
        /// </summary>
        public static Icon CreateAppIcon()
        {
            using (var bmp = new Bitmap(32, 32))
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (var bgPath = CreateRoundedRect(new RectangleF(1, 1, 30, 30), 8f))
                using (var bgBrush = new LinearGradientBrush(new Rectangle(1, 1, 30, 30), Primary, Color.FromArgb(79, 70, 229), 45f))
                {
                    g.FillPath(bgBrush, bgPath);
                }

                // Speech bubble inside icon
                using (var bubblePath = CreateRoundedRect(new RectangleF(7, 8, 18, 13), 4.5f))
                using (var whiteBrush = new SolidBrush(Color.White))
                {
                    g.FillPath(whiteBrush, bubblePath);
                    g.FillPolygon(whiteBrush, new[]
                    {
                        new PointF(11f, 20f),
                        new PointF(10f, 25f),
                        new PointF(16f, 20f)
                    });
                }

                // Three chat dots
                using (var dotBrush = new SolidBrush(Primary))
                {
                    g.FillEllipse(dotBrush, 10.5f, 13f, 2.5f, 2.5f);
                    g.FillEllipse(dotBrush, 14.75f, 13f, 2.5f, 2.5f);
                    g.FillEllipse(dotBrush, 19f, 13f, 2.5f, 2.5f);
                }

                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    using (var temp = Icon.FromHandle(hIcon))
                    {
                        return (Icon)temp.Clone();
                    }
                }
                finally
                {
                    NativeMethods.DestroyIcon(hIcon);
                }
            }
        }
    }

    internal static class NativeMethods
    {
        [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
        public static extern bool DestroyIcon(IntPtr hIcon);
    }
}
