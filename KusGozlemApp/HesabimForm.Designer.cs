using System.Windows.Forms;

namespace KusGozlemApp
{
    partial class HesabimForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblEmail;
        private TextBox txtAd;
        private Button btnDegistir;
        private PictureBox pictureBox1;
        private Button btnResimSec;
        private Button btnSil;
        private Button btnKaydet;

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HesabimForm));
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.btnDegistir = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnResimSec = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblEmail
            // 
            this.lblEmail.Location = new System.Drawing.Point(20, 20);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(248, 20);
            this.lblEmail.TabIndex = 0;
            this.lblEmail.Text = "E-posta:";
            // 
            // txtAd
            // 
            this.txtAd.Location = new System.Drawing.Point(20, 50);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(200, 20);
            this.txtAd.TabIndex = 1;
            this.txtAd.Text = "Adınızı güncelleyin";
            // 
            // btnDegistir
            // 
            this.btnDegistir.Location = new System.Drawing.Point(20, 97);
            this.btnDegistir.Name = "btnDegistir";
            this.btnDegistir.Size = new System.Drawing.Size(75, 23);
            this.btnDegistir.TabIndex = 2;
            this.btnDegistir.Text = "Şifre Değiştir";
            this.btnDegistir.Click += new System.EventHandler(this.btnDegistir_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(274, 20);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 100);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // btnResimSec
            // 
            this.btnResimSec.Location = new System.Drawing.Point(263, 126);
            this.btnResimSec.Name = "btnResimSec";
            this.btnResimSec.Size = new System.Drawing.Size(125, 23);
            this.btnResimSec.TabIndex = 4;
            this.btnResimSec.Text = "Profil Fotoğrafı Yükle";
            this.btnResimSec.Click += new System.EventHandler(this.btnResimSec_Click);
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(313, 193);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(75, 23);
            this.btnSil.TabIndex = 5;
            this.btnSil.Text = "Hesabı Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(115, 97);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(105, 23);
            this.btnKaydet.TabIndex = 6;
            this.btnKaydet.Text = "Bilgileri Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // HesabimForm
            // 
            this.ClientSize = new System.Drawing.Size(400, 228);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.btnDegistir);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnResimSec);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnKaydet);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "HesabimForm";
            this.Text = "Hesabım";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
