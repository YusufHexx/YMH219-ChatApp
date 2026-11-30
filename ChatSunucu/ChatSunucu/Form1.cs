namespace ChatSunucu
{
    public partial class Form1 : Form
    {
        private SunucuYonetici sunucuYonetici;

        
        public Form1()
        {
            InitializeComponent();

            sunucuYonetici = new SunucuYonetici();

            sunucuYonetici.MesajGeldi += SunucuMesajiGeldi;
            sunucuYonetici.KullaniciListesiDegisti += KullaniciListesiniGoster;

            btnDurdur.Enabled = false;
        }

        // Sunucu mesajlarını ekranda gösteriyoruz
        // (başka thread'den geldiği için Invoke ile UI thread'ine geçiyoruz)
        private void SunucuMesajiGeldi(string mesaj)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SunucuMesajiGeldi(mesaj)));
                return;
            }

            rtbMesajlar.AppendText(mesaj + Environment.NewLine);
        }

        // Bağlı kullanıcıları listeliyoruz
        private void KullaniciListesiniGoster(string liste)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => KullaniciListesiniGoster(liste)));
                return;
            }

            lstKullanicilar.Items.Clear();

            if (!string.IsNullOrWhiteSpace(liste))
            {
                string[] kullanicilar = liste.Split(new string[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);

                lstKullanicilar.Items.AddRange(kullanicilar);
            }
        }

        // Başlat butonuna basılınca sunucuyu 5000 portunda açar
        private async void btnBaslat_Click(object sender, EventArgs e)
        {
            try
            {
                await sunucuYonetici.BaslatAsync(5000);

                lblDurum.Text = "Sunucu Aktif";
                btnBaslat.Enabled = false;
                btnDurdur.Enabled = true;
            }
            catch (Exception hata)
            {
                MessageBox.Show("Sunucu başlatılamadı: " + hata.Message);
            }
        }

        // Durdur butonuna basılınca sunucuyu kapatır, butonları eski haline getirir
        private void btnDurdur_Click(object sender, EventArgs e)
        {
            sunucuYonetici.Durdur();

            lblDurum.Text = "Sunucu Kapalı";
            btnBaslat.Enabled = true;
            btnDurdur.Enabled = false;
        }

        // Form kapanırsa sunucuyu da kapat
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            sunucuYonetici.Durdur();

            base.OnFormClosing(e);
        }

    }
}
