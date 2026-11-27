using System;
using System.Net.Sockets;

namespace SohbetUygulamasi.Ag
{
    public class BagliIstemci : Baglanti
    {
        public string KullaniciAdi { get; set; }
        public DateTime BaglanmaZamani { get; }
        public int MesajSayisi { get; set; }

        public bool Katildi => KullaniciAdi != null;

        public BagliIstemci(TcpClient tcp) : base(tcp)
        {
            BaglanmaZamani = DateTime.Now;
        }
    }
}
