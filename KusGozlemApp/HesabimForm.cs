using System;
using System.Windows.Forms;

namespace KusGozlemApp
{
    public partial class HesabimForm : Form
    {
        private string _email;

        public HesabimForm(string email)
        {
            InitializeComponent();
            _email = email;
            lblEmail.Text = $"E-posta: {_email}";
        }

        private void btnDegistir_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Şifre değiştirme özelliği yapılacak.");
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.ImageLocation = ofd.FileName;
                
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Hesabınızı silmek istediğinize emin misiniz?", "Hesap Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.Yes)
            {
                MessageBox.Show("Hesap silme özelliği yapılacak.");
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bilgiler güncellendi (simülasyon).");
        }
    }
}
