namespace YMH219_ChatApp
{
    partial class ServerForm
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
            lblPort = new Label();
            numPort = new NumericUpDown();
            btnStart = new Button();
            btnStop = new Button();
            lblStatus = new Label();
            lblClients = new Label();
            lvClients = new ListView();
            colUserName = new ColumnHeader();
            colIpAddress = new ColumnHeader();
            colConnectedAt = new ColumnHeader();
            lblLog = new Label();
            lstLog = new ListBox();
            ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
            SuspendLayout();
            //
            // lblPort
            //
            lblPort.AutoSize = true;
            lblPort.Location = new Point(12, 15);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(38, 20);
            lblPort.TabIndex = 0;
            lblPort.Text = "Port:";
            //
            // numPort
            //
            numPort.Location = new Point(55, 12);
            numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            numPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPort.Name = "numPort";
            numPort.Size = new Size(80, 27);
            numPort.TabIndex = 1;
            numPort.Value = new decimal(new int[] { 5000, 0, 0, 0 });
            //
            // btnStart
            //
            btnStart.Location = new Point(150, 10);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(90, 27);
            btnStart.TabIndex = 2;
            btnStart.Text = "Başlat";
            btnStart.UseVisualStyleBackColor = true;
            //
            // btnStop
            //
            btnStop.Location = new Point(250, 10);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(90, 27);
            btnStop.TabIndex = 3;
            btnStop.Text = "Durdur";
            btnStop.UseVisualStyleBackColor = true;
            //
            // lblStatus
            //
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(360, 15);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(104, 20);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Durum: Kapalı";
            //
            // lblClients
            //
            lblClients.AutoSize = true;
            lblClients.Location = new Point(12, 50);
            lblClients.Name = "lblClients";
            lblClients.Size = new Size(116, 20);
            lblClients.TabIndex = 5;
            lblClients.Text = "Bağlı istemciler";
            //
            // lvClients
            //
            lvClients.Columns.AddRange(new ColumnHeader[] { colUserName, colIpAddress, colConnectedAt });
            lvClients.FullRowSelect = true;
            lvClients.GridLines = true;
            lvClients.Location = new Point(12, 70);
            lvClients.Name = "lvClients";
            lvClients.Size = new Size(596, 130);
            lvClients.TabIndex = 6;
            lvClients.UseCompatibleStateImageBehavior = false;
            lvClients.View = View.Details;
            //
            // colUserName
            //
            colUserName.Text = "Kullanıcı Adı";
            colUserName.Width = 200;
            //
            // colIpAddress
            //
            colIpAddress.Text = "IP Adresi";
            colIpAddress.Width = 200;
            //
            // colConnectedAt
            //
            colConnectedAt.Text = "Bağlanma Saati";
            colConnectedAt.Width = 170;
            //
            // lblLog
            //
            lblLog.AutoSize = true;
            lblLog.Location = new Point(12, 212);
            lblLog.Name = "lblLog";
            lblLog.Size = new Size(90, 20);
            lblLog.TabIndex = 7;
            lblLog.Text = "Mesaj kaydı";
            //
            // lstLog
            //
            lstLog.FormattingEnabled = true;
            lstLog.Location = new Point(12, 232);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(596, 196);
            lstLog.TabIndex = 8;
            //
            // ServerForm
            //
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(620, 440);
            Controls.Add(lstLog);
            Controls.Add(lblLog);
            Controls.Add(lvClients);
            Controls.Add(lblClients);
            Controls.Add(lblStatus);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(numPort);
            Controls.Add(lblPort);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ServerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chat Sunucusu";
            ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPort;
        private NumericUpDown numPort;
        private Button btnStart;
        private Button btnStop;
        private Label lblStatus;
        private Label lblClients;
        private ListView lvClients;
        private ColumnHeader colUserName;
        private ColumnHeader colIpAddress;
        private ColumnHeader colConnectedAt;
        private Label lblLog;
        private ListBox lstLog;
    }
}
