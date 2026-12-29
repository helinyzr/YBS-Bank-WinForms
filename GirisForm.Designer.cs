namespace MevduatProje
{
    partial class GirisForm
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
            this.lblBankaAdi = new Label();
            this.lblAltBaslik = new Label();
            this.lblTcNo = new Label();
            this.txtTcNo = new TextBox();
            this.lblSifre = new Label();
            this.txtSifre = new TextBox();
            this.btnGirisYap = new Button();
            this.lblAyirici = new Label();
            this.btnMusteriOl = new Button();
            this.pnlUst.SuspendLayout();
            this.SuspendLayout();

            this.pnlUst.BackColor = Color.FromArgb(16, 42, 67);
            this.pnlUst.Controls.Add(this.lblAltBaslik);
            this.pnlUst.Controls.Add(this.lblBankaAdi);
            this.pnlUst.Dock = DockStyle.Top;
            this.pnlUst.Location = new Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new Size(420, 95);
            this.pnlUst.TabIndex = 0;

            this.lblBankaAdi.AutoSize = true;
            this.lblBankaAdi.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblBankaAdi.ForeColor = Color.White;
            this.lblBankaAdi.Location = new Point(142, 16);
            this.lblBankaAdi.Name = "lblBankaAdi";
            this.lblBankaAdi.Text = "YBS Bank";

            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new Font("Segoe UI", 10F);
            this.lblAltBaslik.ForeColor = Color.FromArgb(188, 204, 220);
            this.lblAltBaslik.Location = new Point(116, 56);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Text = "Mevduat Yönetim Sistemi";

            this.lblTcNo.AutoSize = true;
            this.lblTcNo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblTcNo.ForeColor = Color.FromArgb(36, 59, 83);
            this.lblTcNo.Location = new Point(45, 122);
            this.lblTcNo.Name = "lblTcNo";
            this.lblTcNo.Text = "TC Kimlik No:";

            this.txtTcNo.Font = new Font("Segoe UI", 11F);
            this.txtTcNo.Location = new Point(45, 145);
            this.txtTcNo.MaxLength = 11;
            this.txtTcNo.Name = "txtTcNo";
            this.txtTcNo.PlaceholderText = "11 haneli TC Kimlik No";
            this.txtTcNo.Size = new Size(330, 27);
            this.txtTcNo.TabIndex = 1;

            this.lblSifre.AutoSize = true;
            this.lblSifre.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblSifre.ForeColor = Color.FromArgb(36, 59, 83);
            this.lblSifre.Location = new Point(45, 186);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Text = "Şifre:";

            this.txtSifre.Font = new Font("Segoe UI", 11F);
            this.txtSifre.Location = new Point(45, 209);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new Size(330, 27);
            this.txtSifre.TabIndex = 2;
            this.txtSifre.UseSystemPasswordChar = true;

            this.btnGirisYap.BackColor = Color.FromArgb(16, 42, 67);
            this.btnGirisYap.Cursor = Cursors.Hand;
            this.btnGirisYap.FlatAppearance.BorderSize = 0;
            this.btnGirisYap.FlatStyle = FlatStyle.Flat;
            this.btnGirisYap.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnGirisYap.ForeColor = Color.White;
            this.btnGirisYap.Location = new Point(45, 256);
            this.btnGirisYap.Name = "btnGirisYap";
            this.btnGirisYap.Size = new Size(330, 42);
            this.btnGirisYap.TabIndex = 3;
            this.btnGirisYap.Text = "Giriş Yap";
            this.btnGirisYap.UseVisualStyleBackColor = false;
            this.btnGirisYap.Click += new EventHandler(this.btnGirisYap_Click);

            this.lblAyirici.AutoSize = true;
            this.lblAyirici.Font = new Font("Segoe UI", 9.5F);
            this.lblAyirici.ForeColor = Color.FromArgb(98, 125, 152);
            this.lblAyirici.Location = new Point(120, 314);
            this.lblAyirici.Name = "lblAyirici";
            this.lblAyirici.Text = "YBS Bank müşterisi değil misiniz?";

            this.btnMusteriOl.BackColor = Color.FromArgb(15, 118, 110);
            this.btnMusteriOl.Cursor = Cursors.Hand;
            this.btnMusteriOl.FlatAppearance.BorderSize = 0;
            this.btnMusteriOl.FlatStyle = FlatStyle.Flat;
            this.btnMusteriOl.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnMusteriOl.ForeColor = Color.White;
            this.btnMusteriOl.Location = new Point(45, 340);
            this.btnMusteriOl.Name = "btnMusteriOl";
            this.btnMusteriOl.Size = new Size(330, 40);
            this.btnMusteriOl.TabIndex = 4;
            this.btnMusteriOl.Text = "Müşteri Ol";
            this.btnMusteriOl.UseVisualStyleBackColor = false;
            this.btnMusteriOl.Click += new EventHandler(this.btnMusteriOl_Click);

            this.AcceptButton = this.btnGirisYap;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.ClientSize = new Size(420, 410);
            this.Controls.Add(this.btnMusteriOl);
            this.Controls.Add(this.lblAyirici);
            this.Controls.Add(this.btnGirisYap);
            this.Controls.Add(this.txtSifre);
            this.Controls.Add(this.lblSifre);
            this.Controls.Add(this.txtTcNo);
            this.Controls.Add(this.lblTcNo);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "GirisForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "YBS Bank";
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Panel pnlUst;
        private Label lblBankaAdi;
        private Label lblAltBaslik;
        private Label lblTcNo;
        private TextBox txtTcNo;
        private Label lblSifre;
        private TextBox txtSifre;
        private Button btnGirisYap;
        private Label lblAyirici;
        private Button btnMusteriOl;
    }
}
