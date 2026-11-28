using System.Net.Sockets;

namespace YMH219_ChatApp
{
    public partial class ClientForm : Form
    {
        private readonly ChatClient _client = new ChatClient();

        public ClientForm()
        {
            InitializeComponent();

            btnConnect.Click += BtnConnect_Click;
            btnDisconnect.Click += BtnDisconnect_Click;
            btnSend.Click += BtnSend_Click;
            btnSave.Click += BtnSave_Click;
            FormClosing += ClientForm_FormClosing;

            _client.MessageReceived += Client_MessageReceived;
            _client.Disconnected += Client_Disconnected;

            SetConnectedState(false);
        }

        private async void BtnConnect_Click(object? sender, EventArgs e)
        {
            string host = txtHost.Text.Trim();
            string userName = txtUserName.Text.Trim();
            int port = (int)numPort.Value;

            if (host.Length == 0)
            {
                ShowWarning("Sunucu adresi boş olamaz.");
                return;
            }

            if (userName.Length == 0)
            {
                ShowWarning("Kullanıcı adı boş olamaz.");
                return;
            }

            if (userName.Contains('|'))
            {
                ShowWarning("Kullanıcı adında '|' karakteri kullanılamaz.");
                return;
            }

            btnConnect.Enabled = false;
            lblStatus.Text = "Durum: Bağlanıyor...";
            lstMessages.Items.Clear();

            try
            {
                await _client.ConnectAsync(host, port, userName);
            }
            catch (Exception ex) when (ex is SocketException || ex is IOException || ex is OperationCanceledException)
            {
                string reason = ex is OperationCanceledException
                    ? "Sunucu yanıt vermedi (zaman aşımı)."
                    : ex.Message;

                SetConnectedState(false);
                MessageBox.Show("Sunucuya bağlanılamadı: " + reason, "Bağlantı Hatası",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SetConnectedState(true);
            txtMessage.Focus();
        }

        private void BtnDisconnect_Click(object? sender, EventArgs e)
        {
            _client.Disconnect();
        }

        private async void BtnSend_Click(object? sender, EventArgs e)
        {
            string text = txtMessage.Text.Trim();
            if (text.Length == 0)
                return;

            bool sent = await _client.SendAsync(text);
            if (sent)
                txtMessage.Clear();

            txtMessage.Focus();
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (lstMessages.Items.Count == 0)
            {
                ShowWarning("Kaydedilecek mesaj yok.");
                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Metin dosyası (*.txt)|*.txt";
            dialog.FileName = $"sohbet_{DateTime.Now:yyyy-MM-dd_HHmm}.txt";

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                string[] lines = lstMessages.Items.Cast<string>().ToArray();
                File.WriteAllLines(dialog.FileName, lines);
                MessageBox.Show("Mesaj geçmişi kaydedildi.", "Bilgi",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClientForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _client.Disconnect();
        }

        private void Client_MessageReceived(object? sender, ChatMessage message)
        {
            RunOnUi(() => AddMessage(message.ToString()));
        }

        private void Client_Disconnected(object? sender, string reason)
        {
            RunOnUi(() =>
            {
                AddMessage($"[{DateTime.Now:HH:mm}] {reason}");
                SetConnectedState(false);
                lblStatus.Text = "Durum: " + reason;
            });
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

        private void AddMessage(string text)
        {
            lstMessages.Items.Add(text);
            lstMessages.TopIndex = lstMessages.Items.Count - 1;
        }

        private void ShowWarning(string text)
        {
            MessageBox.Show(text, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void SetConnectedState(bool connected)
        {
            btnConnect.Enabled = !connected;
            btnDisconnect.Enabled = connected;
            btnSend.Enabled = connected;
            txtMessage.Enabled = connected;
            txtHost.Enabled = !connected;
            numPort.Enabled = !connected;
            txtUserName.Enabled = !connected;

            lblStatus.Text = connected ? $"Durum: Bağlı ({_client.UserName})" : "Durum: Bağlı değil";
            Text = connected ? $"Chat İstemcisi - {_client.UserName}" : "Chat İstemcisi";
        }
    }
}
