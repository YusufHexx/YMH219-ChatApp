namespace ChatIstemci
{
    public partial class Form1 : Form
    {
        private IstemciYonetici istemciYonetici;
        public Form1()
        {
            InitializeComponent();

            istemciYonetici = new IstemciYonetici();

            istemciYonetici.MesajAlindi += MesajiEkranaYaz;

            istemciYonetici.BaglantiDurumuDegisti += BaglantiDurumunuGoster;

            btnBaglantiyiKes.Enabled = false;
            btnMesajGonder.Enabled = false;

        }

        //Gelen mesajarı sohbet ekranına yaz
        private void MesajiEkranaYaz(string mesaj)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => MesajiEkranaYaz(mesaj)));

                return;
            }

            rtbSohbet.AppendText(mesaj + Environment.NewLine);
        }

        //Bağlantı durumunu göster
        private void BaglantiDurumunuGoster(string durum)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => BaglantiDurumunuGoster(durum)));

                return;
            }

            lblDurum.Text = durum;

            if (durum == "Sunucuya bağlanıldı")
            {
                lblDurum.ForeColor = System.Drawing.Color.Green;
            }
            else
            {
                lblDurum.ForeColor = System.Drawing.Color.Red;

                btnBaglan.Enabled = true;
                btnBaglantiyiKes.Enabled = false;
                btnMesajGonder.Enabled = false;
                txtKullaniciAdi.Enabled = true;
                txtIpAdresi.Enabled = true;
            }
        }

        //Sunucuya bağlan
        private async void btnBaglan_Click(object sender, EventArgs e)
        {
            try
            {
                string ipAdresi = txtIpAdresi.Text.Trim();
                string kullaniciAdi = txtKullaniciAdi.Text.Trim();

                if (string.IsNullOrWhiteSpace(kullaniciAdi))
                {
                    MessageBox.Show("Lütfen kullanıcı adı giriniz(Boş bırakılamaz!).");
                    return;
                }

                btnBaglan.Enabled = false;

                await istemciYonetici.BaglanAsync(ipAdresi, 5000, kullaniciAdi);
                
                btnBaglantiyiKes.Enabled = true;
                btnMesajGonder.Enabled = true;

                txtKullaniciAdi.Enabled = false;
                txtIpAdresi.Enabled = false;
            }
            catch (Exception hata)
            {
                MessageBox.Show("Bağlantı kurulamadı: " + hata.Message);

                btnBaglan.Enabled = true;
            }
        }

        //Bağlatnı kes
        private void btnBaglantiyiKes_Click(object sender, EventArgs e)
        {
            istemciYonetici.BaglantiyiKes();

            lblDurum.Text = "Bağlantı Yok";
            lblDurum.ForeColor = System.Drawing.Color.Red;

            btnBaglan.Enabled = true;
            btnBaglantiyiKes.Enabled = false;
            btnMesajGonder.Enabled = false;

            txtKullaniciAdi.Enabled = true;
            txtIpAdresi.Enabled = true;
        }

        //Mesajı gönderiyoruz
        private async void btnMesajGonder_Click(object sender, EventArgs e)
        {
            try
            {
                string mesaj = txtMesaj.Text.Trim();

                if (string.IsNullOrWhiteSpace(mesaj)) return;

                await istemciYonetici.MesajGonderAsync(mesaj);

                txtMesaj.Clear();
                txtMesaj.Focus();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Mesaj gönderilemedi: " + hata.Message);
            }
        }

        //Enter'a bastığımızda mesaj göndersin
        private void txtMesaj_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                if (btnMesajGonder.Enabled) btnMesajGonder.PerformClick();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            istemciYonetici.BaglantiyiKes();

            base.OnFormClosing(e);
        }
    }
}
