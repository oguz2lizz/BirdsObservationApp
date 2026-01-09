using System;
using System.Windows.Forms;
using System.Data;
using LibVLCSharp.Shared;


namespace KusGozlemApp
{
    public partial class KusTurleriForm : BaseForm
    {
        private LibVLC _libVLC;
        private MediaPlayer _mediaPlayer;
        private BindingSource bindingSource = new BindingSource();
        private DataTable dtKuslar;
        private DataView viewKuslar;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem hesapMenuItem;
        private ToolStripMenuItem hesabimMenuItem;
        private ToolStripMenuItem cikisMenuItem;




        DatabaseHelper db = new DatabaseHelper();

        public KusTurleriForm()
        {
            InitializeComponent(); // Tasarımı yükler

            Core.Initialize();     // LibVLC başlatılır
            _libVLC = new LibVLC();
            _mediaPlayer = new MediaPlayer(_libVLC);
            dataGridView1.CellClick += dataGridView1_CellClick;
            // Menü Çubuğu Kurulumu
            menuStrip1 = new MenuStrip();
            hesapMenuItem = new ToolStripMenuItem("Hesap");
            hesabimMenuItem = new ToolStripMenuItem("Hesabım");
            cikisMenuItem = new ToolStripMenuItem("Çıkış Yap");

            hesapMenuItem.DropDownItems.AddRange(new ToolStripItem[] { hesabimMenuItem, cikisMenuItem });
            menuStrip1.Items.Add(hesapMenuItem);

            this.MainMenuStrip = menuStrip1;
            this.Controls.Add(menuStrip1);

            this.MainMenuStrip = menuStrip1;
            this.Controls.Add(menuStrip1);

            // Olaylar
            hesabimMenuItem.Click += (s, e) =>
            {
                HesabimForm hesabimForm = new HesabimForm(KullaniciEmail); // Kullanıcı emailini BaseForm'dan al
                hesabimForm.ShowDialog();
            };

            cikisMenuItem.Click += (s, e) => Application.Restart(); // Uygulama restart

        }

        private void KusTurleriForm_Load(object sender, EventArgs e)
        {
            Listele();

            txtAra.TextChanged += TxtAra_TextChanged;
            pictureBox1.Click += pictureBox1_Click;


        }

        private void Listele()
        {
            dtKuslar = db.GetAllKuslar();
            viewKuslar = new DataView(dtKuslar);
            dataGridView1.DataSource = viewKuslar;
        }



        private void btnEkle_Click(object sender, EventArgs e)
        {
            string sesDosyasi = txtSesYolu.Text;

            if (string.IsNullOrWhiteSpace(sesDosyasi))
            {
                MessageBox.Show("Ses dosyası eklenmedi. Kayıt yine de yapılacak.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                sesDosyasi = "";
            }

            db.AddKus(
                txtAd.Text,
                txtLatinceAd.Text,
                txtYasamAlani.Text,
                txtGocDurumu.Text,
                txtAciklama.Text,
                txtGorselYolu.Text,
                sesDosyasi
            );

            Listele();
            Temizle();
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            string sesYolu = txtSesYolu.Text;

            if (!string.IsNullOrWhiteSpace(sesYolu) && System.IO.File.Exists(sesYolu))
            {
                _mediaPlayer.Stop();
                _mediaPlayer.Media = new Media(_libVLC, sesYolu, FromType.FromPath);
                _mediaPlayer.Play();
            }
            else
            {
                MessageBox.Show("Ses dosyası bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void TxtAra_TextChanged(object sender, EventArgs e)
        {
            string filtre = txtAra.Text.Trim().Replace("'", "''").ToLower();
            viewKuslar.RowFilter = $"Ad LIKE '%{filtre}%'";

        }




        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);
                db.DeleteKus(id);
                Listele();
                Temizle();
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void Temizle()
        {
            txtAd.Clear();
            txtLatinceAd.Clear();
            txtYasamAlani.Clear();
            txtGocDurumu.Clear();
            txtAciklama.Clear();
            txtGorselYolu.Clear();
            txtSesYolu.Clear();
        }

        private void btnGorselSec_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Görseller|*.jpg;*.jpeg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtGorselYolu.Text = ofd.FileName;
                pictureBox1.ImageLocation = ofd.FileName;
            }
        }

        private void btnSesSec_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Ses Dosyaları|*.mp3;*.wav";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtSesYolu.Text = ofd.FileName;
            }
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtAd.Text = row.Cells["Ad"].Value?.ToString();
                txtLatinceAd.Text = row.Cells["LatinceAd"].Value?.ToString();
                txtYasamAlani.Text = row.Cells["YasamAlani"].Value?.ToString();
                txtGocDurumu.Text = row.Cells["GocDurumu"].Value?.ToString();
                txtAciklama.Text = row.Cells["Aciklama"].Value?.ToString();
                txtGorselYolu.Text = row.Cells["FotografYolu"].Value?.ToString();
                txtSesYolu.Text = row.Cells["SesYolu"].Value?.ToString();

                // Görseli de göster
                string gorsel = txtGorselYolu.Text;
                if (System.IO.File.Exists(gorsel))
                    pictureBox1.ImageLocation = gorsel;

                // Sesi çal
              
            }
           
        }

        private void txtAra_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
}