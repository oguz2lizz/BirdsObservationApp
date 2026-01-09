using System;
using System.Windows.Forms;

namespace KusGozlemApp
{
    public partial class SifremiUnuttumForm : Form
    {
        public SifremiUnuttumForm()
        {
            InitializeComponent();
        }

        private async void btnGonder_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show(
                    "Lütfen e-posta adresinizi girin.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                string sonuc = await FirebaseAuthHelper.SendPasswordResetAsync(email);
                MessageBox.Show(
                    sonuc,
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // başarılıysa formu kapat
                if (sonuc.Contains("gönderildi"))
                    this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Bir hata oluştu:\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
