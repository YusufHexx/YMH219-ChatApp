
namespace ChatIstemci
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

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
            lblIp = new Label();
            txtIpAdresi = new TextBox();
            lblKullaniciAdi = new Label();
            txtKullaniciAdi = new TextBox();
            btnBaglan = new Button();
            btnBaglantiyiKes = new Button();
            lblDurum = new Label();
            rtbSohbet = new RichTextBox();
            txtMesaj = new TextBox();
            btnMesajGonder = new Button();

            SuspendLayout();

            // lblIp
            lblIp.AutoSize = true;
            lblIp.Location = new Point(30, 25);
            lblIp.Name = "lblIp";
            lblIp.Size = new Size(63, 15);
            lblIp.TabIndex = 0;
            lblIp.Text = "Sunucu IP:";

            // txtIpAdresi
            txtIpAdresi.Location = new Point(30, 50);
            txtIpAdresi.Name = "txtIpAdresi";
            txtIpAdresi.Size = new Size(180, 23);
            txtIpAdresi.TabIndex = 1;
            txtIpAdresi.Text = "127.0.0.1";

            // lblKullaniciAdi
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Location = new Point(30, 90);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(76, 15);
            lblKullaniciAdi.TabIndex = 2;
            lblKullaniciAdi.Text = "Kullanıcı Adı:";

            // txtKullaniciAdi
            txtKullaniciAdi.Location = new Point(30, 115);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(180, 23);
            txtKullaniciAdi.TabIndex = 3;

            // btnBaglan
            btnBaglan.Location = new Point(30, 155);
            btnBaglan.Name = "btnBaglan";
            btnBaglan.Size = new Size(85, 30);
            btnBaglan.TabIndex = 4;
            btnBaglan.Text = "Bağlan";
            btnBaglan.UseVisualStyleBackColor = true;
            btnBaglan.Click += btnBaglan_Click;

            // btnBaglantiyiKes
            btnBaglantiyiKes.Location = new Point(125, 155);
            btnBaglantiyiKes.Name = "btnBaglantiyiKes";
            btnBaglantiyiKes.Size = new Size(105, 30);
            btnBaglantiyiKes.TabIndex = 5;
            btnBaglantiyiKes.Text = "Bağlantıyı Kes";
            btnBaglantiyiKes.UseVisualStyleBackColor = true;
            btnBaglantiyiKes.Click += btnBaglantiyiKes_Click;

            // lblDurum
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(30, 200);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(72, 15);
            lblDurum.TabIndex = 6;
            lblDurum.Text = "Bağlantı Yok";

            // rtbSohbet
            rtbSohbet.Location = new Point(30, 230);
            rtbSohbet.Name = "rtbSohbet";
            rtbSohbet.ReadOnly = true;
            rtbSohbet.Size = new Size(520, 250);
            rtbSohbet.TabIndex = 7;
            rtbSohbet.Text = "";

            // txtMesaj
            txtMesaj.Location = new Point(30, 495);
            txtMesaj.Name = "txtMesaj";
            txtMesaj.Size = new Size(420, 23);
            txtMesaj.TabIndex = 8;
            txtMesaj.KeyDown += txtMesaj_KeyDown;

            // btnMesajGonder
            btnMesajGonder.Location = new Point(460, 492);
            btnMesajGonder.Name = "btnMesajGonder";
            btnMesajGonder.Size = new Size(90, 30);
            btnMesajGonder.TabIndex = 9;
            btnMesajGonder.Text = "Gönder";
            btnMesajGonder.UseVisualStyleBackColor = true;
            btnMesajGonder.Click += btnMesajGonder_Click;

            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(590, 550);

            Controls.Add(btnMesajGonder);
            Controls.Add(txtMesaj);
            Controls.Add(rtbSohbet);
            Controls.Add(lblDurum);
            Controls.Add(btnBaglantiyiKes);
            Controls.Add(btnBaglan);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(txtIpAdresi);
            Controls.Add(lblIp);

            Name = "Form1";
            Text = "Chat İstemcisi";

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblIp;
        private TextBox txtIpAdresi;
        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Button btnBaglan;
        private Button btnBaglantiyiKes;
        private Label lblDurum;
        private RichTextBox rtbSohbet;
        private TextBox txtMesaj;
        private Button btnMesajGonder;
    }
}
