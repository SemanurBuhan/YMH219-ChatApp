using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SohbetUygulamasi.Modeller;

namespace SohbetUygulamasi.Ag
{
    public class Baglanti : IDisposable
    {
        private readonly TcpClient tcp;
        private readonly StreamReader okuyucu;
        private readonly StreamWriter yazici;
        private readonly SemaphoreSlim yazmaKilidi = new SemaphoreSlim(1, 1);

        public string Adres { get; }

        public Baglanti(TcpClient tcp)
        {
            this.tcp = tcp;
            Adres = tcp.Client.RemoteEndPoint.ToString();

            NetworkStream akis = tcp.GetStream();
            UTF8Encoding kodlama = new UTF8Encoding(false);
            okuyucu = new StreamReader(akis, kodlama);
            yazici = new StreamWriter(akis, kodlama);
            yazici.AutoFlush = true;
        }

        public async Task<Mesaj> MesajOkuAsync()
        {
            while (true)
            {
                string satir = await okuyucu.ReadLineAsync();
                if (satir == null)
                {
                    return null;
                }

                Mesaj mesaj = MesajCevirici.SatirdanOku(satir);
                if (mesaj != null)
                {
                    return mesaj;
                }
            }
        }

        public async Task GonderAsync(Mesaj mesaj)
        {
            string satir = MesajCevirici.SatiraCevir(mesaj);
            await yazmaKilidi.WaitAsync();
            try
            {
                await yazici.WriteLineAsync(satir);
            }
            finally
            {
                yazmaKilidi.Release();
            }
        }

        public void Kapat()
        {
            tcp.Close();
        }

        public void Dispose()
        {
            Kapat();
        }
    }
}
