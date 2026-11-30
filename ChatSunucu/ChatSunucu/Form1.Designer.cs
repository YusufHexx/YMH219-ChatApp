
namespace ChatSunucu
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Label lblKullaniciBaslik;
        private System.Windows.Forms.Label lblLogBaslik;

        private System.Windows.Forms.Button btnBaslat;
        private System.Windows.Forms.Button btnDurdur;

        private System.Windows.Forms.ListBox lstKullanicilar;
        private System.Windows.Forms.RichTextBox rtbMesajlar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblBaslik = new Label();
            lblDurum = new Label();
            lblKullaniciBaslik = new Label();
            lblLogBaslik = new Label();
            btnBaslat = new Button();
            btnDurdur = new Button();
            lstKullanicilar = new ListBox();
            rtbMesajlar = new RichTextBox();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(30, 45, 75);
            lblBaslik.Location = new Point(25, 20);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(700, 40);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Chat Sunucusu Yönetim Paneli";
            // 
            // lblDurum
            // 
            lblDurum.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDurum.ForeColor = Color.Firebrick;
            lblDurum.Location = new Point(30, 85);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(250, 30);
            lblDurum.TabIndex = 1;
            lblDurum.Text = "Sunucu Kapalı";
            // 
            // lblKullaniciBaslik
            // 
            lblKullaniciBaslik.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblKullaniciBaslik.ForeColor = Color.FromArgb(30, 45, 75);
            lblKullaniciBaslik.Location = new Point(30, 220);
            lblKullaniciBaslik.Name = "lblKullaniciBaslik";
            lblKullaniciBaslik.Size = new Size(340, 30);
            lblKullaniciBaslik.TabIndex = 4;
            lblKullaniciBaslik.Text = "Bağlı Kullanıcılar";
            // 
            // lblLogBaslik
            // 
            lblLogBaslik.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblLogBaslik.ForeColor = Color.FromArgb(30, 45, 75);
            lblLogBaslik.Location = new Point(400, 220);
            lblLogBaslik.Name = "lblLogBaslik";
            lblLogBaslik.Size = new Size(400, 30);
            lblLogBaslik.TabIndex = 6;
            lblLogBaslik.Text = "Sunucu İşlem Geçmişi";
            // 
            // btnBaslat
            // 
            btnBaslat.BackColor = Color.FromArgb(34, 197, 94);
            btnBaslat.Cursor = Cursors.Hand;
            btnBaslat.FlatAppearance.BorderSize = 0;
            btnBaslat.FlatStyle = FlatStyle.Flat;
            btnBaslat.ForeColor = Color.White;
            btnBaslat.Location = new Point(30, 135);
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new Size(190, 45);
            btnBaslat.TabIndex = 2;
            btnBaslat.Text = "Sunucuyu Başlat";
            btnBaslat.UseVisualStyleBackColor = false;
            btnBaslat.Click += btnBaslat_Click;
            // 
            // btnDurdur
            // 
            btnDurdur.BackColor = Color.FromArgb(239, 68, 68);
            btnDurdur.Cursor = Cursors.Hand;
            btnDurdur.FlatAppearance.BorderSize = 0;
            btnDurdur.FlatStyle = FlatStyle.Flat;
            btnDurdur.ForeColor = Color.White;
            btnDurdur.Location = new Point(235, 135);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(190, 45);
            btnDurdur.TabIndex = 3;
            btnDurdur.Text = "Sunucuyu Durdur";
            btnDurdur.UseVisualStyleBackColor = false;
            btnDurdur.Click += btnDurdur_Click;
            // 
            // lstKullanicilar
            // 
            lstKullanicilar.BackColor = Color.White;
            lstKullanicilar.BorderStyle = BorderStyle.FixedSingle;
            lstKullanicilar.Location = new Point(30, 260);
            lstKullanicilar.Name = "lstKullanicilar";
            lstKullanicilar.Size = new Size(340, 257);
            lstKullanicilar.TabIndex = 5;
            // 
            // rtbMesajlar
            // 
            rtbMesajlar.BackColor = Color.White;
            rtbMesajlar.BorderStyle = BorderStyle.FixedSingle;
            rtbMesajlar.Font = new Font("Segoe UI", 9.5F);
            rtbMesajlar.ForeColor = Color.FromArgb(31, 41, 55);
            rtbMesajlar.Location = new Point(400, 260);
            rtbMesajlar.Name = "rtbMesajlar";
            rtbMesajlar.ReadOnly = true;
            rtbMesajlar.Size = new Size(420, 270);
            rtbMesajlar.TabIndex = 7;
            rtbMesajlar.Text = "";
            // 
            // Form1
            // 
            BackColor = Color.FromArgb(240, 244, 248);
            ClientSize = new Size(850, 580);
            Controls.Add(lblBaslik);
            Controls.Add(lblDurum);
            Controls.Add(btnBaslat);
            Controls.Add(btnDurdur);
            Controls.Add(lblKullaniciBaslik);
            Controls.Add(lstKullanicilar);
            Controls.Add(lblLogBaslik);
            Controls.Add(rtbMesajlar);
            Font = new Font("Segoe UI", 10F);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yusuf HEX Chat Sunucu Yönetimi";
            ResumeLayout(false);
        }
    }
}
