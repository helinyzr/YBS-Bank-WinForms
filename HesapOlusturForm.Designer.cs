namespace MevduatProje
{
    partial class HesapOlusturForm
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
            this.lblHesapTuru = new Label();
            this.cmbHesapTuru = new ComboBox();
            this.lblFaizBilgi = new Label();
            this.lblAcilisBakiyesi = new Label();
            this.txtAcilisBakiyesi = new TextBox();
            this.lblVadeGun = new Label();
            this.cmbVadeGun = new ComboBox();
            this.pnlKazanc = new Panel();
            this.lblKazancOzeti = new Label();
            this.btnOlustur = new Button();
            this.btnIptal = new Button();
            this.pnlUst.SuspendLayout();
            this.pnlKazanc.SuspendLayout();
            this.SuspendLayout();

            this.pnlUst.BackColor = Color.FromArgb(16, 42, 67);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = DockStyle.Top;
            this.pnlUst.Location = new Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new Size(440, 62);
            this.pnlUst.TabIndex = 0;

            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblBaslik.ForeColor = Color.White;
            this.lblBaslik.Location = new Point(28, 18);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Text = "YBS Bank - Yeni Hesap Oluştur";

            this.lblHesapTuru.AutoSize = true;
            this.lblHesapTuru.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblHesapTuru.ForeColor = Color.FromArgb(36, 59, 83);
            this.lblHesapTuru.Location = new Point(32, 80);
            this.lblHesapTuru.Name = "lblHesapTuru";
            this.lblHesapTuru.Text = "Hesap Türü:";

            this.cmbHesapTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbHesapTuru.Font = new Font("Segoe UI", 10.5F);
            this.cmbHesapTuru.Items.AddRange(new object[] { "Vadesiz", "Vadeli", "Dolar", "Euro", "Altin" });
            this.cmbHesapTuru.Location = new Point(32, 103);
            this.cmbHesapTuru.Name = "cmbHesapTuru";
            this.cmbHesapTuru.Size = new Size(375, 27);
            this.cmbHesapTuru.TabIndex = 1;
            this.cmbHesapTuru.SelectedIndexChanged += new EventHandler(this.cmbHesapTuru_SelectedIndexChanged);

            this.lblFaizBilgi.AutoSize = true;
            this.lblFaizBilgi.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            this.lblFaizBilgi.ForeColor = Color.FromArgb(15, 118, 110);
            this.lblFaizBilgi.Location = new Point(32, 136);
            this.lblFaizBilgi.Name = "lblFaizBilgi";
            this.lblFaizBilgi.Text = "Faiz Oranı: %0 (Sabit Vadesiz Faizi)";

            this.lblAcilisBakiyesi.AutoSize = true;
            this.lblAcilisBakiyesi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblAcilisBakiyesi.ForeColor = Color.FromArgb(36, 59, 83);
            this.lblAcilisBakiyesi.Location = new Point(32, 166);
            this.lblAcilisBakiyesi.Name = "lblAcilisBakiyesi";
            this.lblAcilisBakiyesi.Text = "Açılış Bakiyesi - TL (En az 5.000 TL):";

            this.txtAcilisBakiyesi.Font = new Font("Segoe UI", 10.5F);
            this.txtAcilisBakiyesi.Location = new Point(32, 189);
            this.txtAcilisBakiyesi.Name = "txtAcilisBakiyesi";
            this.txtAcilisBakiyesi.PlaceholderText = "Örn: 5000";
            this.txtAcilisBakiyesi.Size = new Size(375, 26);
            this.txtAcilisBakiyesi.TabIndex = 2;
            this.txtAcilisBakiyesi.TextChanged += new EventHandler(this.txtAcilisBakiyesi_TextChanged);

            this.lblVadeGun.AutoSize = true;
            this.lblVadeGun.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblVadeGun.ForeColor = Color.FromArgb(36, 59, 83);
            this.lblVadeGun.Location = new Point(32, 226);
            this.lblVadeGun.Name = "lblVadeGun";
            this.lblVadeGun.Text = "Vade Süresi (Gün):";

            this.cmbVadeGun.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbVadeGun.Font = new Font("Segoe UI", 10.5F);
            this.cmbVadeGun.Items.AddRange(new object[] { "30", "60", "90", "120", "360" });
            this.cmbVadeGun.Location = new Point(32, 249);
            this.cmbVadeGun.Name = "cmbVadeGun";
            this.cmbVadeGun.Size = new Size(375, 27);
            this.cmbVadeGun.TabIndex = 3;
            this.cmbVadeGun.SelectedIndexChanged += new EventHandler(this.cmbVadeGun_SelectedIndexChanged);

            this.pnlKazanc.BackColor = Color.White;
            this.pnlKazanc.BorderStyle = BorderStyle.FixedSingle;
            this.pnlKazanc.Controls.Add(this.lblKazancOzeti);
            this.pnlKazanc.Location = new Point(32, 290);
            this.pnlKazanc.Name = "pnlKazanc";
            this.pnlKazanc.Size = new Size(375, 84);
            this.pnlKazanc.TabIndex = 4;

            this.lblKazancOzeti.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblKazancOzeti.ForeColor = Color.FromArgb(16, 42, 67);
            this.lblKazancOzeti.Location = new Point(12, 10);
            this.lblKazancOzeti.Name = "lblKazancOzeti";
            this.lblKazancOzeti.Size = new Size(350, 64);
            this.lblKazancOzeti.Text = "Vadesiz hesapta sabit %0 faiz uygulanır.\nFaiz Kazancı: 0,00 TL";

            this.btnOlustur.BackColor = Color.FromArgb(15, 118, 110);
            this.btnOlustur.Cursor = Cursors.Hand;
            this.btnOlustur.FlatAppearance.BorderSize = 0;
            this.btnOlustur.FlatStyle = FlatStyle.Flat;
            this.btnOlustur.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.btnOlustur.ForeColor = Color.White;
            this.btnOlustur.Location = new Point(32, 390);
            this.btnOlustur.Name = "btnOlustur";
            this.btnOlustur.Size = new Size(255, 42);
            this.btnOlustur.TabIndex = 5;
            this.btnOlustur.Text = "Hesap Oluştur";
            this.btnOlustur.UseVisualStyleBackColor = false;
            this.btnOlustur.Click += new EventHandler(this.btnOlustur_Click);

            this.btnIptal.BackColor = Color.FromArgb(130, 154, 177);
            this.btnIptal.Cursor = Cursors.Hand;
            this.btnIptal.FlatAppearance.BorderSize = 0;
            this.btnIptal.FlatStyle = FlatStyle.Flat;
            this.btnIptal.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.btnIptal.ForeColor = Color.White;
            this.btnIptal.Location = new Point(297, 390);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new Size(110, 42);
            this.btnIptal.TabIndex = 6;
            this.btnIptal.Text = "İptal";
            this.btnIptal.UseVisualStyleBackColor = false;
            this.btnIptal.Click += new EventHandler(this.btnIptal_Click);

            this.AcceptButton = this.btnOlustur;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.ClientSize = new Size(440, 456);
            this.Controls.Add(this.btnIptal);
            this.Controls.Add(this.btnOlustur);
            this.Controls.Add(this.pnlKazanc);
            this.Controls.Add(this.cmbVadeGun);
            this.Controls.Add(this.lblVadeGun);
            this.Controls.Add(this.txtAcilisBakiyesi);
            this.Controls.Add(this.lblAcilisBakiyesi);
            this.Controls.Add(this.lblFaizBilgi);
            this.Controls.Add(this.cmbHesapTuru);
            this.Controls.Add(this.lblHesapTuru);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "HesapOlusturForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "YBS Bank - Yeni Hesap Oluştur";
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlKazanc.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Panel pnlUst;
        private Label lblBaslik;
        private Label lblHesapTuru;
        private ComboBox cmbHesapTuru;
        private Label lblFaizBilgi;
        private Label lblAcilisBakiyesi;
        private TextBox txtAcilisBakiyesi;
        private Label lblVadeGun;
        private ComboBox cmbVadeGun;
        private Panel pnlKazanc;
        private Label lblKazancOzeti;
        private Button btnOlustur;
        private Button btnIptal;
    }
}
