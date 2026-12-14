using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Script.Serialization;

namespace Chat.Server
{
    internal sealed class ServerStore
    {
        private const int PasswordIterations = 120000;
        private const int PasswordSaltBytes = 16;
        private const int PasswordHashBytes = 32;
        private readonly object _gate = new object();
        private readonly JavaScriptSerializer _serializer = new JavaScriptSerializer { MaxJsonLength = 20 * 1024 * 1024 };
        private readonly string _filePath;
        private StoreData _data;

        public ServerStore()
        {
            var directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NetTalkChat");
            Directory.CreateDirectory(directory);
            _filePath = Path.Combine(directory, "server-data.json");
            Load();
        }

        public bool Register(string userName, string password, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8 || password.Length > 64)
            { error = "Mật khẩu cần có từ 8 đến 64 ký tự."; return false; }

            lock (_gate)
            {
                if (_data.Accounts.Any(account => string.Equals(account.UserName, userName, StringComparison.OrdinalIgnoreCase)))
                { error = "Tên tài khoản đã được đăng ký."; return false; }

                byte[] salt = new byte[PasswordSaltBytes];
                using (var random = RandomNumberGenerator.Create()) random.GetBytes(salt);
                byte[] hash;
                using (var derive = new Rfc2898DeriveBytes(password, salt, PasswordIterations)) hash = derive.GetBytes(PasswordHashBytes);
                var newAccount = new AccountRecord
                {
                    UserName = userName,
                    Salt = Convert.ToBase64String(salt),
                    PasswordHash = Convert.ToBase64String(hash),
                    Iterations = PasswordIterations
                };
                _data.Accounts.Add(newAccount);
                try { Save(); }
                catch { _data.Accounts.Remove(newAccount); throw; }
                return true;
            }
        }

        public bool Authenticate(string userName, string password)
        {
            lock (_gate)
            {
                var account = _data.Accounts.FirstOrDefault(item => string.Equals(item.UserName, userName, StringComparison.OrdinalIgnoreCase));
                if (account == null || string.IsNullOrEmpty(password)) return false;
                try
                {
                    var salt = Convert.FromBase64String(account.Salt);
                    var expected = Convert.FromBase64String(account.PasswordHash);
                    byte[] actual;
                    using (var derive = new Rfc2898DeriveBytes(password, salt, account.Iterations)) actual = derive.GetBytes(expected.Length);
                    if (actual.Length != expected.Length) return false;
                    int difference = 0;
                    for (int i = 0; i < actual.Length; i++) difference |= actual[i] ^ expected[i];
                    return difference == 0;
                }
                catch { return false; }
            }
        }

        public bool AccountExists(string userName)
        {
            lock (_gate)
                return _data.Accounts.Any(item => string.Equals(item.UserName, userName, StringComparison.OrdinalIgnoreCase));
        }

        public List<string> GetAccountNames()
        {
            lock (_gate)
                return _data.Accounts.Select(item => item.UserName).OrderBy(name => name, StringComparer.OrdinalIgnoreCase).ToList();
        }

        public void QueuePrivateMessage(PendingMessage message)
        {
            lock (_gate)
            {
                if (_data.PendingMessages.Any(item => item.Id == message.Id)) return;
                _data.PendingMessages.Add(message);
                try { Save(); }
                catch { _data.PendingMessages.Remove(message); throw; }
            }
        }

        public List<PendingMessage> GetPendingMessages(string recipient)
        {
            lock (_gate)
                return _data.PendingMessages.Where(item => string.Equals(item.Recipient, recipient, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(item => item.SentAtUtc).ToList();
        }

        public bool AcknowledgePrivateMessage(string recipient, string id)
        {
            lock (_gate)
            {
                var removed = _data.PendingMessages.Where(item => item.Id == id && string.Equals(item.Recipient, recipient, StringComparison.OrdinalIgnoreCase)).ToList();
                if (removed.Count == 0) return false;
                foreach (var item in removed) _data.PendingMessages.Remove(item);
                try { Save(); }
                catch { _data.PendingMessages.AddRange(removed); throw; }
                return true;
            }
        }

        private void Load()
        {
            lock (_gate)
            {
                if (!File.Exists(_filePath)) { _data = new StoreData(); return; }
                try
                {
                    _data = _serializer.Deserialize<StoreData>(File.ReadAllText(_filePath, Encoding.UTF8)) ?? new StoreData();
                    if (_data.Accounts == null) _data.Accounts = new List<AccountRecord>();
                    if (_data.PendingMessages == null) _data.PendingMessages = new List<PendingMessage>();
                }
                catch (Exception ex)
                {
                    throw new InvalidDataException("Không đọc được dữ liệu tài khoản/tin nhắn của Server tại " + _filePath + ".", ex);
                }
            }
        }

        private void Save()
        {
            string temporaryPath = _filePath + ".tmp";
            File.WriteAllText(temporaryPath, _serializer.Serialize(_data), new UTF8Encoding(false));
            if (File.Exists(_filePath)) File.Replace(temporaryPath, _filePath, null);
            else File.Move(temporaryPath, _filePath);
        }

        internal sealed class StoreData
        {
            public List<AccountRecord> Accounts { get; set; }
            public List<PendingMessage> PendingMessages { get; set; }
            public StoreData() { Accounts = new List<AccountRecord>(); PendingMessages = new List<PendingMessage>(); }
        }

        internal sealed class AccountRecord
        {
            public string UserName { get; set; }
            public string Salt { get; set; }
            public string PasswordHash { get; set; }
            public int Iterations { get; set; }
        }

        internal sealed class PendingMessage
        {
            public string Id { get; set; }
            public string Sender { get; set; }
            public string Recipient { get; set; }
            public string Text { get; set; }
            public DateTime SentAtUtc { get; set; }
        }
    }
}
