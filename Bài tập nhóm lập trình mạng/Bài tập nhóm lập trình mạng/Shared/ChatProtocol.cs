using System;
using System.Text;
using System.Web.Script.Serialization;

namespace Chat.Shared
{
    public static class MessageTypes
    {
        public const string Login = "login";
        public const string LoginResult = "login_result";
        public const string Register = "register";
        public const string UserList = "user_list";
        public const string ContactList = "contact_list";
        public const string Chat = "chat";
        public const string System = "system";
        public const string Broadcast = "broadcast";
        public const string Private = "private";
        public const string PrivateQueued = "private_queued";
        public const string PrivateAck = "private_ack";
        public const string CreateGroup = "group_create";
        public const string JoinGroup = "group_join";
        public const string LeaveGroup = "group_leave";
        public const string GroupChat = "group_chat";
        public const string GroupResult = "group_result";
        public const string GroupList = "group_list";
    }

    public static class ChatProtocol
    {
        public const int MaximumMessageLength = 4096;
        private static readonly JavaScriptSerializer Serializer = new JavaScriptSerializer { MaxJsonLength = MaximumMessageLength };

        public static string Serialize(ChatMessage message)
        {
            string json;
            lock (Serializer) { json = Serializer.Serialize(message); }
            if (Encoding.UTF8.GetByteCount(json) > MaximumMessageLength) throw new InvalidOperationException("Thông điệp vượt quá giới hạn cho phép.");
            return json;
        }

        public static ChatMessage Deserialize(string json)
        {
            if (string.IsNullOrWhiteSpace(json) || Encoding.UTF8.GetByteCount(json) > MaximumMessageLength) throw new InvalidOperationException("Thông điệp không hợp lệ hoặc quá dài.");
            lock (Serializer) { return Serializer.Deserialize<ChatMessage>(json); }
        }
    }
}
