namespace KASIRAPP
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Username dan Password sesuai instruksi (nama kamu sendiri)
            string username = "kkeiysea";
            string password = "270908";

            if (txtUser.Text == username && txtPass.Text == password)
            {
                KasirForm kasir = new KasirForm();
                kasir.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Username atau Password salah!", "Login Gagal",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
