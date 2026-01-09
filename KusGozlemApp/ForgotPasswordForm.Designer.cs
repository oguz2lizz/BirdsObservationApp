namespace KusGozlemApp
{
    partial class SifremiUnuttumForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnGonder;
        private System.Windows.Forms.Label lblBilgi;

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SifremiUnuttumForm));
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.btnGonder = new System.Windows.Forms.Button();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(20, 50);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(240, 20);
            this.txtEmail.TabIndex = 1;
            // 
            // btnGonder
            // 
            this.btnGonder.Location = new System.Drawing.Point(20, 90);
            this.btnGonder.Name = "btnGonder";
            this.btnGonder.Size = new System.Drawing.Size(75, 23);
            this.btnGonder.TabIndex = 2;
            this.btnGonder.Text = "Gönder";
            this.btnGonder.Click += new System.EventHandler(this.btnGonder_Click);
            // 
            // lblBilgi
            // 
            this.lblBilgi.Location = new System.Drawing.Point(20, 20);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(280, 20);
            this.lblBilgi.TabIndex = 0;
            this.lblBilgi.Text = "Şifre sıfırlama için e-posta adresinizi giriniz:";
            // 
            // SifremiUnuttumForm
            // 
            this.ClientSize = new System.Drawing.Size(300, 140);
            this.Controls.Add(this.lblBilgi);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.btnGonder);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "SifremiUnuttumForm";
            this.Text = "Şifremi Unuttum";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
