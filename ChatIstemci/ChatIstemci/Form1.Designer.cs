
namespace ChatIstemci
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblIp;
        private System.Windows.Forms.Label lblKullanici;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Label lblOda;
        private System.Windows.Forms.Label lblKullanicilar;
        private System.Windows.Forms.Label lblOzelBaslik;

        private System.Windows.Forms.TextBox txtIpAdresi;
        private System.Windows.Forms.TextBox txtKullaniciAdi;
        private System.Windows.Forms.TextBox txtMesaj;
        private System.Windows.Forms.TextBox txtOzelAlici;
        private System.Windows.Forms.TextBox txtOzelMesaj;

        private System.Windows.Forms.ComboBox cmbOda;

        private System.Windows.Forms.RichTextBox rtbSohbet;
        private System.Windows.Forms.ListBox lstKullanicilar;

        private System.Windows.Forms.Button btnBaglan;
        private System.Windows.Forms.Button btnBaglantiyiKes;
        private System.Windows.Forms.Button btnMesajGonder;
        private System.Windows.Forms.Button btnOzelGonder;
        private System.Windows.Forms.Button btnOdayaKatil;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblBaslik = new Label();
            lblIp = new Label();
            lblKullanici = new Label();
            lblDurum = new Label();
            lblOda = new Label();
            lblKullanicilar = new Label();
            lblOzelBaslik = new Label();
            txtIpAdresi = new TextBox();
            txtKullaniciAdi = new TextBox();
            txtMesaj = new TextBox();
            txtOzelAlici = new TextBox();
            txtOzelMesaj = new TextBox();
            cmbOda = new ComboBox();
            rtbSohbet = new RichTextBox();
            lstKullanicilar = new ListBox();
            btnBaglan = new Button();
            btnBaglantiyiKes = new Button();
            btnMesajGonder = new Button();
            btnOzelGonder = new Button();
            btnOdayaKatil = new Button();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(30, 45, 75);
            lblBaslik.Location = new Point(25, 15);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(450, 35);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Chat Uygulaması";
            // 
            // lblIp
            // 
            lblIp.ForeColor = Color.FromArgb(55, 65, 81);
            lblIp.Location = new Point(25, 75);
            lblIp.Name = "lblIp";
            lblIp.Size = new Size(100, 25);
            lblIp.TabIndex = 1;
            lblIp.Text = "Sunucu IP:";
            // 
            // lblKullanici
            // 
            lblKullanici.ForeColor = Color.FromArgb(55, 65, 81);
            lblKullanici.Location = new Point(293, 75);
            lblKullanici.Name = "lblKullanici";
            lblKullanici.Size = new Size(90, 25);
            lblKullanici.TabIndex = 3;
            lblKullanici.Text = "Kullanıcı:";
            // 
            // lblDurum
            // 
            lblDurum.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDurum.ForeColor = Color.Firebrick;
            lblDurum.Location = new Point(800, 75);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(175, 25);
            lblDurum.TabIndex = 7;
            lblDurum.Text = "Bağlantı Yok";
            // 
            // lblOda
            // 
            lblOda.Location = new Point(25, 125);
            lblOda.Name = "lblOda";
            lblOda.Size = new Size(115, 25);
            lblOda.TabIndex = 8;
            lblOda.Text = "Sohbet Odası:";
            // 
            // lblKullanicilar
            // 
            lblKullanicilar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblKullanicilar.ForeColor = Color.FromArgb(30, 45, 75);
            lblKullanicilar.Location = new Point(730, 175);
            lblKullanicilar.Name = "lblKullanicilar";
            lblKullanicilar.Size = new Size(245, 30);
            lblKullanicilar.TabIndex = 12;
            lblKullanicilar.Text = "Odada Bulunan Kullanıcılar";
            // 
            // lblOzelBaslik
            // 
            lblOzelBaslik.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblOzelBaslik.ForeColor = Color.FromArgb(124, 58, 237);
            lblOzelBaslik.Location = new Point(730, 400);
            lblOzelBaslik.Name = "lblOzelBaslik";
            lblOzelBaslik.Size = new Size(245, 30);
            lblOzelBaslik.TabIndex = 14;
            lblOzelBaslik.Text = "ÖZEL MESAJ";
            // 
            // txtIpAdresi
            // 
            txtIpAdresi.Location = new Point(125, 72);
            txtIpAdresi.Name = "txtIpAdresi";
            txtIpAdresi.Size = new Size(145, 25);
            txtIpAdresi.TabIndex = 2;
            txtIpAdresi.Text = "127.0.0.1";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(389, 70);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(135, 25);
            txtKullaniciAdi.TabIndex = 4;
            // 
            // txtMesaj
            // 
            txtMesaj.Location = new Point(25, 585);
            txtMesaj.Name = "txtMesaj";
            txtMesaj.PlaceholderText = "Mesajınızı yazınız...";
            txtMesaj.Size = new Size(540, 25);
            txtMesaj.TabIndex = 18;
            txtMesaj.KeyDown += txtMesaj_KeyDown;
            // 
            // txtOzelAlici
            // 
            txtOzelAlici.Location = new Point(730, 440);
            txtOzelAlici.Name = "txtOzelAlici";
            txtOzelAlici.PlaceholderText = "Alıcı kullanıcı adı";
            txtOzelAlici.Size = new Size(245, 25);
            txtOzelAlici.TabIndex = 15;
            // 
            // txtOzelMesaj
            // 
            txtOzelMesaj.Location = new Point(730, 480);
            txtOzelMesaj.Name = "txtOzelMesaj";
            txtOzelMesaj.PlaceholderText = "Özel mesajınız";
            txtOzelMesaj.Size = new Size(245, 25);
            txtOzelMesaj.TabIndex = 16;
            // 
            // cmbOda
            // 
            cmbOda.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOda.Location = new Point(140, 122);
            cmbOda.Name = "cmbOda";
            cmbOda.Size = new Size(180, 25);
            cmbOda.TabIndex = 9;
            // 
            // rtbSohbet
            // 
            rtbSohbet.BackColor = Color.White;
            rtbSohbet.BorderStyle = BorderStyle.FixedSingle;
            rtbSohbet.Font = new Font("Segoe UI", 10F);
            rtbSohbet.ForeColor = Color.FromArgb(31, 41, 55);
            rtbSohbet.Location = new Point(25, 175);
            rtbSohbet.Name = "rtbSohbet";
            rtbSohbet.ReadOnly = true;
            rtbSohbet.Size = new Size(680, 390);
            rtbSohbet.TabIndex = 11;
            rtbSohbet.Text = "";
            // 
            // lstKullanicilar
            // 
            lstKullanicilar.BackColor = Color.White;
            lstKullanicilar.BorderStyle = BorderStyle.FixedSingle;
            lstKullanicilar.Location = new Point(730, 210);
            lstKullanicilar.Name = "lstKullanicilar";
            lstKullanicilar.Size = new Size(245, 155);
            lstKullanicilar.TabIndex = 13;
            // 
            // btnBaglan
            // 
            btnBaglan.BackColor = Color.FromArgb(34, 197, 94);
            btnBaglan.Cursor = Cursors.Hand;
            btnBaglan.FlatAppearance.BorderSize = 0;
            btnBaglan.FlatStyle = FlatStyle.Flat;
            btnBaglan.ForeColor = Color.White;
            btnBaglan.Location = new Point(530, 70);
            btnBaglan.Name = "btnBaglan";
            btnBaglan.Size = new Size(105, 35);
            btnBaglan.TabIndex = 5;
            btnBaglan.Text = "Bağlan";
            btnBaglan.UseVisualStyleBackColor = false;
            btnBaglan.Click += btnBaglan_Click;
            // 
            // btnBaglantiyiKes
            // 
            btnBaglantiyiKes.BackColor = Color.FromArgb(239, 68, 68);
            btnBaglantiyiKes.Cursor = Cursors.Hand;
            btnBaglantiyiKes.FlatAppearance.BorderSize = 0;
            btnBaglantiyiKes.FlatStyle = FlatStyle.Flat;
            btnBaglantiyiKes.ForeColor = Color.White;
            btnBaglantiyiKes.Location = new Point(650, 70);
            btnBaglantiyiKes.Name = "btnBaglantiyiKes";
            btnBaglantiyiKes.Size = new Size(130, 35);
            btnBaglantiyiKes.TabIndex = 6;
            btnBaglantiyiKes.Text = "Bağlantıyı Kes";
            btnBaglantiyiKes.UseVisualStyleBackColor = false;
            btnBaglantiyiKes.Click += btnBaglantiyiKes_Click;
            // 
            // btnMesajGonder
            // 
            btnMesajGonder.BackColor = Color.FromArgb(37, 99, 235);
            btnMesajGonder.Cursor = Cursors.Hand;
            btnMesajGonder.FlatAppearance.BorderSize = 0;
            btnMesajGonder.FlatStyle = FlatStyle.Flat;
            btnMesajGonder.ForeColor = Color.White;
            btnMesajGonder.Location = new Point(580, 580);
            btnMesajGonder.Name = "btnMesajGonder";
            btnMesajGonder.Size = new Size(125, 40);
            btnMesajGonder.TabIndex = 19;
            btnMesajGonder.Text = "Mesaj Gönder";
            btnMesajGonder.UseVisualStyleBackColor = false;
            btnMesajGonder.Click += btnMesajGonder_Click;
            // 
            // btnOzelGonder
            // 
            btnOzelGonder.BackColor = Color.FromArgb(124, 58, 237);
            btnOzelGonder.Cursor = Cursors.Hand;
            btnOzelGonder.FlatAppearance.BorderSize = 0;
            btnOzelGonder.FlatStyle = FlatStyle.Flat;
            btnOzelGonder.ForeColor = Color.White;
            btnOzelGonder.Location = new Point(730, 520);
            btnOzelGonder.Name = "btnOzelGonder";
            btnOzelGonder.Size = new Size(245, 40);
            btnOzelGonder.TabIndex = 17;
            btnOzelGonder.Text = "Özel Mesaj Gönder";
            btnOzelGonder.UseVisualStyleBackColor = false;
            btnOzelGonder.Click += btnOzelGonder_Click;
            // 
            // btnOdayaKatil
            // 
            btnOdayaKatil.BackColor = Color.FromArgb(124, 58, 237);
            btnOdayaKatil.Cursor = Cursors.Hand;
            btnOdayaKatil.FlatAppearance.BorderSize = 0;
            btnOdayaKatil.FlatStyle = FlatStyle.Flat;
            btnOdayaKatil.ForeColor = Color.White;
            btnOdayaKatil.Location = new Point(335, 120);
            btnOdayaKatil.Name = "btnOdayaKatil";
            btnOdayaKatil.Size = new Size(115, 35);
            btnOdayaKatil.TabIndex = 10;
            btnOdayaKatil.Text = "Odaya Katıl";
            btnOdayaKatil.UseVisualStyleBackColor = false;
            btnOdayaKatil.Click += btnOdayaKatil_Click;
            // 
            // Form1
            // 
            BackColor = Color.FromArgb(240, 244, 248);
            ClientSize = new Size(1000, 680);
            Controls.Add(lblBaslik);
            Controls.Add(lblIp);
            Controls.Add(txtIpAdresi);
            Controls.Add(lblKullanici);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(btnBaglan);
            Controls.Add(btnBaglantiyiKes);
            Controls.Add(lblDurum);
            Controls.Add(lblOda);
            Controls.Add(cmbOda);
            Controls.Add(btnOdayaKatil);
            Controls.Add(rtbSohbet);
            Controls.Add(lblKullanicilar);
            Controls.Add(lstKullanicilar);
            Controls.Add(lblOzelBaslik);
            Controls.Add(txtOzelAlici);
            Controls.Add(txtOzelMesaj);
            Controls.Add(btnOzelGonder);
            Controls.Add(txtMesaj);
            Controls.Add(btnMesajGonder);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(850, 650);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yusuf HEX Chat Uygulaması";
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion


    }
}
