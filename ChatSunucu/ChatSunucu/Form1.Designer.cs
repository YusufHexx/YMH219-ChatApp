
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
            components = new System.ComponentModel.Container();

            lblBaslik = new System.Windows.Forms.Label();
            lblDurum = new System.Windows.Forms.Label();
            lblKullaniciBaslik = new System.Windows.Forms.Label();
            lblLogBaslik = new System.Windows.Forms.Label();

            btnBaslat = new System.Windows.Forms.Button();
            btnDurdur = new System.Windows.Forms.Button();

            lstKullanicilar = new System.Windows.Forms.ListBox();
            rtbMesajlar = new System.Windows.Forms.RichTextBox();

            SuspendLayout();

            // Form1
            Text = "Chat Sunucu Yönetimi";
            ClientSize = new System.Drawing.Size(850, 580);
            StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;

            BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            Font = new System.Drawing.Font("Segoe UI", 10F);

            // lblBaslik
            lblBaslik.Text = "CHAT SUNUCU YÖNETİM PANELİ";
            lblBaslik.Location = new System.Drawing.Point(25, 20);
            lblBaslik.Size = new System.Drawing.Size(700, 40);
            lblBaslik.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            lblBaslik.ForeColor = System.Drawing.Color.FromArgb(30, 45, 75);

            // lblDurum
            lblDurum.Text = "Sunucu Kapalı";
            lblDurum.Location = new System.Drawing.Point(30, 85);
            lblDurum.Size = new System.Drawing.Size(250, 30);
            lblDurum.Font = new System.Drawing.Font(
                "Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblDurum.ForeColor = System.Drawing.Color.Firebrick;

            // btnBaslat
            btnBaslat.Text = "SUNUCUYU BAŞLAT";
            btnBaslat.Location = new System.Drawing.Point(30, 135);
            btnBaslat.Size = new System.Drawing.Size(190, 45);
            btnBaslat.BackColor = System.Drawing.Color.FromArgb(34, 197, 94);
            btnBaslat.ForeColor = System.Drawing.Color.White;
            btnBaslat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBaslat.FlatAppearance.BorderSize = 0;
            btnBaslat.Cursor = System.Windows.Forms.Cursors.Hand;
            btnBaslat.Click += btnBaslat_Click;

            // btnDurdur
            btnDurdur.Text = "SUNUCUYU DURDUR";
            btnDurdur.Location = new System.Drawing.Point(235, 135);
            btnDurdur.Size = new System.Drawing.Size(190, 45);
            btnDurdur.BackColor = System.Drawing.Color.FromArgb(239, 68, 68);
            btnDurdur.ForeColor = System.Drawing.Color.White;
            btnDurdur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDurdur.FlatAppearance.BorderSize = 0;
            btnDurdur.Cursor = System.Windows.Forms.Cursors.Hand;
            btnDurdur.Click += btnDurdur_Click;

            // lblKullaniciBaslik
            lblKullaniciBaslik.Text = "BAĞLI KULLANICILAR";
            lblKullaniciBaslik.Location = new System.Drawing.Point(30, 220);
            lblKullaniciBaslik.Size = new System.Drawing.Size(340, 30);
            lblKullaniciBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblKullaniciBaslik.ForeColor = System.Drawing.Color.FromArgb(30, 45, 75);

            // lstKullanicilar
            lstKullanicilar.Location = new System.Drawing.Point(30, 260);
            lstKullanicilar.Size = new System.Drawing.Size(340, 270);
            lstKullanicilar.BackColor = System.Drawing.Color.White;
            lstKullanicilar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // lblLogBaslik
            lblLogBaslik.Text = "SUNUCU İŞLEM GEÇMİŞİ";
            lblLogBaslik.Location = new System.Drawing.Point(400, 220);
            lblLogBaslik.Size = new System.Drawing.Size(400, 30);
            lblLogBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblLogBaslik.ForeColor = System.Drawing.Color.FromArgb(30, 45, 75);

            // rtbMesajlar
            rtbMesajlar.Location = new System.Drawing.Point(400, 260);
            rtbMesajlar.Size = new System.Drawing.Size(420, 270);
            rtbMesajlar.ReadOnly = true;
            rtbMesajlar.BackColor = System.Drawing.Color.White;
            rtbMesajlar.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            rtbMesajlar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            rtbMesajlar.Font = new System.Drawing.Font("Segoe UI", 9.5F);

            
            Controls.AddRange(new System.Windows.Forms.Control[]
            {
                lblBaslik,
                lblDurum,
                btnBaslat,
                btnDurdur,
                lblKullaniciBaslik,
                lstKullanicilar,
                lblLogBaslik,
                rtbMesajlar
            });

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
