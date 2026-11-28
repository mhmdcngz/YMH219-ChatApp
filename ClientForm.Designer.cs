namespace YMH219_ChatApp
{
    partial class ClientForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblHost = new Label();
            txtHost = new TextBox();
            lblPort = new Label();
            numPort = new NumericUpDown();
            lblUserName = new Label();
            txtUserName = new TextBox();
            btnConnect = new Button();
            btnDisconnect = new Button();
            lstMessages = new ListBox();
            txtMessage = new TextBox();
            btnSend = new Button();
            lblStatus = new Label();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
            SuspendLayout();
            //
            // lblHost
            //
            lblHost.AutoSize = true;
            lblHost.Location = new Point(12, 15);
            lblHost.Name = "lblHost";
            lblHost.Size = new Size(77, 20);
            lblHost.TabIndex = 0;
            lblHost.Text = "Sunucu IP:";
            //
            // txtHost
            //
            txtHost.Location = new Point(95, 12);
            txtHost.Name = "txtHost";
            txtHost.Size = new Size(130, 27);
            txtHost.TabIndex = 1;
            txtHost.Text = "127.0.0.1";
            //
            // lblPort
            //
            lblPort.AutoSize = true;
            lblPort.Location = new Point(240, 15);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(38, 20);
            lblPort.TabIndex = 2;
            lblPort.Text = "Port:";
            //
            // numPort
            //
            numPort.Location = new Point(285, 12);
            numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            numPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPort.Name = "numPort";
            numPort.Size = new Size(80, 27);
            numPort.TabIndex = 3;
            numPort.Value = new decimal(new int[] { 5000, 0, 0, 0 });
            //
            // lblUserName
            //
            lblUserName.AutoSize = true;
            lblUserName.Location = new Point(12, 50);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(97, 20);
            lblUserName.TabIndex = 4;
            lblUserName.Text = "Kullanıcı adı:";
            //
            // txtUserName
            //
            txtUserName.Location = new Point(115, 47);
            txtUserName.MaxLength = 20;
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(150, 27);
            txtUserName.TabIndex = 5;
            //
            // btnConnect
            //
            btnConnect.Location = new Point(280, 45);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(100, 27);
            btnConnect.TabIndex = 6;
            btnConnect.Text = "Bağlan";
            btnConnect.UseVisualStyleBackColor = true;
            //
            // btnDisconnect
            //
            btnDisconnect.Location = new Point(390, 45);
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new Size(118, 27);
            btnDisconnect.TabIndex = 7;
            btnDisconnect.Text = "Bağlantıyı Kes";
            btnDisconnect.UseVisualStyleBackColor = true;
            //
            // lstMessages
            //
            lstMessages.FormattingEnabled = true;
            lstMessages.Location = new Point(12, 85);
            lstMessages.Name = "lstMessages";
            lstMessages.Size = new Size(496, 320);
            lstMessages.TabIndex = 8;
            //
            // txtMessage
            //
            txtMessage.Location = new Point(12, 415);
            txtMessage.MaxLength = 500;
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(390, 27);
            txtMessage.TabIndex = 9;
            //
            // btnSend
            //
            btnSend.Location = new Point(410, 413);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(98, 27);
            btnSend.TabIndex = 10;
            btnSend.Text = "Gönder";
            btnSend.UseVisualStyleBackColor = true;
            //
            // lblStatus
            //
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 450);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(136, 20);
            lblStatus.TabIndex = 11;
            lblStatus.Text = "Durum: Bağlı değil";
            //
            // btnSave
            //
            btnSave.Location = new Point(390, 445);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(118, 27);
            btnSave.TabIndex = 12;
            btnSave.Text = "Geçmişi Kaydet";
            btnSave.UseVisualStyleBackColor = true;
            //
            // ClientForm
            //
            AcceptButton = btnSend;
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 480);
            Controls.Add(btnSave);
            Controls.Add(lblStatus);
            Controls.Add(btnSend);
            Controls.Add(txtMessage);
            Controls.Add(lstMessages);
            Controls.Add(btnDisconnect);
            Controls.Add(btnConnect);
            Controls.Add(txtUserName);
            Controls.Add(lblUserName);
            Controls.Add(numPort);
            Controls.Add(lblPort);
            Controls.Add(txtHost);
            Controls.Add(lblHost);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ClientForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chat İstemcisi";
            ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHost;
        private TextBox txtHost;
        private Label lblPort;
        private NumericUpDown numPort;
        private Label lblUserName;
        private TextBox txtUserName;
        private Button btnConnect;
        private Button btnDisconnect;
        private ListBox lstMessages;
        private TextBox txtMessage;
        private Button btnSend;
        private Label lblStatus;
        private Button btnSave;
    }
}
