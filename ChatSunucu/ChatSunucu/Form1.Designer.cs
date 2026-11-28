namespace ChatSunucu
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnBaslat = new Button();
            btnDurdur = new Button();
            lblDurum = new Label();
            lstKullanicilar = new ListBox();
            rtbMesajlar = new RichTextBox();
            SuspendLayout();
            // 
            // btnBaslat
            // 
            btnBaslat.Location = new Point(201, 45);
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new Size(119, 27);
            btnBaslat.TabIndex = 0;
            btnBaslat.Text = "Sunucuyu Başlat";
            btnBaslat.UseVisualStyleBackColor = true;
            btnBaslat.Click += btnBaslat_Click;
            // 
            // btnDurdur
            // 
            btnDurdur.Location = new Point(326, 45);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(129, 27);
            btnDurdur.TabIndex = 1;
            btnDurdur.Text = "Sunucuyu Durdur";
            btnDurdur.UseVisualStyleBackColor = true;
            btnDurdur.Click += btnDurdur_Click;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(12, 28);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(82, 15);
            lblDurum.TabIndex = 2;
            lblDurum.Text = "Sunucu Kapalı";
            // 
            // lstKullanicilar
            // 
            lstKullanicilar.FormattingEnabled = true;
            lstKullanicilar.Location = new Point(12, 48);
            lstKullanicilar.Name = "lstKullanicilar";
            lstKullanicilar.Size = new Size(172, 364);
            lstKullanicilar.TabIndex = 3;
            // 
            // rtbMesajlar
            // 
            rtbMesajlar.Location = new Point(201, 78);
            rtbMesajlar.Name = "rtbMesajlar";
            rtbMesajlar.Size = new Size(254, 334);
            rtbMesajlar.TabIndex = 4;
            rtbMesajlar.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(476, 443);
            Controls.Add(rtbMesajlar);
            Controls.Add(lstKullanicilar);
            Controls.Add(lblDurum);
            Controls.Add(btnDurdur);
            Controls.Add(btnBaslat);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBaslat;
        private Button btnDurdur;
        private Label lblDurum;
        private ListBox lstKullanicilar;
        private RichTextBox rtbMesajlar;
    }
}
