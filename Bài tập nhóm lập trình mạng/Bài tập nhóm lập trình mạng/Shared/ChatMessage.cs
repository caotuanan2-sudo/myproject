using System;
using System.Collections.Generic;

namespace Chat.Shared
{
    public sealed class ChatMessage
    {
        public string Type { get; set; }
        public string Sender { get; set; }
        public string Text { get; set; }
        public bool Success { get; set; }
        public List<string> Users { get; set; }
        public string Recipient { get; set; }
        public string Room { get; set; }
        public string Action { get; set; }
        public List<string> Rooms { get; set; }
        public List<string> JoinedRooms { get; set; }
        public string Password { get; set; }
        public string Id { get; set; }
        public DateTime SentAtUtc { get; set; }
        public bool IsOffline { get; set; }
    }
}
