using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Chat.Shared;

namespace Chat.Server
{
    internal sealed class ClientSession : IDisposable
    {
        private readonly TcpClient _client;
        private readonly StreamReader _reader;
        private readonly StreamWriter _writer;
        private readonly SemaphoreSlim _writeLock = new SemaphoreSlim(1, 1);
        public string UserName { get; set; }

        public ClientSession(TcpClient client)
        {
            _client = client;
            _client.NoDelay = true;
            var stream = client.GetStream();
            _reader = new StreamReader(stream, new UTF8Encoding(false), false, 1024, true);
            _writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true, NewLine = "\n" };
        }

        public Task<string> ReadLineAsync() { return _reader.ReadLineAsync(); }
        public async Task SendAsync(ChatMessage message)
        {
            await _writeLock.WaitAsync().ConfigureAwait(false);
            try { await _writer.WriteLineAsync(ChatProtocol.Serialize(message)).ConfigureAwait(false); }
            finally { _writeLock.Release(); }
        }
        public void Dispose()
        { try { _client.Close(); } catch { } }
    }
}
