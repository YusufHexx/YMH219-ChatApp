namespace ChatIstemci
{
    public partial class Form1 : Form
    {
        private IstemciYonetici istemciYonetici;
        public Form1()
        {
            InitializeComponent();

            istemciYonetici = new IstemciYonetici();

            istemciYonetici.MesajAlindi += MesajiGoster;

            istemciYonetici.BaglantiDurumuDegisti += DurumuGoster;

            istemciYonetici.KullaniciListesiAlindi += KullaniciListesiniGoster;

            cmbOda.Items.AddRange(new object[]
            {
                "Genel",
                "Yazilim",
                "Oyun",
                "Muhabbet"
            });
            
            cmbOda.SelectedIndex = 0;

            BaglantiButonlariniAyarla(false);

        }

        private void MesajiGoster(string mesaj)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => MesajiGoster(mesaj)));
                return;
            }

            rtbSohbet.AppendText(
                mesaj + Environment.NewLine);
        }

        private void DurumuGoster(string durum)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => DurumuGoster(durum)));
                return;
            }

            lblDurum.Text = durum;

            lblDurum.ForeColor =
                durum == "Sunucuya bağlanıldı."
                ? Color.ForestGreen
                : Color.Firebrick;

            if (durum != "Sunucuya bağlanıldı.")
                BaglantiButonlariniAyarla(false);
                lstKullanicilar.Items.Clear();
        }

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
                string[] kullanicilar = liste.Split(',',StringSplitOptions.RemoveEmptyEntries);

                foreach (string kullanici in kullanicilar)
                {
                    lstKullanicilar.Items.Add(kullanici.Trim());
                }
            }
        }

        private void BaglantiButonlariniAyarla(bool bagli)
        {
            btnBaglan.Enabled = !bagli;
            btnBaglantiyiKes.Enabled = bagli;

            btnMesajGonder.Enabled = bagli;
            btnOzelGonder.Enabled = bagli;
            btnOdayaKatil.Enabled = bagli;

            txtIpAdresi.Enabled = !bagli;
            txtKullaniciAdi.Enabled = !bagli;
            cmbOda.Enabled = bagli;
        }



        //Sunucuya bağlan
        private async void btnBaglan_Click(object sender, EventArgs e)
        {
            try
            {
                string kullaniciAdi =
                    txtKullaniciAdi.Text.Trim();

                if (string.IsNullOrWhiteSpace(kullaniciAdi) ||
                    kullaniciAdi.Contains('|') ||
                    kullaniciAdi.Contains(','))
                {
                    MessageBox.Show(
                        "Geçerli bir kullanıcı adı giriniz.");

                    return;
                }

                string ipAdresi = txtIpAdresi.Text.Trim();

                string oda = cmbOda.Text.Trim();

                if (string.IsNullOrWhiteSpace(oda) ||
                    oda.Contains('|'))
                {
                    MessageBox.Show("Geçerli bir oda seçiniz.");
                    return;
                }

                btnBaglan.Enabled = false;

                await istemciYonetici.BaglanAsync(
                    ipAdresi, 5000, kullaniciAdi, oda);

                BaglantiButonlariniAyarla(true);
            }
            catch (Exception hata)
            {
                MessageBox.Show(
                    "Bağlantı hatası: " + hata.Message);

                BaglantiButonlariniAyarla(false);
            }
        }

        private async void btnMesajGonder_Click(
            object sender, EventArgs e)
        {
            try
            {
                string mesaj = txtMesaj.Text.Trim();

                if (string.IsNullOrWhiteSpace(mesaj))
                    return;

                await istemciYonetici.MesajGonderAsync(mesaj);

                txtMesaj.Clear();
                txtMesaj.Focus();
            }
            catch (Exception hata)
            {
                MessageBox.Show(hata.Message);
            }
        }

        private async void btnOzelGonder_Click(
            object sender, EventArgs e)
        {
            try
            {
                string alici = txtOzelAlici.Text.Trim();
                string mesaj = txtOzelMesaj.Text.Trim();

                if (string.IsNullOrWhiteSpace(alici) ||
                    string.IsNullOrWhiteSpace(mesaj))
                {
                    MessageBox.Show(
                        "Alıcı ve mesaj alanlarını doldurunuz.");

                    return;
                }

                if (alici.Contains('|'))
                {
                    MessageBox.Show("Geçersiz alıcı adı.");
                    return;
                }

                await istemciYonetici.OzelMesajGonderAsync(
                    alici, mesaj);

                txtOzelMesaj.Clear();
            }
            catch (Exception hata)
            {
                MessageBox.Show(hata.Message);
            }
        }

        private async void btnOdayaKatil_Click(
            object sender, EventArgs e)
        {
            try
            {
                string oda = cmbOda.Text.Trim();

                if (string.IsNullOrWhiteSpace(oda) ||
                    oda.Contains('|'))
                    return;

                await istemciYonetici.OdayaKatilAsync(oda);
            }
            catch (Exception hata)
            {
                MessageBox.Show(hata.Message);
            }
        }

        private void btnBaglantiyiKes_Click(
            object sender, EventArgs e)
        {
            istemciYonetici.BaglantiyiKes();

            lblDurum.Text = "Bağlantı Yok";
            lblDurum.ForeColor = Color.Firebrick;

            lstKullanicilar.Items.Clear();

            BaglantiButonlariniAyarla(false);
        }

        protected override void OnFormClosing(
            FormClosingEventArgs e)
        {
            istemciYonetici.BaglantiyiKes();

            base.OnFormClosing(e);
        }

        private void txtMesaj_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
    {
                e.SuppressKeyPress = true;
                btnMesajGonder.PerformClick();
            }
        }
    }
}
