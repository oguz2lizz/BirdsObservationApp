using System;
using System.Windows.Forms;

namespace KusGozlemApp
{
    public class BaseForm : Form
    {
        public string KullaniciEmail { get; set; }

        private MenuStrip menuStrip;
        private ToolStripMenuItem hesapMenuItem;
        private ToolStripMenuItem hesabimMenuItem;
        private ToolStripMenuItem cikisMenuItem;

        public BaseForm()
        {
            InitializeBaseMenu();
        }

        private void InitializeBaseMenu()
        {
            menuStrip = new MenuStrip();
            hesapMenuItem = new ToolStripMenuItem("Hesap");
            hesabimMenuItem = new ToolStripMenuItem("Hesabım");
            cikisMenuItem = new ToolStripMenuItem("Çıkış Yap");

            hesapMenuItem.DropDownItems.Add(hesabimMenuItem);
            hesapMenuItem.DropDownItems.Add(cikisMenuItem);
            menuStrip.Items.Add(hesapMenuItem);

            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);

            hesabimMenuItem.Click += (s, e) =>
            {
                var form = new HesabimForm(KullaniciEmail);
                form.ShowDialog();
            };

           
            cikisMenuItem.Click += (s, e) => Application.Exit();
        }
    }
}
