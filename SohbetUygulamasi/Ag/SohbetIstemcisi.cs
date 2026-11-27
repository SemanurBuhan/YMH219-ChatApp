using System;
using System.IO;
using System.Net.Sockets;
using System.Threading.Tasks;
using SohbetUygulamasi.Modeller;

namespace SohbetUygulamasi.Ag
{
    public class SohbetIstemcisi
    {
        private Baglanti baglanti;

        public bool Bagli { get; private set; }
        public string KullaniciAdi { get; private set; }

        public event Action<Mesaj> MesajGeldi;
        public event Action<string> BaglantiKoptu;

        public async Task<string> BaglanAsync(string sunucu, int port, string kullaniciAdi)
        {
            TcpClient tcp = new TcpClient();
            try
            {
                Task baglanma = tcp.ConnectAsync(sunucu, port);
                Task biten = await Task.WhenAny(baglanma, Task.Delay(5000));
                if (biten != baglanma)
                {
                    throw new TimeoutException("Sunucu 5 saniye içinde cevap vermedi.");
                }
                await baglanma;

                Baglanti yeniBaglanti = new Baglanti(tcp);
                await yeniBaglanti.GonderAsync(new Mesaj(MesajTuru.Katilma, kullaniciAdi, ""));

                Mesaj cevap = await yeniBaglanti.MesajOkuAsync();
                if (cevap == null)
                {
                    throw new IOException("Sunucu bağlantıyı kapattı.");
                }
                if (cevap.Tur == MesajTuru.Reddedildi)
                {
                    throw new InvalidOperationException(cevap.Metin);
                }

                baglanti = yeniBaglanti;
                KullaniciAdi = kullaniciAdi;
                Bagli = true;
                _ = DinleAsync(yeniBaglanti);
                return cevap.Metin;
            }
            catch
            {
                tcp.Close();
                throw;
            }
        }

        private async Task DinleAsync(Baglanti aktifBaglanti)
        {
            string neden = "Sunucu bağlantıyı kapattı.";
            try
            {
                while (true)
                {
                    Mesaj mesaj = await aktifBaglanti.MesajOkuAsync();
                    if (mesaj == null)
                    {
                        break;
                    }
                    MesajGeldi?.Invoke(mesaj);
                }
            }
            catch (IOException)
            {
                neden = "Sunucuyla bağlantı koptu.";
            }
            catch (ObjectDisposedException)
            {
            }

            if (Bagli && aktifBaglanti == baglanti)
            {
                Bagli = false;
                aktifBaglanti.Kapat();
                BaglantiKoptu?.Invoke(neden);
            }
        }

        public async Task GonderAsync(Mesaj mesaj)
        {
            if (!Bagli)
            {
                throw new InvalidOperationException("Sunucuya bağlı değilsiniz.");
            }
            await baglanti.GonderAsync(mesaj);
        }

        public void BaglantiyiKes()
        {
            if (!Bagli)
            {
                return;
            }
            Bagli = false;
            baglanti.Kapat();
        }
    }
}
