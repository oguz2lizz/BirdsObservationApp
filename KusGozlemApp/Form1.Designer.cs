
namespace KusGozlemApp
{

    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnKusTurleri;
        private System.Windows.Forms.Button btnGozlemEkle;
        private System.Windows.Forms.Button btnGozlemListesi;
        private System.Windows.Forms.Button btnCikis;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnKusTurleri = new System.Windows.Forms.Button();
            this.btnGozlemEkle = new System.Windows.Forms.Button();
            this.btnGozlemListesi = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.Location = new System.Drawing.Point(51, 47);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(298, 30);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "KUŞ GÖZLEM UYGULAMASI";
            // 
            // btnKusTurleri
            // 
            this.btnKusTurleri.Location = new System.Drawing.Point(121, 107);
            this.btnKusTurleri.Name = "btnKusTurleri";
            this.btnKusTurleri.Size = new System.Drawing.Size(180, 40);
            this.btnKusTurleri.TabIndex = 1;
            this.btnKusTurleri.Text = "Kuş Türleri";
            this.btnKusTurleri.UseVisualStyleBackColor = true;
            this.btnKusTurleri.Click += new System.EventHandler(this.btnKusTurleri_Click);
            // 
            // btnGozlemEkle
            // 
            this.btnGozlemEkle.Location = new System.Drawing.Point(121, 157);
            this.btnGozlemEkle.Name = "btnGozlemEkle";
            this.btnGozlemEkle.Size = new System.Drawing.Size(180, 40);
            this.btnGozlemEkle.TabIndex = 2;
            this.btnGozlemEkle.Text = "Gözlem Ekle";
            this.btnGozlemEkle.UseVisualStyleBackColor = true;
            this.btnGozlemEkle.Click += new System.EventHandler(this.btnGozlemEkle_Click);
            // 
            // btnGozlemListesi
            // 
            this.btnGozlemListesi.Location = new System.Drawing.Point(121, 207);
            this.btnGozlemListesi.Name = "btnGozlemListesi";
            this.btnGozlemListesi.Size = new System.Drawing.Size(180, 40);
            this.btnGozlemListesi.TabIndex = 3;
            this.btnGozlemListesi.Text = "Gözlem Listesi";
            this.btnGozlemListesi.UseVisualStyleBackColor = true;
            this.btnGozlemListesi.Click += new System.EventHandler(this.btnGozlemListesi_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.Location = new System.Drawing.Point(121, 257);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(180, 40);
            this.btnCikis.TabIndex = 4;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.UseVisualStyleBackColor = true;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(420, 346);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnGozlemListesi);
            this.Controls.Add(this.btnGozlemEkle);
            this.Controls.Add(this.btnKusTurleri);
            this.Controls.Add(this.lblBaslik);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Kuş Gözlem Uygulaması";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
