using System;
using System.Windows.Forms;
using LibVLCSharp.Shared;

namespace KusGozlemApp
{
    public partial class Form1 : BaseForm
    {
        public Form1()
        {
            InitializeComponent();
            this.KullaniciEmail = ""; 
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void btnKusTurleri_Click(object sender, EventArgs e)
        {
            KusTurleriForm form = new KusTurleriForm();
            form.KullaniciEmail = this.KullaniciEmail;
            form.Show();
        }

        private void btnGozlemEkle_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Gözlem Ekle sayfası daha hazırlanmadı.");
        }

        private void btnGozlemListesi_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Gözlem Listesi sayfası daha hazırlanmadı.");
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
