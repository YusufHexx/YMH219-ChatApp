using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ChatIstemci
{
    internal class IstemciYonetici
    {
        private TcpClient istemci;
        private StreamReader okuyucu;
        private StreamWriter yazici;

        private CancellationTokenSource iptalKaynak;

        private readonly SemaphoreSlim gondermeKilidi = new SemaphoreSlim(1, 1);

        //Sunucudan mesaj geldiğinde çalışan
        public event Action<string> MesajAlindi;

        //Bağlantı durumu değişirse çalışan
        public event Action<string> BaglantiDurumuDegisti;

        public bool BagliMi => istemci != null && istemci.Connected;

        //Sunucuya bağlanıyoruz
        public async Task BaglanAsync(string ipAdresi, int port, string kullaniciAdi)
        {
            if (string.IsNullOrWhiteSpace(ipAdresi)) throw new ArgumentException("IP adresi boş olamaz!");

            if (string.IsNullOrWhiteSpace(kullaniciAdi)) throw new ArgumentException("Kullanıcı adı boş olamaz!");

            try
            {
                istemci = new TcpClient();
                await istemci.ConnectAsync(ipAdresi, port);
                NetworkStream agAkisi = istemci.GetStream();

                okuyucu = new StreamReader(agAkisi, new UTF8Encoding(false));

                yazici = new StreamWriter(agAkisi, new UTF8Encoding(false))
                {
                    AutoFlush = true,
                    NewLine = "\n"
                };

                iptalKaynak = new CancellationTokenSource();

                //Kullanıcı adını sunucuya gönderiyoruz
                await yazici.WriteLineAsync("GIRIS|" + kullaniciAdi);

                BaglantiDurumuDegisti?.Invoke("Sunucuya bağlanıldı.");

                //Mesajları arka planda dinliyoruz
                _ = MesajlariDinleAsync(iptalKaynak.Token);
            }
            catch
            {
                BaglantiyiKes();
                throw;
            }
        }

        //Sunucudan gelen mesajları dinleme
        private async Task MesajlariDinleAsync(CancellationToken iptalBelirteci)
        {
            try
            {
                while (!iptalBelirteci.IsCancellationRequested)
                {
                    string mesaj = await okuyucu.ReadLineAsync(iptalBelirteci);

                    if (mesaj == null) break;

                    MesajAlindi?.Invoke(mesaj);
                }
            }
            catch (OperationCanceledException)
            {
                //Bağlantı kullanıcı tarafından kesilirse
            }
            catch (IOException)
            {
                //Sunucu bağlantısı kesilmiş ise
            }
            catch (ObjectDisposedException)
            {
                //Bağlantı kapatılmış ise
            }
            finally
            {
                if (!iptalBelirteci.IsCancellationRequested)
                {
                    BaglantiDurumuDegisti?.Invoke("Sunucu bağlantısı kesildi.");

                    BaglantiyiKes();
                }
            }
        }

        //Sunucuya mesaj gönderme
        public async Task MesajGonderAsync(string mesaj)
        {
            if (!BagliMi || yazici == null)
            {
                throw new InvalidOperationException("Sunucuya bağlı değilsiniz!");
            }

            if (string.IsNullOrWhiteSpace(mesaj)) return;

            await gondermeKilidi.WaitAsync();

            try
            {
                await yazici.WriteLineAsync("MESAJ|" + mesaj);
            }
            finally
            {
                gondermeKilidi.Release();
            }
        }

        //Bağlantıyı bitir
        public void BaglantiyiKes()
        {
            try
            {
                iptalKaynak?.Cancel();

                istemci?.Close();

                okuyucu?.Dispose();
                yazici?.Dispose();

                iptalKaynak?.Dispose();

                istemci = null;
                okuyucu = null;
                yazici = null;
                iptalKaynak = null;
            }
            catch(Exception hata)
            {
                MesajAlindi?.Invoke("Bağlantı kesme hatası: " + hata.Message);
            }
        }
    }
}
