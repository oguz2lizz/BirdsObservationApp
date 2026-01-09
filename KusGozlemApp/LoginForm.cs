using System;
using System.Windows.Forms;

namespace KusGozlemApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("E-posta ve şifre boş olamaz!");
                return;
            }

            string result = await FirebaseAuthHelper.LoginUserAsync(email, password);

            if (result.StartsWith("Giriş başarılı"))
            {
                MessageBox.Show(result);
                this.Hide();
                new Form1().Show(); 
            }
            else
            {
                MessageBox.Show(result, "Giriş Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.ShowDialog();
        }

        

        private void btnForgotPassword_Click(object sender, EventArgs e)
        {
            SifremiUnuttumForm forgotForm = new SifremiUnuttumForm(); 
            forgotForm.ShowDialog();
        }

       
    }
}
