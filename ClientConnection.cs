using System.Net;
using System.Net.Sockets;
using System.Text;

namespace YMH219_ChatApp
{
    public class ClientConnection
    {
        private readonly TcpClient _client;
        private readonly StreamReader _reader;
        private readonly StreamWriter _writer;
        private readonly SemaphoreSlim _sendLock = new SemaphoreSlim(1, 1);

        public string UserName { get; set; } = string.Empty;
        public string IpAddress { get; }
        public DateTime ConnectedAt { get;  }

        public ClientConnection(TcpClient client)
        {
            _client = client;

            NetworkStream stream = client.GetStream();

            _reader = new StreamReader(stream, Encoding.UTF8);

            _writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };

            IpAddress = (client.Client.RemoteEndPoint as IPEndPoint)?.Address.ToString() ?? "bilinmiyor";

            ConnectedAt = DateTime.Now;
        }

        public Task<string?> ReadLineAsync()
        {
            return _reader.ReadLineAsync();
        }

        public async Task SendAsync(string line)
        {
            await _sendLock.WaitAsync();

            try
            {
                await _writer.WriteLineAsync(line);
            }
            finally
            {
                _sendLock.Release();
            }
        }

        public void Close()
        {
            _client.Close();
        }
    }
}