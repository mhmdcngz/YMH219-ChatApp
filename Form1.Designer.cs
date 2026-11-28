namespace YMH219_ChatApp
{
    partial class Form1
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
            lblTitle = new Label();
            btnServer = new Button();
            btnClient = new Button();
            lblInfo = new Label();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(320, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Uygulamayı hangi modda başlatmak istiyorsunuz?";
            //
            // btnServer
            //
            btnServer.Location = new Point(40, 80);
            btnServer.Name = "btnServer";
            btnServer.Size = new Size(130, 50);
            btnServer.TabIndex = 1;
            btnServer.Text = "Sunucu";
            btnServer.UseVisualStyleBackColor = true;
            //
            // btnClient
            //
            btnClient.Location = new Point(190, 80);
            btnClient.Name = "btnClient";
            btnClient.Size = new Size(130, 50);
            btnClient.TabIndex = 2;
            btnClient.Text = "İstemci";
            btnClient.UseVisualStyleBackColor = true;
            //
            // lblInfo
            //
            lblInfo.AutoSize = true;
            lblInfo.Location = new Point(20, 155);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(310, 20);
            lblInfo.TabIndex = 3;
            lblInfo.Text = "Denemek için programı birden fazla kez açın.";
            //
            // Form1
            //
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(360, 200);
            Controls.Add(lblInfo);
            Controls.Add(btnClient);
            Controls.Add(btnServer);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 Chat";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnServer;
        private Button btnClient;
        private Label lblInfo;
    }
}
