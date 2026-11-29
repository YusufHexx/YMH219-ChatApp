using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ChatSunucu
{
    internal class SunucuYonetici
    {
        private class KullaniciOturumu
        {
            public TcpClient Istemci { get; set; }
            public StreamReader Okuyucu { get; set; }
            public StreamWriter Yazici { get; set; }
            public SemaphoreSlim GondermeKilidi { get; } =
                new SemaphoreSlim(1, 1);

            public string KullaniciAdi { get; set; }
            public string Oda { get; set; }
        }

        private TcpListener sunucu;
        private CancellationTokenSource iptalKaynak;

        private ConcurrentDictionary<TcpClient, KullaniciOturumu>
            bagliKullanicilar = new();

        private readonly SemaphoreSlim dosyaKilidi = new(1, 1);

        public event Action<string> MesajGeldi;
        public event Action<string> KullaniciListesiDegisti;

        private string DosyaYolu =>
           Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
               "ChatGecmisi.txt");

        //Sunucuyu başlatıyoruz
        public Task BaslatAsync(int port)
        {
            sunucu = new TcpListener(IPAddress.Any, port);
            sunucu.Start();

            iptalKaynak = new CancellationTokenSource();

            MesajGeldi?.Invoke("Sunucu başlatıldı. Port: " + port);

            _ = IstemcileriKabulEtAsync(iptalKaynak.Token);

            return Task.CompletedTask;
        }

        //Yeni istemcileri kabul etme
        private async Task IstemcileriKabulEtAsync(
             CancellationToken belirteci)
        {
            try
            {
                while (!belirteci.IsCancellationRequested)
                {
                    TcpClient istemci =
                        await sunucu.AcceptTcpClientAsync(belirteci);

                    _ = IstemciyiYonetAsync(istemci, belirteci);
                }
            }
            catch (OperationCanceledException) { }
            catch (ObjectDisposedException) { }
            catch (Exception hata)
            {
                MesajGeldi?.Invoke(hata.Message);
            }
        }

        //Alttaki metod da istemcinin bağlantısını yönetiyoruz 
        private async Task IstemciyiYonetAsync(
            TcpClient istemci, CancellationToken belirteci)
        {
            KullaniciOturumu oturum = null;

            try
            {
                NetworkStream akis = istemci.GetStream();

                oturum = new KullaniciOturumu
                {
                    Istemci = istemci,
                    Okuyucu = new StreamReader(akis, Encoding.UTF8),
                    Yazici = new StreamWriter(
                        akis, new UTF8Encoding(false))
                    {
                        AutoFlush = true,
                        NewLine = "\n"
                    }
                };

                string giris = await oturum.Okuyucu.ReadLineAsync(
                    belirteci);

                string[] bilgiler = giris?.Split('|', 3);

                if (bilgiler == null || bilgiler.Length != 3 ||
                    bilgiler[0] != "GIRIS")
                    return;

                oturum.KullaniciAdi = bilgiler[1].Trim();
                oturum.Oda = bilgiler[2].Trim();

                if (string.IsNullOrWhiteSpace(oturum.KullaniciAdi) ||
                    string.IsNullOrWhiteSpace(oturum.Oda))
                    return;

                bagliKullanicilar.TryAdd(istemci, oturum);

                MesajGeldi?.Invoke(
                    oturum.KullaniciAdi + " bağlandı. Oda: " +
                    oturum.Oda);

                await OdayaMesajGonderAsync(
                    oturum.Oda,
                    "[SİSTEM] " + oturum.KullaniciAdi +
                    " odaya katıldı.");

                await KullaniciListeleriniGuncelleAsync();

                while (!belirteci.IsCancellationRequested)
                {
                    string mesaj =
                        await oturum.Okuyucu.ReadLineAsync(belirteci);

                    if (mesaj == null)
                        break;

                    string[] parcalar = mesaj.Split('|', 3);

                    switch (parcalar[0])
                    {
                        case "MESAJ":
                            if (parcalar.Length == 2 &&
                                !string.IsNullOrWhiteSpace(parcalar[1]))
                            {
                                //Normal mesajda | karakteri kullanılırsa mesaj kaybolabilir,kaybolmasın diye onu ekledik.
                                string icerik = string.Join("|", parcalar.Skip(1));

                                string metin =
                                    "[" + DateTime.Now.ToString("HH:mm:ss") +
                                    "] " + oturum.KullaniciAdi +
                                    ": " + icerik;

                                await OdayaMesajGonderAsync(
                                    oturum.Oda, metin);
                            }
                            break;

                        case "OZEL":
                            if (parcalar.Length == 3)
                            {
                                await OzelMesajGonderAsync(
                                    oturum, parcalar[1], parcalar[2]);
                            }
                            break;

                        case "ODA":
                            if (parcalar.Length == 2 &&
                                !string.IsNullOrWhiteSpace(parcalar[1]))
                            {
                                string eskiOda = oturum.Oda;

                                oturum.Oda = parcalar[1].Trim();

                                await OdayaMesajGonderAsync(
                                    eskiOda,
                                    "[SİSTEM] " + oturum.KullaniciAdi +
                                    " odadan ayrıldı.");

                                await OdayaMesajGonderAsync(
                                    oturum.Oda,
                                    "[SİSTEM] " + oturum.KullaniciAdi +
                                    " odaya katıldı.");

                                await GonderAsync(
                                    oturum, "ODA_OK|" + oturum.Oda);

                                await KullaniciListeleriniGuncelleAsync();
                            }
                            break;

                        case "KULLANICILAR":
                            await KullaniciListesiniGonderAsync(oturum);
                            break;
                    }
                }
            }
            catch (OperationCanceledException) { }
            catch (IOException) { }
            catch (ObjectDisposedException) { }
            catch (Exception hata)
            {
                MesajGeldi?.Invoke("İstemci hatası: " + hata.Message);
            }
            finally
            {
                bagliKullanicilar.TryRemove(istemci, out _);

                if (oturum != null &&
                    !string.IsNullOrEmpty(oturum.KullaniciAdi))
                {
                    MesajGeldi?.Invoke(
                        oturum.KullaniciAdi + " bağlantıyı kesti.");

                    await OdayaMesajGonderAsync(
                        oturum.Oda,
                        "[SİSTEM] " + oturum.KullaniciAdi +
                        " sohbetten ayrıldı.");

                    await KullaniciListeleriniGuncelleAsync();
                }

                istemci.Close();
            }
        }

        private async Task GonderAsync(
           KullaniciOturumu oturum, string mesaj)
        {
            await oturum.GondermeKilidi.WaitAsync();

            try
            {
                await oturum.Yazici.WriteLineAsync(mesaj);
            }
            finally
            {
                oturum.GondermeKilidi.Release();
            }
        }

        private async Task OdayaMesajGonderAsync(
            string oda, string mesaj)
        {
            await MesajiKaydetAsync(oda, mesaj);

            MesajGeldi?.Invoke("[" + oda + "] " + mesaj);

            var kullanicilar = bagliKullanicilar.Values
                .Where(k => k.Oda == oda)
                .ToList();

            foreach (var kullanici in kullanicilar)
            {
                try
                {
                    await GonderAsync(kullanici, mesaj);
                }
                catch { }
            }
        }

        private async Task OzelMesajGonderAsync(
            KullaniciOturumu gonderen,
            string aliciAdi, string mesaj)
        {
            var alici = bagliKullanicilar.Values.FirstOrDefault(
                k => string.Equals(
                    k.KullaniciAdi, aliciAdi,
                    StringComparison.OrdinalIgnoreCase));

            if (alici == null)
            {
                await GonderAsync(
                    gonderen, "HATA|Kullanıcı bulunamadı.");
                return;
            }

            string zaman = DateTime.Now.ToString("HH:mm:ss");

            string aliciMesaji =
                "[ÖZEL] [" + zaman + "] " +
                gonderen.KullaniciAdi + ": " + mesaj;

            string gonderenMesaji =
                "[ÖZEL] [" + zaman + "] " +
                "Sana -> " + aliciAdi + ": " + mesaj;

            await GonderAsync(alici, aliciMesaji);
            await GonderAsync(gonderen, gonderenMesaji);

            MesajGeldi?.Invoke(gonderenMesaji);
            await MesajiKaydetAsync(
                "ÖZEL", gonderen.KullaniciAdi +
                " -> " + aliciAdi + ": " + mesaj);
        }

        private async Task MesajiKaydetAsync(
            string oda, string mesaj)
        {
            await dosyaKilidi.WaitAsync();

            try
            {
                string kayit =
                    DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") +
                    " | " + oda + " | " + mesaj;

                await File.AppendAllTextAsync(
                    DosyaYolu, kayit + Environment.NewLine);
            }
            catch (Exception hata)
            {
                MesajGeldi?.Invoke(
                    "Dosya kayıt hatası: " + hata.Message);
            }
            finally
            {
                dosyaKilidi.Release();
            }
        }

        private async Task KullaniciListesiniGonderAsync(
            KullaniciOturumu oturum)
        {
            string liste = string.Join(",",
                bagliKullanicilar.Values
                    .Where(k => k.Oda == oturum.Oda)
                    .Select(k => k.KullaniciAdi));

            await GonderAsync(oturum, "KULLANICILER|" + liste);
        }

        private async Task KullaniciListeleriniGuncelleAsync()
        {
            foreach (var oturum in bagliKullanicilar.Values)
            {
                await KullaniciListesiniGonderAsync(oturum);
            }

            string liste = string.Join(
                Environment.NewLine,
                bagliKullanicilar.Values.Select(
                    k => k.KullaniciAdi + " - " + k.Oda));

            KullaniciListesiDegisti?.Invoke(liste);
        }


        // Mesajı bütün bağlı istemcilere gönderir
        private async Task MesajlariDagitAsync(string mesaj)
        {
            MesajGeldi?.Invoke(mesaj);

            string kodlanmisMesaj = mesaj + "\n";
            byte[] veri = Encoding.UTF8.GetBytes(kodlanmisMesaj);

            foreach (var kullanici in bagliKullanicilar)
            {
                try
                {
                    NetworkStream agAkisi = kullanici.Key.GetStream();

                    await agAkisi.WriteAsync(veri);
                    await agAkisi.FlushAsync();
                }
                catch
                {
                    // Bağlantı koparsa istemci sonraki kontrolde siliyor
                }
            }
        }

        // Bağlı kullanıcı listesini güncelleme
        private void KullaniciListesiniGuncelle()
        {
            string liste = string.Join(Environment.NewLine, bagliKullanicilar.Values);

            KullaniciListesiDegisti?.Invoke(liste);
        }

        //Sunucuyu durdur
        public void Durdur()
        {
            iptalKaynak?.Cancel();
            sunucu?.Stop();

            foreach (var kullanici in bagliKullanicilar.Values)
            {
                kullanici.Istemci.Close();
            }

            bagliKullanicilar.Clear();

            KullaniciListesiDegisti?.Invoke("");

            MesajGeldi?.Invoke("Sunucu durduruldu.");
        }
    }
}
