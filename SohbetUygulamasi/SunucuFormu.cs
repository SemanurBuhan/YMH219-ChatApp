using System;
using System.Drawing;
using System.Net.Sockets;
using System.Windows.Forms;
using SohbetUygulamasi.Ag;

namespace SohbetUygulamasi
{
    public partial class SunucuFormu : Form
    {
        private readonly SohbetSunucusu sunucu = new SohbetSunucusu();

        public SunucuFormu()
        {
            InitializeComponent();
            btnBaslat.Click += BtnBaslat_Click;
            btnDurdur.Click += BtnDurdur_Click;
            btnKayitTemizle.Click += BtnKayitTemizle_Click;
            sunucu.KayitOlustu += Sunucu_KayitOlustu;
            sunucu.IstemcilerDegisti += Sunucu_IstemcilerDegisti;
            FormClosing += SunucuFormu_FormClosing;
            DurumuGuncelle();
        }

        private void BtnBaslat_Click(object sender, EventArgs e)
        {
            try
            {
                sunucu.Baslat((int)nudPort.Value);
            }
            catch (SocketException ex)
            {
                MessageBox.Show("Sunucu başlatılamadı. " + nudPort.Value + " portu başka bir program tarafından kullanılıyor olabilir.\n\nAyrıntı: " + ex.Message,
                    "Sunucu Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            DurumuGuncelle();
        }

        private void BtnDurdur_Click(object sender, EventArgs e)
        {
            sunucu.Durdur();
            DurumuGuncelle();
        }

        private void BtnKayitTemizle_Click(object sender, EventArgs e)
        {
            lstKayitlar.Items.Clear();
        }

        private void DurumuGuncelle()
        {
            bool calisiyor = sunucu.Calisiyor;
            btnBaslat.Enabled = !calisiyor;
            btnDurdur.Enabled = calisiyor;
            nudPort.Enabled = !calisiyor;

            if (calisiyor)
            {
                lblDurum.Text = "● Çalışıyor (port " + sunucu.Port + ")";
                lblDurum.ForeColor = Color.FromArgb(39, 174, 96);
                lblBilgi.Text = "Sunucu açık. İstemciler bu bilgisayarın IP adresi ve " + sunucu.Port + " portu ile bağlanabilir.";
            }
            else
            {
                lblDurum.Text = "● Kapalı";
                lblDurum.ForeColor = Color.FromArgb(192, 57, 43);
                lblBilgi.Text = "Sunucu kapalı";
            }
            Sunucu_IstemcilerDegisti();
        }

        private void Sunucu_KayitOlustu(string kayit)
        {
            lstKayitlar.Items.Add(kayit);
            lstKayitlar.TopIndex = lstKayitlar.Items.Count - 1;
            lblToplamMesaj.Text = "Mesaj: " + sunucu.ToplamMesaj;
        }

        private void Sunucu_IstemcilerDegisti()
        {
            lvIstemciler.BeginUpdate();
            lvIstemciler.Items.Clear();
            foreach (BagliIstemci istemci in sunucu.KatilanIstemciler())
            {
                ListViewItem satir = new ListViewItem(istemci.KullaniciAdi);
                satir.SubItems.Add(istemci.Adres);
                satir.SubItems.Add(istemci.BaglanmaZamani.ToString("HH:mm:ss"));
                satir.SubItems.Add(istemci.MesajSayisi.ToString());
                lvIstemciler.Items.Add(satir);
            }
            lvIstemciler.EndUpdate();

            lblIstemciSayisi.Text = "İstemci: " + lvIstemciler.Items.Count;
            lblToplamMesaj.Text = "Mesaj: " + sunucu.ToplamMesaj;
        }

        private void SunucuFormu_FormClosing(object sender, FormClosingEventArgs e)
        {
            sunucu.Durdur();
        }
    }
}
