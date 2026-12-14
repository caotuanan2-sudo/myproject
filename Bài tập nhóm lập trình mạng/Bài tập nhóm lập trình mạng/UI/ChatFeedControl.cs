using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace Bài_tập_nhóm_lập_trình_mạng.UI
{
    public enum ChatEntryKind
    {
        Chat,
        System,
        Error,
        Broadcast
    }

    public sealed class ChatEntry
    {
        public ChatEntryKind Kind { get; set; }
        public string Sender { get; set; }
        public string Text { get; set; }
        public DateTime Timestamp { get; set; }
        public bool IsOwn { get; set; }
        internal bool IsGrouped { get; set; }
        internal int Top { get; set; }
        internal int Height { get; set; }
        internal Rectangle BubbleBounds { get; set; }
    }

    [DesignerCategory("Code")]
    public class ChatFeedControl : Control
    {
        private readonly List<ChatEntry> _entries = new List<ChatEntry>();
        private readonly VScrollBar _scrollBar;
        private readonly ContextMenuStrip _contextMenu;
        private readonly ToolStripMenuItem _copyTextItem;
        private readonly ToolStripMenuItem _copyLineItem;
        private readonly ToolStripMenuItem _copyAllItem;
        private readonly ToolStripMenuItem _clearItem;

        private int _scrollY;
        private int _contentHeight;
        private int _hoveredIndex = -1;
        private int _contextIndex = -1;
        private bool _hasUnreadBelow;
        private bool _pinnedToBottom = true;
        private Rectangle _unreadPillBounds;
        private bool _unreadPillHovered;

        private const int SidePadding = 20;
        private const int VerticalPadding = 16;
        private const int AvatarSize = 32;
        private const int AvatarGap = 10;

        public ChatFeedControl()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint |
                ControlStyles.Selectable,
                true);

            BackColor = ChatTheme.ChatCanvasBackground;
            Font = ChatTheme.BodyFont;

            _scrollBar = new VScrollBar
            {
                Dock = DockStyle.Right,
                Visible = false,
                SmallChange = 28,
                LargeChange = 120
            };
            _scrollBar.Scroll += (s, e) =>
            {
                _scrollY = e.NewValue;
                _pinnedToBottom = IsNearBottom();
                if (_pinnedToBottom) _hasUnreadBelow = false;
                Invalidate();
            };
            Controls.Add(_scrollBar);

            _copyTextItem = new ToolStripMenuItem("Sao chép nội dung");
            _copyLineItem = new ToolStripMenuItem("Sao chép kèm tên & giờ");
            _copyAllItem = new ToolStripMenuItem("Sao chép toàn bộ cuộc trò chuyện");
            _clearItem = new ToolStripMenuItem("Xoá lịch sử hiển thị");

            _copyTextItem.Click += (s, e) => CopyEntry(_contextIndex, includeMeta: false);
            _copyLineItem.Click += (s, e) => CopyEntry(_contextIndex, includeMeta: true);
            _copyAllItem.Click += (s, e) => CopyAllEntries();
            _clearItem.Click += (s, e) => ClearEntries();

            _contextMenu = new ContextMenuStrip();
            _contextMenu.Items.AddRange(new ToolStripItem[]
            {
                _copyTextItem,
                _copyLineItem,
                new ToolStripSeparator(),
                _copyAllItem,
                _clearItem
            });
            ContextMenuStrip = _contextMenu;
        }

        public event EventHandler EntryCountChanged;

        [Browsable(false)]
        public int EntryCount
        {
            get { return _entries.Count; }
        }

        public void AddChatMessage(string sender, string text, bool isOwn, DateTime? timestamp = null)
        {
            var entry = new ChatEntry
            {
                Kind = ChatEntryKind.Chat,
                Sender = sender ?? string.Empty,
                Text = text ?? string.Empty,
                Timestamp = timestamp ?? DateTime.Now,
                IsOwn = isOwn
            };
            AddEntry(entry);
        }

        public void AddSystemMessage(string text, bool isError = false, DateTime? timestamp = null)
        {
            var entry = new ChatEntry
            {
                Kind = isError ? ChatEntryKind.Error : ChatEntryKind.System,
                Sender = string.Empty,
                Text = text ?? string.Empty,
                Timestamp = timestamp ?? DateTime.Now,
                IsOwn = false
            };
            AddEntry(entry);
        }

        public void AddBroadcastMessage(string text, DateTime? timestamp = null)
        {
            AddEntry(new ChatEntry
            {
                Kind = ChatEntryKind.Broadcast,
                Sender = "SERVER",
                Text = text ?? string.Empty,
                Timestamp = timestamp ?? DateTime.Now,
                IsOwn = false
            });
        }

        public void ClearEntries()
        {
            _entries.Clear();
            _scrollY = 0;
            _contentHeight = 0;
            _hoveredIndex = -1;
            _hasUnreadBelow = false;
            _pinnedToBottom = true;
            UpdateScrollBar();
            Invalidate();
            EntryCountChanged?.Invoke(this, EventArgs.Empty);
        }

        public void ScrollToBottom()
        {
            int maxScroll = GetMaxScroll();
            _scrollY = maxScroll;
            _hasUnreadBelow = false;
            _pinnedToBottom = true;
            SyncScrollBarValue();
            Invalidate();
        }

        private void AddEntry(ChatEntry entry)
        {
            bool wasNearBottom = _pinnedToBottom || IsNearBottom();

            if (entry.Kind == ChatEntryKind.Chat && _entries.Count > 0)
            {
                var prev = _entries[_entries.Count - 1];
                if (prev.Kind == ChatEntryKind.Chat &&
                    prev.IsOwn == entry.IsOwn &&
                    string.Equals(prev.Sender, entry.Sender, StringComparison.OrdinalIgnoreCase) &&
                    Math.Abs((entry.Timestamp - prev.Timestamp).TotalMinutes) < 2.0)
                {
                    entry.IsGrouped = true;
                }
            }

            _entries.Add(entry);
            RecalculateLayout();

            if (wasNearBottom || entry.IsOwn)
            {
                _scrollY = GetMaxScroll();
                _hasUnreadBelow = false;
                _pinnedToBottom = true;
            }
            else if (GetMaxScroll() > 0)
            {
                _hasUnreadBelow = true;
            }

            SyncScrollBarValue();
            Invalidate();
            EntryCountChanged?.Invoke(this, EventArgs.Empty);
        }

        private int GetViewportWidth()
        {
            int scrollWidth = _scrollBar.Visible ? _scrollBar.Width : 0;
            return Math.Max(200, ClientSize.Width - scrollWidth);
        }

        private int GetMaxScroll()
        {
            return Math.Max(0, _contentHeight - ClientSize.Height);
        }

        private bool IsNearBottom()
        {
            return _scrollY >= GetMaxScroll() - 36;
        }

        private void RecalculateLayout()
        {
            int viewportWidth = GetViewportWidth();
            if (viewportWidth <= 0) return;

            using (var g = CreateGraphics())
            {
                // Run layout twice if scrollbar visibility flips so widths never misalign
                for (int pass = 0; pass < 2; pass++)
                {
                    bool prevScrollVisible = _scrollBar.Visible;
                    viewportWidth = GetViewportWidth();
                    int y = VerticalPadding;

                    for (int i = 0; i < _entries.Count; i++)
                    {
                        var item = _entries[i];
                        if (i > 0)
                        {
                            y += item.IsGrouped ? 4 : 12;
                        }

                        item.Top = y;
                        if (item.Kind == ChatEntryKind.Chat)
                        {
                            LayoutChatBubble(g, item, viewportWidth, y);
                        }
                        else if (item.Kind == ChatEntryKind.Broadcast)
                        {
                            LayoutBroadcastCard(g, item, viewportWidth, y);
                        }
                        else
                        {
                            LayoutNoticePill(g, item, viewportWidth, y);
                        }

                        y += item.Height;
                    }

                    _contentHeight = _entries.Count == 0 ? 0 : y + VerticalPadding;
                    UpdateScrollBar();
                    if (_scrollBar.Visible == prevScrollVisible)
                    {
                        break;
                    }
                }
            }

            int maxScroll = GetMaxScroll();
            if (_scrollY > maxScroll) _scrollY = maxScroll;
            SyncScrollBarValue();
        }

        private void LayoutChatBubble(Graphics g, ChatEntry item, int viewportWidth, int top)
        {
            int maxBubbleWidth = Math.Max(180, Math.Min(540, (int)(viewportWidth * 0.66f)));
            const int padH = 13;
            const int padV = 9;
            int maxTextWidth = maxBubbleWidth - padH * 2;

            var bodyFlags = TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
            var bodySize = TextRenderer.MeasureText(g, item.Text, ChatTheme.BodyFont, new Size(maxTextWidth, int.MaxValue), bodyFlags);
            string timeText = item.Timestamp.ToString("HH:mm");
            var timeSize = TextRenderer.MeasureText(g, timeText, ChatTheme.CaptionFont, new Size(120, 30), TextFormatFlags.NoPadding);

            int senderHeight = 0;
            int senderWidth = 0;
            if (!item.IsOwn && !item.IsGrouped)
            {
                var senderSize = TextRenderer.MeasureText(g, item.Sender, ChatTheme.SmallBoldFont, new Size(maxTextWidth, 30), TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
                senderHeight = senderSize.Height + 3;
                senderWidth = senderSize.Width;
            }

            int contentWidth = Math.Max(bodySize.Width + 2, Math.Max(senderWidth, timeSize.Width + 4));
            int bubbleWidth = Math.Min(maxBubbleWidth, Math.Max(68, contentWidth + padH * 2));
            int bubbleHeight = padV + senderHeight + bodySize.Height + 4 + timeSize.Height + (padV - 2);

            int bubbleX;
            if (item.IsOwn)
            {
                bubbleX = viewportWidth - SidePadding - bubbleWidth;
            }
            else
            {
                bubbleX = SidePadding + AvatarSize + AvatarGap;
            }

            item.BubbleBounds = new Rectangle(bubbleX, top, bubbleWidth, bubbleHeight);
            item.Height = Math.Max(bubbleHeight, (!item.IsOwn && !item.IsGrouped) ? AvatarSize : bubbleHeight);
        }

        private void LayoutNoticePill(Graphics g, ChatEntry item, int viewportWidth, int top)
        {
            int maxPillWidth = Math.Max(180, Math.Min(540, viewportWidth - SidePadding * 2));
            const int padH = 14;
            const int padV = 6;
            string combined = item.Timestamp.ToString("HH:mm") + "  •  " + item.Text;
            var flags = TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
            var textSize = TextRenderer.MeasureText(g, combined, ChatTheme.SmallFont, new Size(maxPillWidth - padH * 2, int.MaxValue), flags);

            int pillWidth = Math.Min(maxPillWidth, textSize.Width + padH * 2 + 2);
            int pillHeight = textSize.Height + padV * 2;
            int pillX = (viewportWidth - pillWidth) / 2;

            item.BubbleBounds = new Rectangle(pillX, top, pillWidth, pillHeight);
            item.Height = pillHeight;
        }

        private void LayoutBroadcastCard(Graphics g, ChatEntry item, int viewportWidth, int top)
        {
            int width = Math.Max(220, Math.Min(680, viewportWidth - SidePadding * 2));
            const int horizontalPadding = 18;
            const int verticalPadding = 14;
            const int headingHeight = 21;
            const int footerHeight = 17;
            int bodyWidth = width - horizontalPadding * 2;
            var flags = TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
            var bodySize = TextRenderer.MeasureText(g, item.Text, ChatTheme.BodyBoldFont, new Size(bodyWidth, int.MaxValue), flags);
            int height = verticalPadding + headingHeight + 8 + bodySize.Height + 10 + footerHeight + verticalPadding;
            item.BubbleBounds = new Rectangle((viewportWidth - width) / 2, top, width, height);
            item.Height = height;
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
                _scrollBar.LargeChange = Math.Max(20, ClientSize.Height);
                _scrollBar.Maximum = _contentHeight;
                _scrollBar.SmallChange = 28;
            }
        }

        private void SyncScrollBarValue()
        {
            if (!_scrollBar.Visible) return;
            int maxVal = Math.Max(0, _scrollBar.Maximum - _scrollBar.LargeChange + 1);
            int clamped = Math.Max(0, Math.Min(_scrollY, maxVal));
            if (_scrollBar.Value != clamped)
            {
                _scrollBar.Value = clamped;
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            RecalculateLayout();
            if (_pinnedToBottom)
            {
                _scrollY = GetMaxScroll();
                _hasUnreadBelow = false;
                SyncScrollBarValue();
            }
            Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            int maxScroll = GetMaxScroll();
            if (maxScroll <= 0) return;

            int delta = -(e.Delta / 120) * SystemInformation.MouseWheelScrollLines * 24;
            _scrollY = Math.Max(0, Math.Min(maxScroll, _scrollY + delta));
            _pinnedToBottom = IsNearBottom();
            if (_pinnedToBottom) _hasUnreadBelow = false;
            SyncScrollBarValue();
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            bool overPill = _hasUnreadBelow && _unreadPillBounds.Contains(e.Location);
            int hit = HitTestEntry(e.Location);
            if (overPill != _unreadPillHovered || hit != _hoveredIndex)
            {
                _unreadPillHovered = overPill;
                _hoveredIndex = hit;
                Cursor = (overPill || hit >= 0) ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoveredIndex != -1 || _unreadPillHovered)
            {
                _hoveredIndex = -1;
                _unreadPillHovered = false;
                Cursor = Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();

            if (e.Button == MouseButtons.Left && _hasUnreadBelow && _unreadPillBounds.Contains(e.Location))
            {
                ScrollToBottom();
                return;
            }

            if (e.Button == MouseButtons.Right)
            {
                _contextIndex = HitTestEntry(e.Location);
                bool hasEntry = _contextIndex >= 0 && _contextIndex < _entries.Count;
                _copyTextItem.Enabled = hasEntry;
                _copyLineItem.Enabled = hasEntry;
                _copyAllItem.Enabled = _entries.Count > 0;
                _clearItem.Enabled = _entries.Count > 0;
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            int maxScroll = GetMaxScroll();
            if (maxScroll <= 0) return;

            int next = _scrollY;
            if (e.KeyCode == Keys.PageDown) next += ClientSize.Height - 40;
            else if (e.KeyCode == Keys.PageUp) next -= ClientSize.Height - 40;
            else if (e.KeyCode == Keys.Down) next += 36;
            else if (e.KeyCode == Keys.Up) next -= 36;
            else if (e.KeyCode == Keys.End) next = maxScroll;
            else if (e.KeyCode == Keys.Home) next = 0;
            else return;

            _scrollY = Math.Max(0, Math.Min(maxScroll, next));
            _pinnedToBottom = IsNearBottom();
            if (_pinnedToBottom) _hasUnreadBelow = false;
            SyncScrollBarValue();
            Invalidate();
        }

        private int HitTestEntry(Point location)
        {
            int contentY = location.Y + _scrollY;
            for (int i = 0; i < _entries.Count; i++)
            {
                var rect = _entries[i].BubbleBounds;
                if (location.X >= rect.Left && location.X <= rect.Right &&
                    contentY >= rect.Top && contentY <= rect.Bottom)
                {
                    return i;
                }
            }
            return -1;
        }

        private void CopyEntry(int index, bool includeMeta)
        {
            if (index < 0 || index >= _entries.Count) return;
            var entry = _entries[index];
            string text;
            if (!includeMeta)
            {
                text = entry.Text;
            }
            else if (entry.Kind == ChatEntryKind.Chat)
            {
                text = "[" + entry.Timestamp.ToString("HH:mm:ss") + "] " + entry.Sender + ": " + entry.Text;
            }
            else if (entry.Kind == ChatEntryKind.Broadcast)
            {
                text = "[" + entry.Timestamp.ToString("HH:mm:ss") + "] THÔNG BÁO TỪ SERVER: " + entry.Text;
            }
            else
            {
                text = "[" + entry.Timestamp.ToString("HH:mm:ss") + "] " + entry.Text;
            }

            if (!string.IsNullOrEmpty(text))
            {
                Clipboard.SetText(text);
            }
        }

        private void CopyAllEntries()
        {
            if (_entries.Count == 0) return;
            var sb = new StringBuilder();
            foreach (var entry in _entries)
            {
                if (entry.Kind == ChatEntryKind.Chat)
                {
                    sb.AppendLine("[" + entry.Timestamp.ToString("HH:mm:ss") + "] " + entry.Sender + ": " + entry.Text);
                }
                else if (entry.Kind == ChatEntryKind.Broadcast)
                {
                    sb.AppendLine("[" + entry.Timestamp.ToString("HH:mm:ss") + "] THÔNG BÁO TỪ SERVER: " + entry.Text);
                }
                else
                {
                    sb.AppendLine("[" + entry.Timestamp.ToString("HH:mm:ss") + "] " + entry.Text);
                }
            }
            Clipboard.SetText(sb.ToString().TrimEnd());
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.Clear(ChatTheme.ChatCanvasBackground);

            int viewportWidth = GetViewportWidth();

            if (_entries.Count == 0)
            {
                DrawEmptyState(g, viewportWidth, ClientSize.Height);
                return;
            }

            int viewTop = _scrollY;
            int viewBottom = _scrollY + ClientSize.Height;

            for (int i = 0; i < _entries.Count; i++)
            {
                var item = _entries[i];
                if (item.Top + item.Height < viewTop - 20) continue;
                if (item.Top > viewBottom + 20) break;

                if (item.Kind == ChatEntryKind.Chat)
                {
                    DrawChatBubble(g, item, i == _hoveredIndex);
                }
                else if (item.Kind == ChatEntryKind.Broadcast)
                {
                    DrawBroadcastCard(g, item);
                }
                else
                {
                    DrawNoticePill(g, item);
                }
            }

            if (_hasUnreadBelow)
            {
                DrawUnreadPill(g, viewportWidth);
            }
        }

        private void DrawChatBubble(Graphics g, ChatEntry item, bool hovered)
        {
            var screenRect = new Rectangle(
                item.BubbleBounds.X,
                item.BubbleBounds.Y - _scrollY,
                item.BubbleBounds.Width,
                item.BubbleBounds.Height);

            if (!item.IsOwn && !item.IsGrouped)
            {
                int avatarX = SidePadding;
                int avatarY = screenRect.Top;
                DrawAvatar(g, new RectangleF(avatarX, avatarY, AvatarSize, AvatarSize), item.Sender);
            }

            var rectF = new RectangleF(screenRect.X, screenRect.Y, screenRect.Width, screenRect.Height);

            if (item.IsOwn)
            {
                using (var path = ChatTheme.CreateBubblePath(rectF, 14f, isOwn: true))
                using (var brush = new LinearGradientBrush(
                    screenRect,
                    hovered ? ChatTheme.PrimaryHover : ChatTheme.OwnBubbleTop,
                    hovered ? ChatTheme.PrimaryPressed : ChatTheme.OwnBubbleBottom,
                    90f))
                {
                    g.FillPath(brush, path);
                }
            }
            else
            {
                // Subtle drop shadow
                var shadowRect = new RectangleF(rectF.X, rectF.Y + 1.5f, rectF.Width, rectF.Height);
                using (var shadowPath = ChatTheme.CreateBubblePath(shadowRect, 14f, isOwn: false))
                using (var shadowBrush = new SolidBrush(Color.FromArgb(14, 15, 23, 42)))
                {
                    g.FillPath(shadowBrush, shadowPath);
                }

                using (var path = ChatTheme.CreateBubblePath(rectF, 14f, isOwn: false))
                using (var fill = new SolidBrush(hovered ? ChatTheme.OtherBubbleHover : ChatTheme.OtherBubbleBack))
                using (var border = new Pen(hovered ? ChatTheme.InputBorder : ChatTheme.OtherBubbleBorder, 1f))
                {
                    g.FillPath(fill, path);
                    g.DrawPath(border, path);
                }
            }

            const int padH = 13;
            const int padV = 9;
            int textX = screenRect.X + padH;
            int textY = screenRect.Y + padV;
            int innerWidth = screenRect.Width - padH * 2;

            if (!item.IsOwn && !item.IsGrouped)
            {
                var senderColor = ChatTheme.GetAvatarColor(item.Sender);
                var senderRect = new Rectangle(textX, textY, innerWidth, 24);
                var senderSize = TextRenderer.MeasureText(g, item.Sender, ChatTheme.SmallBoldFont, new Size(innerWidth, 24), TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
                TextRenderer.DrawText(
                    g,
                    item.Sender,
                    ChatTheme.SmallBoldFont,
                    senderRect,
                    senderColor,
                    TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
                textY += senderSize.Height + 3;
            }

            var bodyFlags = TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
            var bodySize = TextRenderer.MeasureText(g, item.Text, ChatTheme.BodyFont, new Size(innerWidth, int.MaxValue), bodyFlags);
            var bodyRect = new Rectangle(textX, textY, innerWidth, bodySize.Height + 2);

            TextRenderer.DrawText(
                g,
                item.Text,
                ChatTheme.BodyFont,
                bodyRect,
                item.IsOwn ? Color.White : ChatTheme.TextPrimary,
                bodyFlags);

            string timeText = item.Timestamp.ToString("HH:mm");
            var timeRect = new Rectangle(textX, screenRect.Bottom - 21, innerWidth, 16);
            TextRenderer.DrawText(
                g,
                timeText,
                ChatTheme.CaptionFont,
                timeRect,
                item.IsOwn ? ChatTheme.OwnBubbleTimestamp : ChatTheme.TextMuted,
                TextFormatFlags.Right | TextFormatFlags.Bottom | TextFormatFlags.NoPadding);
        }

        private void DrawNoticePill(Graphics g, ChatEntry item)
        {
            var screenRect = new Rectangle(
                item.BubbleBounds.X,
                item.BubbleBounds.Y - _scrollY,
                item.BubbleBounds.Width,
                item.BubbleBounds.Height);

            var rectF = new RectangleF(screenRect.X, screenRect.Y, screenRect.Width, screenRect.Height);
            bool isError = item.Kind == ChatEntryKind.Error;

            Color back = isError ? ChatTheme.DangerSoft : Color.FromArgb(232, 238, 246);
            Color border = isError ? ChatTheme.DangerBorder : Color.FromArgb(214, 223, 235);
            Color text = isError ? ChatTheme.DangerHover : ChatTheme.TextSecondary;

            using (var path = ChatTheme.CreateRoundedRect(rectF, 12f))
            using (var backBrush = new SolidBrush(back))
            using (var borderPen = new Pen(border, 1f))
            {
                g.FillPath(backBrush, path);
                g.DrawPath(borderPen, path);
            }

            string combined = item.Timestamp.ToString("HH:mm") + "  •  " + item.Text;
            var textRect = new Rectangle(screenRect.X + 14, screenRect.Y + 6, screenRect.Width - 28, screenRect.Height - 12);
            TextRenderer.DrawText(
                g,
                combined,
                ChatTheme.SmallFont,
                textRect,
                text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
        }

        private void DrawBroadcastCard(Graphics g, ChatEntry item)
        {
            var bounds = new Rectangle(item.BubbleBounds.X, item.BubbleBounds.Y - _scrollY, item.BubbleBounds.Width, item.BubbleBounds.Height);
            var rect = new RectangleF(bounds.X, bounds.Y, bounds.Width, bounds.Height);
            var shadowRect = new RectangleF(rect.X, rect.Y + 2, rect.Width, rect.Height);
            using (var shadowPath = ChatTheme.CreateRoundedRect(shadowRect, 14f))
            using (var shadowBrush = new SolidBrush(Color.FromArgb(24, 15, 23, 42)))
                g.FillPath(shadowBrush, shadowPath);

            using (var path = ChatTheme.CreateRoundedRect(rect, 14f))
            using (var fill = new SolidBrush(Color.FromArgb(239, 246, 255)))
            using (var border = new Pen(Color.FromArgb(147, 197, 253), 1.2f))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }

            using (var accent = new SolidBrush(ChatTheme.Primary))
            using (var accentPath = ChatTheme.CreateRoundedRect(new RectangleF(bounds.X, bounds.Y, 7, bounds.Height), 4f))
                g.FillPath(accent, accentPath);

            const int pad = 18;
            int contentX = bounds.X + pad;
            int bodyY = bounds.Y + 14 + 21 + 8;
            TextRenderer.DrawText(g, "THÔNG BÁO TỪ SERVER", ChatTheme.SmallBoldFont,
                new Rectangle(contentX, bounds.Y + 13, bounds.Width - pad * 2, 21), ChatTheme.Primary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            var bodyRect = new Rectangle(contentX, bodyY, bounds.Width - pad * 2, Math.Max(20, bounds.Height - (bodyY - bounds.Y) - 38));
            TextRenderer.DrawText(g, item.Text, ChatTheme.BodyBoldFont, bodyRect, ChatTheme.TextPrimary,
                TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, item.Timestamp.ToString("dd/MM/yyyy  HH:mm:ss"), ChatTheme.CaptionFont,
                new Rectangle(contentX, bounds.Bottom - 28, bounds.Width - pad * 2, 16), ChatTheme.TextSecondary,
                TextFormatFlags.Right | TextFormatFlags.Bottom | TextFormatFlags.NoPadding);
        }

        private void DrawUnreadPill(Graphics g, int viewportWidth)
        {
            const string label = "↓ Tin nhắn mới";
            int pillW = 136;
            int pillH = 32;
            _unreadPillBounds = new Rectangle((viewportWidth - pillW) / 2, ClientSize.Height - pillH - 14, pillW, pillH);

            var rectF = new RectangleF(_unreadPillBounds.X, _unreadPillBounds.Y, pillW, pillH);
            using (var shadowPath = ChatTheme.CreateRoundedRect(new RectangleF(rectF.X, rectF.Y + 2f, rectF.Width, rectF.Height), 16f))
            using (var shadowBrush = new SolidBrush(Color.FromArgb(35, 15, 23, 42)))
            {
                g.FillPath(shadowBrush, shadowPath);
            }

            using (var path = ChatTheme.CreateRoundedRect(rectF, 16f))
            using (var brush = new SolidBrush(_unreadPillHovered ? ChatTheme.PrimaryHover : ChatTheme.Primary))
            {
                g.FillPath(brush, path);
            }

            TextRenderer.DrawText(
                g,
                label,
                ChatTheme.SmallBoldFont,
                _unreadPillBounds,
                Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private static void DrawAvatar(Graphics g, RectangleF bounds, string name)
        {
            var bg = ChatTheme.GetAvatarColor(name);
            using (var brush = new SolidBrush(bg))
            {
                g.FillEllipse(brush, bounds);
            }

            string initials = ChatTheme.GetInitials(name);
            var textRect = Rectangle.Round(bounds);
            TextRenderer.DrawText(
                g,
                initials,
                ChatTheme.SmallBoldFont,
                textRect,
                Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private static void DrawEmptyState(Graphics g, int width, int height)
        {
            int cx = width / 2;
            int cy = Math.Max(140, height / 2 - 18);

            // Soft circular halo
            using (var haloBrush = new SolidBrush(ChatTheme.PrimarySoft))
            {
                g.FillEllipse(haloBrush, cx - 44, cy - 88, 88, 88);
            }

            // Two overlapping vector chat bubbles
            using (var backBubble = ChatTheme.CreateRoundedRect(new RectangleF(cx - 26, cy - 66, 36, 26), 8f))
            using (var backBrush = new SolidBrush(Color.FromArgb(191, 219, 254)))
            {
                g.FillPath(backBrush, backBubble);
            }

            using (var frontBubble = ChatTheme.CreateRoundedRect(new RectangleF(cx - 10, cy - 52, 36, 26), 8f))
            using (var frontBrush = new SolidBrush(ChatTheme.Primary))
            {
                g.FillPath(frontBrush, frontBubble);
            }

            using (var dotBrush = new SolidBrush(Color.White))
            {
                g.FillEllipse(dotBrush, cx - 1, cy - 41, 4, 4);
                g.FillEllipse(dotBrush, cx + 6, cy - 41, 4, 4);
                g.FillEllipse(dotBrush, cx + 13, cy - 41, 4, 4);
            }

            var titleRect = new Rectangle(24, cy + 12, Math.Max(100, width - 48), 28);
            TextRenderer.DrawText(
                g,
                "Chào mừng đến với NET TALK",
                ChatTheme.RoomTitleFont,
                titleRect,
                ChatTheme.TextPrimary,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.NoPadding);

            var subRect = new Rectangle(32, cy + 44, Math.Max(100, width - 64), 48);
            TextRenderer.DrawText(
                g,
                "Nhập Server IP, port, tài khoản và mật khẩu ở thanh trên\nrồi nhấn Đăng nhập để bắt đầu trò chuyện.",
                ChatTheme.BodyFont,
                subRect,
                ChatTheme.TextSecondary,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
        }
    }
}
