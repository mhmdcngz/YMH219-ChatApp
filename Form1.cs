namespace YMH219_ChatApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            btnServer.Click += BtnServer_Click;
            btnClient.Click += BtnClient_Click;
        }

        private void BtnServer_Click(object? sender, EventArgs e)
        {
            OpenForm(new ServerForm());
        }

        private void BtnClient_Click(object? sender, EventArgs e)
        {
            OpenForm(new ClientForm());
        }

        private void OpenForm(Form form)
        {
            form.FormClosed += (s, args) => Close();
            Hide();
            form.Show();
        }
    }
}
