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

        // Aynı anda iki mesaj yazılırsa birbirine girmesin diye kilit
        private readonly SemaphoreSlim gondermeKilidi = new(1, 1);

        //Sunucudan mesaj geldiğinde çalışan
        public event Action<string> MesajAlindi;

        public event Action<string> BaglantiDurumuDegisti;
        public event Action<string> KullaniciListesiAlindi;




        // Sunucuya bağlandık, giriş bilgisini yolladık ve dinlemeye başlar
        public async Task BaglanAsync(string ipAdresi, int port,string kullaniciAdi, string oda)
        {
            try
            {
                istemci = new TcpClient();

                await istemci.ConnectAsync(ipAdresi, port);

                NetworkStream akis = istemci.GetStream();

                okuyucu = new StreamReader(akis, Encoding.UTF8);

                yazici = new StreamWriter(akis, new UTF8Encoding(false))
                {
                    AutoFlush = true,
                    NewLine = "\n"
                };

                iptalKaynak = new CancellationTokenSource();

                await SatirGonderAsync("GIRIS|" + kullaniciAdi + "|" + oda);

                BaglantiDurumuDegisti?.Invoke("Sunucuya bağlanıldı.");

                _ = MesajlariDinleAsync(iptalKaynak.Token);

                await SatirGonderAsync("KULLANICILAR");
            }
            catch
            {
                BaglantiyiKes();
                throw;
            }
        }

        // Sunucudan gelen satırları sürekli okuyoruz
        // başındaki komuta göre olayı tetikle
        private async Task MesajlariDinleAsync(CancellationToken belirteci)
        {
            try
            {
                while (!belirteci.IsCancellationRequested)
                {
                    string mesaj = await okuyucu.ReadLineAsync(belirteci);

                    if (mesaj == null) break;

                    if (mesaj.StartsWith("KULLANICILAR|"))
                    {
                        KullaniciListesiAlindi?.Invoke(mesaj.Substring(13));
                    }
                    else if (mesaj.StartsWith("HATA|"))
                    {
                        MesajAlindi?.Invoke("[HATA] " + mesaj.Substring(5));
                    }
                    else if (mesaj.StartsWith("ODA_OK|"))
                    {
                        MesajAlindi?.Invoke("[SİSTEM] " +mesaj.Substring(7) +" odasına katıldınız.");
                    }
                    else
                    {
                        MesajAlindi?.Invoke(mesaj);
                    }
                }
            }
            catch (OperationCanceledException)
            { //Bağlantı kullanıcı tarafından kesilirse
            }
            catch (IOException)
            { //Sunucu bağlantısı kesilmiş ise
            }
            catch (ObjectDisposedException)
            { //Bağlantı kapatılmış ise
            }
            finally
            {
                // Kullanıcı kendi isteğiyle kesmediyse sunucu koptu demektir
                if (!belirteci.IsCancellationRequested)
                {
                    BaglantiDurumuDegisti?.Invoke("Sunucu bağlantısı kesildi.");

                    BaglantiyiKes();
                }
            }
        }


        // Sunucuya satır yazan ortak metod, diğer gönderme metodlarında bunu kullandık
        private async Task SatirGonderAsync(string mesaj)
        {
            await gondermeKilidi.WaitAsync();

            try
            {
                if (yazici == null) throw new InvalidOperationException("Bağlantı bulunamadı.");

                await yazici.WriteLineAsync(mesaj);
            }
            finally
            {
                gondermeKilidi.Release();
            }
        }


        
        public Task MesajGonderAsync(string mesaj)
        {
            return SatirGonderAsync("MESAJ|" + mesaj);
        }

        // Belirli bir kullanıcıya özel mesaj gönderme
        public Task OzelMesajGonderAsync(
            string alici, string mesaj)
        {
            return SatirGonderAsync("OZEL|" + alici + "|" + mesaj);
        }

        // Sunucudan oda değiştirmesini ister
        public Task OdayaKatilAsync(string oda)
        {
            return SatirGonderAsync("ODA|" + oda);
        }


        // Bağlantıyı kapatır ve kullanılan her şeyi temizler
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
            catch (Exception hata)
            {
                MesajAlindi?.Invoke(hata.Message);
            }
        }
    }
}