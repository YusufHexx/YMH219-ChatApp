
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
            lblBaslik = new System.Windows.Forms.Label();
            lblIp = new System.Windows.Forms.Label();
            lblKullanici = new System.Windows.Forms.Label();
            lblDurum = new System.Windows.Forms.Label();
            lblOda = new System.Windows.Forms.Label();
            lblKullanicilar = new System.Windows.Forms.Label();
            lblOzelBaslik = new System.Windows.Forms.Label();

            txtIpAdresi = new System.Windows.Forms.TextBox();
            txtKullaniciAdi = new System.Windows.Forms.TextBox();
            txtMesaj = new System.Windows.Forms.TextBox();
            txtOzelAlici = new System.Windows.Forms.TextBox();
            txtOzelMesaj = new System.Windows.Forms.TextBox();

            cmbOda = new System.Windows.Forms.ComboBox();

            rtbSohbet = new System.Windows.Forms.RichTextBox();
            lstKullanicilar = new System.Windows.Forms.ListBox();

            btnBaglan = new System.Windows.Forms.Button();
            btnBaglantiyiKes = new System.Windows.Forms.Button();
            btnMesajGonder = new System.Windows.Forms.Button();
            btnOzelGonder = new System.Windows.Forms.Button();
            btnOdayaKatil = new System.Windows.Forms.Button();

            SuspendLayout();
            // lblBaslik
            lblBaslik.Text = "CHAT UYGULAMASI";
            lblBaslik.Location = new System.Drawing.Point(25, 15);
            lblBaslik.Size = new System.Drawing.Size(450, 35);
            lblBaslik.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            lblBaslik.ForeColor = System.Drawing.Color.FromArgb(30, 45, 75);

            // lblIp
            lblIp.Text = "Sunucu IP:";
            lblIp.Location = new System.Drawing.Point(25, 75);
            lblIp.Size = new System.Drawing.Size(100, 25);
            lblIp.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);

            // txtIpAdresi
            txtIpAdresi.Location = new System.Drawing.Point(125, 72);
            txtIpAdresi.Size = new System.Drawing.Size(145, 30);
            txtIpAdresi.Text = "127.0.0.1";

            // lblKullanici
            lblKullanici.Text = "Kullanıcı:";
            lblKullanici.Location = new System.Drawing.Point(290, 75);
            lblKullanici.Size = new System.Drawing.Size(90, 25);
            lblKullanici.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);

            // txtKullaniciAdi
            txtKullaniciAdi.Location = new System.Drawing.Point(375, 72);
            txtKullaniciAdi.Size = new System.Drawing.Size(135, 30);



            // btnBaglan
            btnBaglan.Text = "Bağlan";
            btnBaglan.Location = new System.Drawing.Point(530, 70);
            btnBaglan.Size = new System.Drawing.Size(105, 35);
            btnBaglan.BackColor = System.Drawing.Color.FromArgb(34, 197, 94);
            btnBaglan.ForeColor = System.Drawing.Color.White;
            btnBaglan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBaglan.FlatAppearance.BorderSize = 0;
            btnBaglan.Cursor = System.Windows.Forms.Cursors.Hand;
            btnBaglan.Click += btnBaglan_Click;

            // btnBaglantiyiKes
            btnBaglantiyiKes.Text = "Bağlantıyı Kes";
            btnBaglantiyiKes.Location = new System.Drawing.Point(650, 70);
            btnBaglantiyiKes.Size = new System.Drawing.Size(130, 35);
            btnBaglantiyiKes.BackColor = System.Drawing.Color.FromArgb(239, 68, 68);
            btnBaglantiyiKes.ForeColor = System.Drawing.Color.White;
            btnBaglantiyiKes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBaglantiyiKes.FlatAppearance.BorderSize = 0;
            btnBaglantiyiKes.Cursor = System.Windows.Forms.Cursors.Hand;
            btnBaglantiyiKes.Click += btnBaglantiyiKes_Click;

            // lblDurum
            lblDurum.Text = "Bağlantı Yok";
            lblDurum.Location = new System.Drawing.Point(800, 75);
            lblDurum.Size = new System.Drawing.Size(175, 25);
            lblDurum.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblDurum.ForeColor = System.Drawing.Color.Firebrick;

            // lblOda
            lblOda.Text = "Sohbet Odası:";
            lblOda.Location = new System.Drawing.Point(25, 125);
            lblOda.Size = new System.Drawing.Size(115, 25);

            // cmbOda
            cmbOda.Location = new System.Drawing.Point(140, 122);
            cmbOda.Size = new System.Drawing.Size(180, 30);
            cmbOda.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // btnOdayaKatilL
            btnOdayaKatil.Text = "Odaya Katıl";
            btnOdayaKatil.Location = new System.Drawing.Point(335, 120);
            btnOdayaKatil.Size = new System.Drawing.Size(115, 35);
            btnOdayaKatil.BackColor = System.Drawing.Color.FromArgb(124, 58, 237);
            btnOdayaKatil.ForeColor = System.Drawing.Color.White;
            btnOdayaKatil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnOdayaKatil.FlatAppearance.BorderSize = 0;
            btnOdayaKatil.Cursor = System.Windows.Forms.Cursors.Hand;
            btnOdayaKatil.Click += btnOdayaKatil_Click;

            // rtbSohbet
            rtbSohbet.Location = new System.Drawing.Point(25, 175);
            rtbSohbet.Size = new System.Drawing.Size(680, 390);
            rtbSohbet.ReadOnly = true;
            rtbSohbet.BackColor = System.Drawing.Color.White;
            rtbSohbet.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            rtbSohbet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            rtbSohbet.Font = new System.Drawing.Font("Segoe UI", 10F);

            // lblKullanicilar
            lblKullanicilar.Text = "ÇEVRİMİÇİ KULLANICILAR";
            lblKullanicilar.Location = new System.Drawing.Point(730, 175);
            lblKullanicilar.Size = new System.Drawing.Size(245, 30);
            lblKullanicilar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblKullanicilar.ForeColor = System.Drawing.Color.FromArgb(30, 45, 75);

            // lstKullanicilar
            lstKullanicilar.Location = new System.Drawing.Point(730, 210);
            lstKullanicilar.Size = new System.Drawing.Size(245, 170);
            lstKullanicilar.BackColor = System.Drawing.Color.White;
            lstKullanicilar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // lblOzelBaslik
            lblOzelBaslik.Text = "ÖZEL MESAJ";
            lblOzelBaslik.Location = new System.Drawing.Point(730, 400);
            lblOzelBaslik.Size = new System.Drawing.Size(245, 30);
            lblOzelBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblOzelBaslik.ForeColor = System.Drawing.Color.FromArgb(124, 58, 237);

            // txtOzelAlici
            txtOzelAlici.Location = new System.Drawing.Point(730, 440);
            txtOzelAlici.Size = new System.Drawing.Size(245, 30);
            txtOzelAlici.PlaceholderText = "Alıcı kullanıcı adı";

            // txtOzelMesaj
            txtOzelMesaj.Location = new System.Drawing.Point(730, 480);
            txtOzelMesaj.Size = new System.Drawing.Size(245, 30);
            txtOzelMesaj.PlaceholderText = "Özel mesajınız";

            // btnOzelGonder
            btnOzelGonder.Text = "Özel Mesaj Gönder";
            btnOzelGonder.Location = new System.Drawing.Point(730, 520);
            btnOzelGonder.Size = new System.Drawing.Size(245, 40);
            btnOzelGonder.BackColor = System.Drawing.Color.FromArgb(124, 58, 237);
            btnOzelGonder.ForeColor = System.Drawing.Color.White;
            btnOzelGonder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnOzelGonder.FlatAppearance.BorderSize = 0;
            btnOzelGonder.Cursor = System.Windows.Forms.Cursors.Hand;
            btnOzelGonder.Click += btnOzelGonder_Click;

            // txtMesaj
            txtMesaj.Location = new System.Drawing.Point(25, 585);
            txtMesaj.Size = new System.Drawing.Size(540, 35);
            txtMesaj.PlaceholderText = "Mesajınızı yazınız...";
            txtMesaj.KeyDown += txtMesaj_KeyDown;


            // btnMesajGonder
            btnMesajGonder.Text = "Mesaj Gönder";
            btnMesajGonder.Location = new System.Drawing.Point(580, 580);
            btnMesajGonder.Size = new System.Drawing.Size(125, 40);
            btnMesajGonder.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnMesajGonder.ForeColor = System.Drawing.Color.White;
            btnMesajGonder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMesajGonder.FlatAppearance.BorderSize = 0;
            btnMesajGonder.Cursor = System.Windows.Forms.Cursors.Hand;
            btnMesajGonder.Click += btnMesajGonder_Click;

            // Form1
            Text = "Chat Uygulaması";
            ClientSize = new System.Drawing.Size(1000, 680);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            MinimumSize = new System.Drawing.Size(850, 650);


            
            Controls.AddRange(new System.Windows.Forms.Control[]
            {
                lblBaslik, lblIp, txtIpAdresi,
                lblKullanici, txtKullaniciAdi,
                btnBaglan, btnBaglantiyiKes, lblDurum,
                lblOda, cmbOda, btnOdayaKatil,
                rtbSohbet, lblKullanicilar, lstKullanicilar,
                lblOzelBaslik, txtOzelAlici, txtOzelMesaj,
                btnOzelGonder, txtMesaj, btnMesajGonder
            });

            ResumeLayout(false);
            PerformLayout();
        }

        

        #endregion


    }
}
