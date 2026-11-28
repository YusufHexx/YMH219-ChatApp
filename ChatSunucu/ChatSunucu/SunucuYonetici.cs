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
        private TcpListener sunucu;
        private CancellationTokenSource iptalKaynak;

        private ConcurrentDictionary<TcpClient, string> bagliKullanicilar = new ConcurrentDictionary<TcpClient, string>();

        public event Action<string> MesajGeldi;
        public event Action<string> KullaniciListesiDegisti;

        //Sunucuyu başlatıyoruz
        public Task BaslatAsync(int port)
        {
            try
            {
                iptalKaynak = new CancellationTokenSource();

                sunucu = new TcpListener(IPAddress.Any, port);
                sunucu.Start();

                MesajGeldi?.Invoke("Sunucu başlatıldı. Port: " + port);

                _ = IstemcileriKabulEtAsync(iptalKaynak.Token);

                return Task.CompletedTask;
            }
            catch (Exception hata)
            {
                MesajGeldi?.Invoke("Sunucu hatası: " + hata.Message);
                throw;
            }
        }

        //Yeni istemcileri kabul etme
        private async Task IstemcileriKabulEtAsync(CancellationToken iptalBelirteci)
        {
            try
            {
                while (!iptalBelirteci.IsCancellationRequested)
                {
                    TcpClient istemci = await sunucu.AcceptTcpClientAsync(iptalBelirteci);

                    _ = IstemciyiYonetAsync(istemci, iptalBelirteci);
                }
            }
            catch (OperationCanceledException)
            {
                //Sunucu normal durdurulursa burası çalışır
            }
            catch (ObjectDisposedException)
            {
                // Sunucuyu kendimiz kapatırsak oluşur
            }
            catch (Exception hata)
            {
                MesajGeldi?.Invoke("Bağlantı kabul hatası: " + hata.Message);
            }
        }

        //Alttaki metod da istemcinin bağlantısını yönetiyoruz 
        private async Task IstemciyiYonetAsync(TcpClient istemci, CancellationToken iptalBelirteci)
        {
            string kullaniciAdi = "Bilinmeyen";

            try
            {
                using(istemci)
                using(NetworkStream agAkisi = istemci.GetStream())
                using(StreamReader okuyucu = new StreamReader(agAkisi, Encoding.UTF8))
                {
                    //Gelen ilk mesaj kullanıcı adını içerecek
                    string ilkMesaj = await okuyucu.ReadLineAsync(iptalBelirteci);

                    if(string.IsNullOrWhiteSpace(ilkMesaj) || !ilkMesaj.StartsWith("GIRIS|"))
                    {
                        return;
                    }

                    kullaniciAdi = ilkMesaj.Substring(6);

                    if (string.IsNullOrWhiteSpace(kullaniciAdi)) return;

                    bagliKullanicilar.TryAdd(istemci, kullaniciAdi);

                    KullaniciListesiniGuncelle();

                    await MesajlariDagitAsync("[SİSTEM]" + kullaniciAdi + " sohbete katıldı.");

                    //İstemciden gelen mesajları okur
                    while (!iptalBelirteci.IsCancellationRequested)
                    {
                        string gelenMesaj = await okuyucu.ReadLineAsync(iptalBelirteci);

                        if (gelenMesaj == null) break;

                        if (gelenMesaj.StartsWith("MESAJJ|"))
                        {
                            string icerik = gelenMesaj.Substring(6);

                            if (!string.IsNullOrWhiteSpace(icerik))
                            {
                                string zaman = DateTime.Now.ToString("HH:mm:ss");

                                string mesaj = "[" + zaman + "]" + kullaniciAdi + ": " + icerik;

                                await MesajlariDagitAsync(mesaj);
                            }
                        }
                    }
                }
            }
            catch (OperationCanceledException)
            {
                //Bağlantı iptal edildi
            }
            catch (IOException)
            {
                //İstemci bağlantısı kesilirse
            }
            catch (Exception hata)
            {
                MesajGeldi?.Invoke("İstemci hatası: " + hata.Message); ;
            }
            finally
            {
                bagliKullanicilar.TryRemove(istemci, out _);

                KullaniciListesiniGuncelle();

                MesajGeldi?.Invoke(kullaniciAdi + " bağlantıyı kesti.");

                await MesajlariDagitAsync("[SİSTEM] " + kullaniciAdi + " sohbetten ayrıldı.");
            }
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
            try
            {
                iptalKaynak?.Cancel();
                sunucu?.Stop();

                foreach(var kullanici in bagliKullanicilar)
                {
                    kullanici.Key.Close();
                }
                bagliKullanicilar.Clear();

                KullaniciListesiniGuncelle();
                MesajGeldi?.Invoke("Sunucu durduruldu.");
            }
            catch (Exception hata)
            {
                MesajGeldi?.Invoke("Durdurma hatası: " + hata.Message);
            }
        }
    }
}
