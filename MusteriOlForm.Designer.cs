namespace MevduatProje
{
    partial class MusteriOlForm
    {
        private System.ComponentModel.IContainer components = null;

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
            this.pnlUst = new Panel();
            this.lblBaslik = new Label();
            this.lblTcNo = new Label();
            this.txtTcNo = new TextBox();
            this.lblAdSoyad = new Label();
            this.txtAdSoyad = new TextBox();
            this.lblSifre = new Label();
            this.txtSifre = new TextBox();
            this.lblAcilisBakiyesi = new Label();
            this.txtAcilisBakiyesi = new TextBox();
            this.lblHesapBilgi = new Label();
            this.btnKayitOl = new Button();
            this.btnVazgec = new Button();
            this.pnlUst.SuspendLayout();
            this.SuspendLayout();

            this.pnlUst.BackColor = Color.FromArgb(15, 118, 110);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = DockStyle.Top;
            this.pnlUst.Location = new Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new Size(450, 64);
            this.pnlUst.TabIndex = 0;

            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.lblBaslik.ForeColor = Color.White;
            this.lblBaslik.Location = new Point(30, 18);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Text = "YBS Bank - Müşteri Ol";

            this.lblTcNo.AutoSize = true;
            this.lblTcNo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblTcNo.ForeColor = Color.FromArgb(36, 59, 83);
            this.lblTcNo.Location = new Point(35, 84);
            this.lblTcNo.Name = "lblTcNo";
            this.lblTcNo.Text = "TC Kimlik No (11 Hane):";

            this.txtTcNo.Font = new Font("Segoe UI", 10.5F);
            this.txtTcNo.Location = new Point(35, 107);
            this.txtTcNo.MaxLength = 11;
            this.txtTcNo.Name = "txtTcNo";
            this.txtTcNo.PlaceholderText = "11 haneli TC Kimlik No";
            this.txtTcNo.Size = new Size(380, 26);
            this.txtTcNo.TabIndex = 1;

            this.lblAdSoyad.AutoSize = true;
            this.lblAdSoyad.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblAdSoyad.ForeColor = Color.FromArgb(36, 59, 83);
            this.lblAdSoyad.Location = new Point(35, 146);
            this.lblAdSoyad.Name = "lblAdSoyad";
            this.lblAdSoyad.Text = "Ad Soyad:";

            this.txtAdSoyad.Font = new Font("Segoe UI", 10.5F);
            this.txtAdSoyad.Location = new Point(35, 169);
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.PlaceholderText = "Örn: Ahmet Yılmaz";
            this.txtAdSoyad.Size = new Size(380, 26);
            this.txtAdSoyad.TabIndex = 2;

            this.lblSifre.AutoSize = true;
            this.lblSifre.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblSifre.ForeColor = Color.FromArgb(36, 59, 83);
            this.lblSifre.Location = new Point(35, 208);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Text = "Şifre (En az 4 karakter):";

            this.txtSifre.Font = new Font("Segoe UI", 10.5F);
            this.txtSifre.Location = new Point(35, 231);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new Size(380, 26);
            this.txtSifre.TabIndex = 3;
            this.txtSifre.UseSystemPasswordChar = true;

            this.lblAcilisBakiyesi.AutoSize = true;
            this.lblAcilisBakiyesi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblAcilisBakiyesi.ForeColor = Color.FromArgb(36, 59, 83);
            this.lblAcilisBakiyesi.Location = new Point(35, 270);
            this.lblAcilisBakiyesi.Name = "lblAcilisBakiyesi";
            this.lblAcilisBakiyesi.Text = "Açılış Bakiyesi - TL (En az 5.000 TL):";

            this.txtAcilisBakiyesi.Font = new Font("Segoe UI", 10.5F);
            this.txtAcilisBakiyesi.Location = new Point(35, 293);
            this.txtAcilisBakiyesi.Name = "txtAcilisBakiyesi";
            this.txtAcilisBakiyesi.PlaceholderText = "Örn: 5000";
            this.txtAcilisBakiyesi.Size = new Size(380, 26);
            this.txtAcilisBakiyesi.TabIndex = 4;

            this.lblHesapBilgi.AutoSize = true;
            this.lblHesapBilgi.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            this.lblHesapBilgi.ForeColor = Color.FromArgb(15, 118, 110);
            this.lblHesapBilgi.Location = new Point(35, 330);
            this.lblHesapBilgi.Name = "lblHesapBilgi";
            this.lblHesapBilgi.Text = "İlk hesap her zaman Vadesiz olarak açılır (Sabit %0 Faiz).";

            this.btnKayitOl.BackColor = Color.FromArgb(15, 118, 110);
            this.btnKayitOl.Cursor = Cursors.Hand;
            this.btnKayitOl.FlatAppearance.BorderSize = 0;
            this.btnKayitOl.FlatStyle = FlatStyle.Flat;
            this.btnKayitOl.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.btnKayitOl.ForeColor = Color.White;
            this.btnKayitOl.Location = new Point(35, 368);
            this.btnKayitOl.Name = "btnKayitOl";
            this.btnKayitOl.Size = new Size(255, 42);
            this.btnKayitOl.TabIndex = 5;
            this.btnKayitOl.Text = "Müşteri Ol ve Hesap Aç";
            this.btnKayitOl.UseVisualStyleBackColor = false;
            this.btnKayitOl.Click += new EventHandler(this.btnKayitOl_Click);

            this.btnVazgec.BackColor = Color.FromArgb(130, 154, 177);
            this.btnVazgec.Cursor = Cursors.Hand;
            this.btnVazgec.FlatAppearance.BorderSize = 0;
            this.btnVazgec.FlatStyle = FlatStyle.Flat;
            this.btnVazgec.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.btnVazgec.ForeColor = Color.White;
            this.btnVazgec.Location = new Point(300, 368);
            this.btnVazgec.Name = "btnVazgec";
            this.btnVazgec.Size = new Size(115, 42);
            this.btnVazgec.TabIndex = 6;
            this.btnVazgec.Text = "Vazgeç";
            this.btnVazgec.UseVisualStyleBackColor = false;
            this.btnVazgec.Click += new EventHandler(this.btnVazgec_Click);

            this.AcceptButton = this.btnKayitOl;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.ClientSize = new Size(450, 434);
            this.Controls.Add(this.btnVazgec);
            this.Controls.Add(this.btnKayitOl);
            this.Controls.Add(this.lblHesapBilgi);
            this.Controls.Add(this.txtAcilisBakiyesi);
            this.Controls.Add(this.lblAcilisBakiyesi);
            this.Controls.Add(this.txtSifre);
            this.Controls.Add(this.lblSifre);
            this.Controls.Add(this.txtAdSoyad);
            this.Controls.Add(this.lblAdSoyad);
            this.Controls.Add(this.txtTcNo);
            this.Controls.Add(this.lblTcNo);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MusteriOlForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "YBS Bank - Müşteri Ol";
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Panel pnlUst;
        private Label lblBaslik;
        private Label lblTcNo;
        private TextBox txtTcNo;
        private Label lblAdSoyad;
        private TextBox txtAdSoyad;
        private Label lblSifre;
        private TextBox txtSifre;
        private Label lblAcilisBakiyesi;
        private TextBox txtAcilisBakiyesi;
        private Label lblHesapBilgi;
        private Button btnKayitOl;
        private Button btnVazgec;
    }
}
