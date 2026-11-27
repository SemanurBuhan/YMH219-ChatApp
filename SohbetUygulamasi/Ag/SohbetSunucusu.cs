using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using SohbetUygulamasi.Modeller;

namespace SohbetUygulamasi.Ag
{
    public class SohbetSunucusu
    {
        public const int EnUzunAd = 20;

        private TcpListener dinleyici;
        private readonly List<BagliIstemci> istemciler = new List<BagliIstemci>();

        public bool Calisiyor { get; private set; }
        public int Port { get; private set; }
        public int ToplamMesaj { get; private set; }

        public event Action<string> KayitOlustu;
        public event Action IstemcilerDegisti;

        public List<BagliIstemci> KatilanIstemciler()
        {
            return istemciler.Where(i => i.Katildi).ToList();
        }

        public void Baslat(int port)
        {
            dinleyici = new TcpListener(IPAddress.Any, port);
            dinleyici.Start();

            Calisiyor = true;
            Port = port;
            ToplamMesaj = 0;
            OlayKaydet("Sunucu " + port + " portunda başlatıldı, bağlantılar bekleniyor.");
            _ = BaglantilariBekleAsync();
        }

        public void Durdur()
        {
            if (!Calisiyor)
            {
                return;
            }

            Calisiyor = false;
            dinleyici.Stop();
            foreach (BagliIstemci istemci in istemciler.ToList())
            {
                istemci.Kapat();
            }
            istemciler.Clear();

            OlayKaydet("Sunucu durduruldu.");
            IstemcilerDegisti?.Invoke();
        }

        private async Task BaglantilariBekleAsync()
        {
            while (Calisiyor)
            {
                TcpClient tcp;
                try
                {
                    tcp = await dinleyici.AcceptTcpClientAsync();
                }
                catch (SocketException)
                {
                    break;
                }
                catch (ObjectDisposedException)
                {
                    break;
                }

                if (!Calisiyor)
                {
                    tcp.Close();
                    break;
                }

                BagliIstemci istemci = new BagliIstemci(tcp);
                istemciler.Add(istemci);
                OlayKaydet("Yeni bağlantı: " + istemci.Adres);
                _ = IstemciyiDinleAsync(istemci);
            }
        }

        private async Task IstemciyiDinleAsync(BagliIstemci istemci)
        {
            try
            {
                while (true)
                {
                    Mesaj mesaj = await istemci.MesajOkuAsync();
                    if (mesaj == null)
                    {
                        break;
                    }

                    bool devam = await MesajiIsleAsync(istemci, mesaj);
                    if (!devam)
                    {
                        break;
                    }
                }
            }
            catch (IOException)
            {
            }
            catch (ObjectDisposedException)
            {
            }

            await IstemciyiCikarAsync(istemci);
        }

        private async Task<bool> MesajiIsleAsync(BagliIstemci istemci, Mesaj mesaj)
        {
            if (!istemci.Katildi)
            {
                return await KatilmaIsteginiIsleAsync(istemci, mesaj);
            }

            if (string.IsNullOrWhiteSpace(mesaj.Metin))
            {
                return true;
            }

            switch (mesaj.Tur)
            {
                case MesajTuru.Genel:
                    Mesaj genel = new Mesaj(MesajTuru.Genel, istemci.KullaniciAdi, mesaj.Metin.Trim());
                    MesajiSay(istemci);
                    KayitOlustu?.Invoke(genel.ToString());
                    await HerkeseGonderAsync(genel);
                    break;
                case MesajTuru.Ozel:
                    await OzelMesajGonderAsync(istemci, mesaj);
                    break;
            }
            return true;
        }

        private async Task<bool> KatilmaIsteginiIsleAsync(BagliIstemci istemci, Mesaj mesaj)
        {
            if (mesaj.Tur != MesajTuru.Katilma)
            {
                return false;
            }

            string ad = (mesaj.Gonderen ?? "").Trim();
            string hata = AdiKontrolEt(ad);
            if (hata != null)
            {
                await GuvenliGonderAsync(istemci, new Mesaj(MesajTuru.Reddedildi, "Sunucu", hata));
                OlayKaydet(istemci.Adres + " reddedildi: " + hata);
                return false;
            }

            istemci.KullaniciAdi = ad;
            await GuvenliGonderAsync(istemci, new Mesaj(MesajTuru.Kabul, "Sunucu", "Sohbete hoş geldin " + ad + "!"));
            OlayKaydet(ad + " sohbete katıldı (" + istemci.Adres + ")");
            IstemcilerDegisti?.Invoke();

            await HerkeseGonderAsync(new Mesaj(MesajTuru.Sistem, "Sunucu", ad + " sohbete katıldı."));
            await KullaniciListesiniGonderAsync();
            return true;
        }

        private string AdiKontrolEt(string ad)
        {
            if (ad.Length == 0)
            {
                return "Kullanıcı adı boş olamaz.";
            }
            if (ad.Length > EnUzunAd)
            {
                return "Kullanıcı adı en fazla " + EnUzunAd + " karakter olabilir.";
            }
            if (ad.Equals("Sunucu", StringComparison.OrdinalIgnoreCase) || ad.Equals("Herkes", StringComparison.OrdinalIgnoreCase))
            {
                return "\"" + ad + "\" adı kullanılamaz.";
            }
            if (KatilanIstemciler().Any(i => i.KullaniciAdi.Equals(ad, StringComparison.OrdinalIgnoreCase)))
            {
                return "\"" + ad + "\" kullanıcı adı şu an kullanılıyor, başka bir ad seçin.";
            }
            return null;
        }

        private async Task OzelMesajGonderAsync(BagliIstemci gonderen, Mesaj gelen)
        {
            BagliIstemci alici = KatilanIstemciler().FirstOrDefault(i => i.KullaniciAdi == gelen.Alici);
            if (alici == null)
            {
                await GuvenliGonderAsync(gonderen, new Mesaj(MesajTuru.Sistem, "Sunucu", gelen.Alici + " çevrimiçi değil, özel mesaj gönderilemedi."));
                return;
            }

            Mesaj ozel = new Mesaj(MesajTuru.Ozel, gonderen.KullaniciAdi, gelen.Metin.Trim());
            ozel.Alici = alici.KullaniciAdi;
            MesajiSay(gonderen);
            KayitOlustu?.Invoke(ozel.ToString());

            await GuvenliGonderAsync(alici, ozel);
            if (alici != gonderen)
            {
                await GuvenliGonderAsync(gonderen, ozel);
            }
        }

        public async Task DuyuruGonderAsync(string metin)
        {
            Mesaj duyuru = new Mesaj(MesajTuru.Duyuru, "Sunucu", metin);
            KayitOlustu?.Invoke(duyuru.ToString());
            await HerkeseGonderAsync(duyuru);
        }

        private void MesajiSay(BagliIstemci istemci)
        {
            istemci.MesajSayisi++;
            ToplamMesaj++;
            IstemcilerDegisti?.Invoke();
        }

        private async Task HerkeseGonderAsync(Mesaj mesaj)
        {
            foreach (BagliIstemci istemci in KatilanIstemciler())
            {
                await GuvenliGonderAsync(istemci, mesaj);
            }
        }

        private async Task KullaniciListesiniGonderAsync()
        {
            Mesaj liste = new Mesaj(MesajTuru.KullaniciListesi, "Sunucu", "");
            liste.Kullanicilar = KatilanIstemciler().Select(i => i.KullaniciAdi).ToList();
            await HerkeseGonderAsync(liste);
        }

        private async Task GuvenliGonderAsync(BagliIstemci istemci, Mesaj mesaj)
        {
            try
            {
                await istemci.GonderAsync(mesaj);
            }
            catch (IOException)
            {
                istemci.Kapat();
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
            }
        }

        private async Task IstemciyiCikarAsync(BagliIstemci istemci)
        {
            istemci.Kapat();
            if (!istemciler.Remove(istemci))
            {
                return;
            }

            if (!istemci.Katildi)
            {
                OlayKaydet(istemci.Adres + " bağlantısı kapandı.");
                return;
            }

            OlayKaydet(istemci.KullaniciAdi + " sohbetten ayrıldı.");
            IstemcilerDegisti?.Invoke();
            await HerkeseGonderAsync(new Mesaj(MesajTuru.Sistem, "Sunucu", istemci.KullaniciAdi + " sohbetten ayrıldı."));
            await KullaniciListesiniGonderAsync();
        }

        private void OlayKaydet(string metin)
        {
            KayitOlustu?.Invoke("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + metin);
        }
    }
}
