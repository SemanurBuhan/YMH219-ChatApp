using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;

namespace SohbetUygulamasi
{
    public partial class BaslangicFormu : Form
    {
        private SunucuFormu sunucuFormu;
        private int acilanIstemciSayisi;

        public BaslangicFormu()
        {
            InitializeComponent();
            btnSunucu.Click += BtnSunucu_Click;
            btnIstemci.Click += BtnIstemci_Click;
            lblIpler.Text = IpAdresleriniGetir();
        }

        private void BtnSunucu_Click(object sender, EventArgs e)
        {
            if (sunucuFormu == null || sunucuFormu.IsDisposed)
            {
                sunucuFormu = new SunucuFormu();
                sunucuFormu.Show();
            }
            else
            {
                sunucuFormu.WindowState = FormWindowState.Normal;
                sunucuFormu.Activate();
            }
        }

        private void BtnIstemci_Click(object sender, EventArgs e)
        {
            IstemciFormu istemciFormu = new IstemciFormu();
            istemciFormu.StartPosition = FormStartPosition.Manual;
            int kayma = (acilanIstemciSayisi % 5) * 40;
            istemciFormu.Location = new System.Drawing.Point(Left + 40 + kayma, Top + 40 + kayma);
            acilanIstemciSayisi++;
            istemciFormu.Show();
        }

        private static string IpAdresleriniGetir()
        {
            List<string> adresler = new List<string>();
            try
            {
                foreach (IPAddress adres in Dns.GetHostAddresses(Dns.GetHostName()))
                {
                    if (adres.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(adres))
                    {
                        adresler.Add(adres.ToString());
                    }
                }
            }
            catch (SocketException)
            {
            }

            if (adresler.Count == 0)
            {
                return "Ağ bağlantısı bulunamadı. Aynı bilgisayarda denemek için 127.0.0.1 kullanın.";
            }
            return string.Join("   ", adresler) + "\nAynı bilgisayarda denemek için 127.0.0.1 yeterli.";
        }
    }
}
