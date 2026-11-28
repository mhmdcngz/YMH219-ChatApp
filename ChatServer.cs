using System.Net;
using System.Net.Sockets;

namespace YMH219_ChatApp
{
    public class ChatServer
    {
        private const string ServerName = "Sunucu";

        private readonly List<ClientConnection> _clients = new List<ClientConnection>();
        private readonly object _clientsLock = new object();
        private TcpListener? _listener;
        private volatile bool _isRunning;

        public bool IsRunning => _isRunning;

        public event EventHandler<ClientConnection>? ClientConnected;
        public event EventHandler<ClientConnection>? ClientDisconnected;
        public event EventHandler<ChatMessage>? MessageReceived;
        public event EventHandler<string>? ErrorOccurred;

        public void Start(int port)
        {
            if (_isRunning)
                return;

            TcpListener listener = new TcpListener(IPAddress.Any, port);
            listener.Start();

            _listener = listener;
            _isRunning = true;

            _ = Task.Run(() => AcceptLoopAsync(listener));
        }

        public void Stop()
        {
            if (!_isRunning)
                return;

            _isRunning = false;
            _listener?.Stop();
            _listener = null;

            ClientConnection[] clients;
            lock (_clientsLock)
            {
                clients = _clients.ToArray();
                _clients.Clear();
            }

            foreach (ClientConnection client in clients)
            {
                client.Close();
            }
        }

        private async Task AcceptLoopAsync(TcpListener listener)
        {
            while (_isRunning)
            {
                try
                {
                    TcpClient tcpClient = await listener.AcceptTcpClientAsync();
                    ClientConnection client = new ClientConnection(tcpClient);
                    _ = HandleClientAsync(client);
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                catch (SocketException ex)
                {
                    if (!_isRunning)
                        break;

                    ErrorOccurred?.Invoke(this, "Bağlantı kabul edilemedi: " + ex.Message);
                }
            }
        }

        private async Task HandleClientAsync(ClientConnection client)
        {
            try
            {
                string? userName = await client.ReadLineAsync();
                userName = userName?.Replace("|", "").Trim();
                if (string.IsNullOrEmpty(userName))
                    return;

                client.UserName = userName;

                lock (_clientsLock)
                {
                    if (!_isRunning)
                        return;

                    _clients.Add(client);
                }

                ClientConnected?.Invoke(this, client);
                await PublishAsync(new ChatMessage(ServerName, userName + " sohbete katıldı.", DateTime.Now));

                while (true)
                {
                    string? line = await client.ReadLineAsync();
                    if (line == null)
                        break;

                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    await PublishAsync(new ChatMessage(client.UserName, line, DateTime.Now));
                }
            }
            catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
            {
            }
            finally
            {
                client.Close();

                bool removed;
                lock (_clientsLock)
                {
                    removed = _clients.Remove(client);
                }

                if (removed)
                {
                    ClientDisconnected?.Invoke(this, client);
                    await PublishAsync(new ChatMessage(ServerName, client.UserName + " sohbetten ayrıldı.", DateTime.Now));
                }
            }
        }

        private async Task PublishAsync(ChatMessage message)
        {
            MessageReceived?.Invoke(this, message);

            ClientConnection[] targets;
            lock (_clientsLock)
            {
                targets = _clients.ToArray();
            }

            string line = message.ToLine();
            foreach (ClientConnection target in targets)
            {
                try
                {
                    await target.SendAsync(line);
                }
                catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
                {
                    target.Close();
                }
            }
        }
    }
}