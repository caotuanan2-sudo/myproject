using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Bài_tập_nhóm_lập_trình_mạng.UI
{
    [DesignerCategory("Code")]
    public class OnlineUsersControl : Control
    {
        private readonly List<string> _users = new List<string>();
        private readonly HashSet<string> _onlineUsers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly List<string> _groups = new List<string>();
        private readonly HashSet<string> _joinedGroups = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly VScrollBar _scrollBar;
        private string _currentUserName = string.Empty;
        private int _scrollY;
        private int _hoveredIndex = -1;
        private bool _hasContactList;

        private const int HeaderHeight = 48;
        private const int RowHeight = 44;
        private const int TopPadding = 8;
        private const int GroupSectionHeight = 38;

        public OnlineUsersControl()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint,
                true);

            BackColor = ChatTheme.CardBackground;
            Font = ChatTheme.BodyFont;

            _scrollBar = new VScrollBar
            {
                Dock = DockStyle.Right,
                Visible = false,
                SmallChange = 22,
                LargeChange = 88
            };
            _scrollBar.Scroll += (s, e) =>
            {
                _scrollY = e.NewValue;
                Invalidate();
            };
            Controls.Add(_scrollBar);
        }

        public string CurrentUserName
        {
            get { return _currentUserName; }
            set { _currentUserName = value ?? string.Empty; Invalidate(); }
        }

        public event Action<string> UserSelected;
        public event Action<string, bool> GroupSelected;

        public void SetUsers(IEnumerable<string> users)
        {
            _onlineUsers.Clear();
            if (users != null)
            {
                foreach (var user in users) _onlineUsers.Add(user);
            }
            if (!_hasContactList)
            {
                _users.Clear();
                _users.AddRange(_onlineUsers);
            }
            _scrollY = 0;
            _hoveredIndex = -1;
            UpdateScrollBar();
            Invalidate();
        }

        public void ClearUsers()
        {
            _users.Clear();
            _onlineUsers.Clear();
            _hasContactList = false;
            _scrollY = 0;
            _hoveredIndex = -1;
            UpdateScrollBar();
            Invalidate();
        }

        public void SetContacts(IEnumerable<string> contacts)
        {
            _users.Clear();
            _hasContactList = true;
            if (contacts != null)
            {
                foreach (var name in contacts)
                    if (!string.IsNullOrWhiteSpace(name) && !_users.Contains(name, StringComparer.OrdinalIgnoreCase)) _users.Add(name);
            }
            foreach (var online in _onlineUsers)
                if (!_users.Contains(online, StringComparer.OrdinalIgnoreCase)) _users.Add(online);
            _users.Sort(StringComparer.OrdinalIgnoreCase);
            _hoveredIndex = -1;
            UpdateScrollBar();
            Invalidate();
        }

        public void SetGroups(IEnumerable<string> groups, IEnumerable<string> joinedGroups)
        {
            _groups.Clear();
            _joinedGroups.Clear();
            if (groups != null) _groups.AddRange(groups);
            if (joinedGroups != null)
                foreach (var room in joinedGroups) _joinedGroups.Add(room);
            _hoveredIndex = -1;
            UpdateScrollBar();
            Invalidate();
        }

        public void ClearGroups()
        {
            _groups.Clear();
            _joinedGroups.Clear();
            _hoveredIndex = -1;
            UpdateScrollBar();
            Invalidate();
        }

        private int GetContentHeight()
        {
            return TopPadding + _users.Count * RowHeight + GroupSectionHeight + _groups.Count * RowHeight + TopPadding;
        }

        private int GetListViewportHeight()
        {
            return Math.Max(0, ClientSize.Height - HeaderHeight);
        }

        private int GetMaxScroll()
        {
            return Math.Max(0, GetContentHeight() - GetListViewportHeight());
        }

        private void UpdateScrollBar()
        {
            int maxScroll = GetMaxScroll();
            bool shouldShow = maxScroll > 0;
            if (_scrollBar.Visible != shouldShow)
            {
                _scrollBar.Visible = shouldShow;
            }

            if (shouldShow)
            {
                _scrollBar.Minimum = 0;
                _scrollBar.LargeChange = Math.Max(20, GetListViewportHeight());
                _scrollBar.Maximum = GetContentHeight();
                _scrollBar.SmallChange = 22;
                int maxVal = Math.Max(0, _scrollBar.Maximum - _scrollBar.LargeChange + 1);
                _scrollBar.Value = Math.Max(0, Math.Min(_scrollY, maxVal));
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateScrollBar();
            Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            int maxScroll = GetMaxScroll();
            if (maxScroll <= 0) return;

            int delta = -(e.Delta / 120) * 32;
            _scrollY = Math.Max(0, Math.Min(maxScroll, _scrollY + delta));
            UpdateScrollBar();
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int hit = -1;
            int y = e.Y - HeaderHeight + _scrollY - TopPadding;
            if (y >= 0 && y < _users.Count * RowHeight) hit = y / RowHeight;
            else
            {
                int groupY = y - _users.Count * RowHeight - GroupSectionHeight;
                if (groupY >= 0 && groupY < _groups.Count * RowHeight) hit = -2 - groupY / RowHeight;
            }

            if (hit != _hoveredIndex)
            {
                _hoveredIndex = hit;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoveredIndex != -1)
            {
                _hoveredIndex = -1;
                Invalidate();
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button != MouseButtons.Left || e.Y < HeaderHeight) return;
            int viewWidth = ClientSize.Width - (_scrollBar.Visible ? _scrollBar.Width : 0);
            if (e.X >= viewWidth) return;
            int y = e.Y - HeaderHeight + _scrollY - TopPadding;
            if (y >= 0 && y < _users.Count * RowHeight)
            {
                var name = _users[y / RowHeight];
                if (!string.Equals(name, _currentUserName, StringComparison.OrdinalIgnoreCase)) UserSelected?.Invoke(name);
                return;
            }
            int groupY = y - _users.Count * RowHeight - GroupSectionHeight;
            if (groupY >= 0 && groupY < _groups.Count * RowHeight)
            {
                var name = _groups[groupY / RowHeight];
                GroupSelected?.Invoke(name, _joinedGroups.Contains(name));
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.Clear(ChatTheme.CardBackground);

            int viewWidth = ClientSize.Width - (_scrollBar.Visible ? _scrollBar.Width : 0);

            // Left 1px divider
            using (var borderPen = new Pen(ChatTheme.Divider, 1f))
            {
                g.DrawLine(borderPen, 0, 0, 0, ClientSize.Height);
                g.DrawLine(borderPen, 0, HeaderHeight - 1, ClientSize.Width, HeaderHeight - 1);
            }

            // Sidebar Header
            var titleRect = new Rectangle(16, 0, Math.Max(60, viewWidth - 68), HeaderHeight);
            TextRenderer.DrawText(
                g,
                "DANH BẠ",
                ChatTheme.SectionTitleFont,
                titleRect,
                ChatTheme.TextSecondary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            // Count badge pill
            string countText = _onlineUsers.Count.ToString();
            int badgeW = Math.Max(26, countText.Length * 9 + 14);
            int badgeH = 22;
            var badgeRect = new RectangleF(viewWidth - badgeW - 14, (HeaderHeight - badgeH) / 2f, badgeW, badgeH);
            using (var badgePath = ChatTheme.CreateRoundedRect(badgeRect, 11f))
            using (var badgeBrush = new SolidBrush(_onlineUsers.Count > 0 ? ChatTheme.PrimarySoft : ChatTheme.HoverRow))
            {
                g.FillPath(badgeBrush, badgePath);
            }

            TextRenderer.DrawText(
                g,
                countText,
                ChatTheme.SmallBoldFont,
                Rectangle.Round(badgeRect),
                _onlineUsers.Count > 0 ? ChatTheme.Primary : ChatTheme.TextMuted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            // Clip list area below header
            var listClip = new Rectangle(1, HeaderHeight, Math.Max(1, viewWidth - 1), Math.Max(1, ClientSize.Height - HeaderHeight));
            g.SetClip(listClip);

            if (_users.Count == 0 && _groups.Count == 0)
            {
                var emptyRect = new Rectangle(18, HeaderHeight + 32, Math.Max(80, viewWidth - 36), 64);
                TextRenderer.DrawText(
                    g,
                    "Chưa có tài khoản\nnào trong danh bạ",
                    ChatTheme.SmallFont,
                    emptyRect,
                    ChatTheme.TextMuted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
                return;
            }

            for (int i = 0; i < _users.Count; i++)
            {
                int rowTop = HeaderHeight + TopPadding + i * RowHeight - _scrollY;
                if (rowTop + RowHeight < HeaderHeight || rowTop > ClientSize.Height) continue;

                DrawUserRow(g, _users[i], rowTop, viewWidth, i == _hoveredIndex);
            }

            int groupHeaderTop = HeaderHeight + TopPadding + _users.Count * RowHeight - _scrollY;
            if (groupHeaderTop + GroupSectionHeight >= HeaderHeight && groupHeaderTop <= ClientSize.Height)
            {
                var sectionRect = new Rectangle(16, groupHeaderTop, Math.Max(60, viewWidth - 32), GroupSectionHeight);
                TextRenderer.DrawText(g, "PHÒNG NHÓM", ChatTheme.SectionTitleFont, sectionRect,
                    ChatTheme.TextSecondary, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                string groupCountText = _groups.Count.ToString();
                int groupBadgeWidth = Math.Max(26, groupCountText.Length * 9 + 14);
                var groupBadgeRect = new RectangleF(viewWidth - groupBadgeWidth - 14, groupHeaderTop + (GroupSectionHeight - 22) / 2f, groupBadgeWidth, 22);
                using (var badgePath = ChatTheme.CreateRoundedRect(groupBadgeRect, 11f))
                using (var badgeBrush = new SolidBrush(_groups.Count > 0 ? ChatTheme.PrimarySoft : ChatTheme.HoverRow))
                    g.FillPath(badgeBrush, badgePath);
                TextRenderer.DrawText(g, groupCountText, ChatTheme.SmallBoldFont, Rectangle.Round(groupBadgeRect),
                    _groups.Count > 0 ? ChatTheme.Primary : ChatTheme.TextMuted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            for (int i = 0; i < _groups.Count; i++)
            {
                int rowTop = groupHeaderTop + GroupSectionHeight + i * RowHeight;
                if (rowTop + RowHeight < HeaderHeight || rowTop > ClientSize.Height) continue;
                DrawGroupRow(g, _groups[i], rowTop, viewWidth, -2 - i == _hoveredIndex);
            }
        }

        private void DrawUserRow(Graphics g, string userName, int rowTop, int viewWidth, bool hovered)
        {
            if (hovered)
            {
                var hoverRect = new RectangleF(10, rowTop + 2, Math.Max(40, viewWidth - 20), RowHeight - 4);
                using (var path = ChatTheme.CreateRoundedRect(hoverRect, 8f))
                using (var brush = new SolidBrush(ChatTheme.HoverRow))
                {
                    g.FillPath(brush, path);
                }
            }

            const int avatarSize = 30;
            int avatarX = 16;
            int avatarY = rowTop + (RowHeight - avatarSize) / 2;
            var avatarRect = new RectangleF(avatarX, avatarY, avatarSize, avatarSize);

            var avatarColor = ChatTheme.GetAvatarColor(userName);
            using (var brush = new SolidBrush(avatarColor))
            {
                g.FillEllipse(brush, avatarRect);
            }

            TextRenderer.DrawText(
                g,
                ChatTheme.GetInitials(userName),
                ChatTheme.CaptionFont,
                Rectangle.Round(avatarRect),
                Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            // Online green indicator with crisp white ring
            var dotRing = new RectangleF(avatarRect.Right - 9, avatarRect.Bottom - 9, 10, 10);
            var dotCore = new RectangleF(avatarRect.Right - 7.5f, avatarRect.Bottom - 7.5f, 7, 7);
            bool isOnline = _onlineUsers.Contains(userName);
            using (var ringBrush = new SolidBrush(hovered ? ChatTheme.HoverRow : ChatTheme.CardBackground))
            using (var dotBrush = new SolidBrush(isOnline ? ChatTheme.OnlineGreen : ChatTheme.TextMuted))
            {
                g.FillEllipse(ringBrush, dotRing);
                g.FillEllipse(dotBrush, dotCore);
            }

            bool isSelf = !string.IsNullOrEmpty(_currentUserName) &&
                          string.Equals(userName, _currentUserName, StringComparison.OrdinalIgnoreCase);

            int rightReserved = 88;
            int nameX = avatarX + avatarSize + 10;
            int nameWidth = Math.Max(40, viewWidth - nameX - rightReserved);
            var nameRect = new Rectangle(nameX, rowTop, nameWidth, RowHeight);

            TextRenderer.DrawText(
                g,
                userName,
                isSelf ? ChatTheme.BodyBoldFont : ChatTheme.BodyFont,
                nameRect,
                ChatTheme.TextPrimary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);

            {
                string status = isSelf && isOnline ? "Bạn" : isOnline ? "Trực tuyến" : "Ngoại tuyến";
                var statusRect = new RectangleF(viewWidth - 80, rowTop + (RowHeight - 20) / 2f, 68, 20);
                using (var statusPath = ChatTheme.CreateRoundedRect(statusRect, 10f))
                using (var statusBrush = new SolidBrush(isOnline ? ChatTheme.PrimarySoft : ChatTheme.HoverRow))
                {
                    g.FillPath(statusBrush, statusPath);
                }

                TextRenderer.DrawText(
                    g,
                    status,
                    ChatTheme.CaptionFont,
                    Rectangle.Round(statusRect),
                    isOnline ? ChatTheme.Primary : ChatTheme.TextMuted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

        }

        private void DrawGroupRow(Graphics g, string groupName, int rowTop, int viewWidth, bool hovered)
        {
            if (hovered)
            {
                var hoverRect = new RectangleF(10, rowTop + 2, Math.Max(40, viewWidth - 20), RowHeight - 4);
                using (var path = ChatTheme.CreateRoundedRect(hoverRect, 8f))
                using (var brush = new SolidBrush(ChatTheme.HoverRow)) g.FillPath(brush, path);
            }
            const int avatarSize = 30;
            int avatarX = 16, avatarY = rowTop + (RowHeight - avatarSize) / 2;
            var avatarRect = new RectangleF(avatarX, avatarY, avatarSize, avatarSize);
            using (var brush = new SolidBrush(ChatTheme.GetAvatarColor(groupName))) g.FillEllipse(brush, avatarRect);
            TextRenderer.DrawText(g, "#", ChatTheme.BodyBoldFont, Rectangle.Round(avatarRect), Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            int rightReserved = 64;
            int nameX = avatarX + avatarSize + 10;
            var nameRect = new Rectangle(nameX, rowTop, Math.Max(40, viewWidth - nameX - rightReserved), RowHeight);
            TextRenderer.DrawText(g, groupName, ChatTheme.BodyFont, nameRect, ChatTheme.TextPrimary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
            string tag = _joinedGroups.Contains(groupName) ? "Đang ở" : "Nhóm";
            var tagRect = new RectangleF(viewWidth - 58, rowTop + (RowHeight - 20) / 2f, 46, 20);
            using (var path = ChatTheme.CreateRoundedRect(tagRect, 10f))
            using (var brush = new SolidBrush(_joinedGroups.Contains(groupName) ? ChatTheme.PrimarySoft : ChatTheme.HoverRow)) g.FillPath(brush, path);
            TextRenderer.DrawText(g, tag, ChatTheme.CaptionFont, Rectangle.Round(tagRect),
                _joinedGroups.Contains(groupName) ? ChatTheme.Primary : ChatTheme.TextMuted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}
