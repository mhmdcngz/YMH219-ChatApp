using System.Net.Sockets;

namespace YMH219_ChatApp
{
    public partial class ServerForm : Form
    {
        private readonly ChatServer _server = new ChatServer();

        public ServerForm()
        {
            InitializeComponent();

            btnStart.Click += BtnStart_Click;
            btnStop.Click += BtnStop_Click;
            FormClosing += ServerForm_FormClosing;

            _server.ClientConnected += Server_ClientConnected;
            _server.ClientDisconnected += Server_ClientDisconnected;
            _server.MessageReceived += Server_MessageReceived;
            _server.ErrorOccurred += Server_ErrorOccurred;

            SetRunningState(false);
        }

        private void BtnStart_Click(object? sender, EventArgs e)
        {
            int port = (int)numPort.Value;

            try
            {
                _server.Start(port);
            }
            catch (SocketException ex)
            {
                MessageBox.Show("Sunucu başlatılamadı: " + ex.Message, "Hata",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            AddLog($"[{DateTime.Now:HH:mm}] Sunucu {port} portunda başlatıldı.");
            SetRunningState(true);
        }

        private void BtnStop_Click(object? sender, EventArgs e)
        {
            _server.Stop();
            lvClients.Items.Clear();
            AddLog($"[{DateTime.Now:HH:mm}] Sunucu durduruldu.");
            SetRunningState(false);
        }

        private void ServerForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _server.Stop();
        }

        private void Server_ClientConnected(object? sender, ClientConnection client)
        {
            RunOnUi(() =>
            {
                ListViewItem item = new ListViewItem(client.UserName);
                item.SubItems.Add(client.IpAddress);
                item.SubItems.Add(client.ConnectedAt.ToString("HH:mm:ss"));
                item.Tag = client;
                lvClients.Items.Add(item);
            });
        }

        private void Server_ClientDisconnected(object? sender, ClientConnection client)
        {
            RunOnUi(() =>
            {
                foreach (ListViewItem item in lvClients.Items)
                {
                    if (item.Tag == client)
                    {
                        lvClients.Items.Remove(item);
                        break;
                    }
                }
            });
        }

        private void Server_MessageReceived(object? sender, ChatMessage message)
        {
            RunOnUi(() => AddLog(message.ToString()));
        }

        private void Server_ErrorOccurred(object? sender, string error)
        {
            RunOnUi(() => AddLog($"[{DateTime.Now:HH:mm}] HATA: {error}"));
        }

        private void RunOnUi(Action action)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            try
            {
                BeginInvoke(action);
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void AddLog(string text)
        {
            lstLog.Items.Add(text);
            lstLog.TopIndex = lstLog.Items.Count - 1;
        }

        private void SetRunningState(bool running)
        {
            btnStart.Enabled = !running;
            btnStop.Enabled = running;
            numPort.Enabled = !running;
            lblStatus.Text = running ? "Durum: Çalışıyor" : "Durum: Kapalı";
        }
    }
}
