using System;
using System.Linq;
using System.Windows.Forms;

namespace KusGozlemApp
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            string ad = txtAd.Text.Trim();
            string email = txtEmail.Text.Trim();
            string sifre = txtSifre.Text;
            string sifreTekrar = txtSifreTekrar.Text;

            if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(sifre) || string.IsNullOrWhiteSpace(sifreTekrar))
            {
                MessageBox.Show("Tüm alanları doldurmanız gerekmektedir.");
                return;
            }

            if (sifre != sifreTekrar)
            {
                MessageBox.Show("Şifreler uyuşmuyor!");
                return;
            }

            // Şifre kuralları kontrolü
            if (sifre.Length < 6 || sifre.Length > 11 || !sifre.Any(char.IsUpper))
            {
                MessageBox.Show("Şifre 6-11 karakter uzunluğunda olmalı ve en az bir büyük harf içermelidir.", "Şifre Kuralları", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sonuc = await FirebaseAuthHelper.RegisterUserAsync(email, sifre);
            MessageBox.Show(sonuc);
        }

        
    }
}
