using System.Net.Sockets;
using System.Text;

namespace YMH219_ChatApp
{
    public class ChatClient
    {
        private readonly SemaphoreSlim _sendLock = new SemaphoreSlim(1, 1);
        private TcpClient? _client;
        private StreamWriter? _writer;
        private volatile bool _isConnected;
        private volatile bool _closedByUser;

        public bool IsConnected => _isConnected;
        public string UserName { get; private set; } = string.Empty;

        public event EventHandler<ChatMessage>? MessageReceived;
        public event EventHandler<string>? Disconnected;

        public async Task ConnectAsync(string host, int port, string userName)
        {
            if (_isConnected)
                return;

            TcpClient client = new TcpClient();
            StreamReader reader;
            StreamWriter writer;

            try
            {
                using CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                await client.ConnectAsync(host, port, cts.Token);

                NetworkStream stream = client.GetStream();
                reader = new StreamReader(stream, Encoding.UTF8);
                writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };

                await writer.WriteLineAsync(userName);
            }
            catch
            {
                client.Close();
                throw;
            }

            _client = client;
            _writer = writer;
            UserName = userName;
            _closedByUser = false;
            _isConnected = true;

            _ = Task.Run(() => ListenLoopAsync(reader));
        }

        public async Task<bool> SendAsync(string text)
        {
            StreamWriter? writer = _writer;
            if (!_isConnected || writer == null)
                return false;

            await _sendLock.WaitAsync();
            try
            {
                await writer.WriteLineAsync(text);
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
            {
                _client?.Close();
                return false;
            }
            finally
            {
                _sendLock.Release();
            }
        }

        public void Disconnect()
        {
            if (!_isConnected)
                return;

            _closedByUser = true;
            _client?.Close();
        }

        private async Task ListenLoopAsync(StreamReader reader)
        {
            string reason = "Sunucu bağlantıyı kapattı.";

            try
            {
                while (true)
                {
                    string? line = await reader.ReadLineAsync();
                    if (line == null)
                        break;

                    ChatMessage? message = ChatMessage.FromLine(line);
                    if (message != null)
                        MessageReceived?.Invoke(this, message);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
            {
                reason = "Sunucuyla bağlantı koptu.";
            }
            finally
            {
                if (_closedByUser)
                    reason = "Bağlantı kesildi.";

                _isConnected = false;
                _client?.Close();
                _client = null;
                _writer = null;

                Disconnected?.Invoke(this, reason);
            }
        }
    }
}