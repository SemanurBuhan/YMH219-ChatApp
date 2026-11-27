using System;
using System.Collections.Generic;
using System.IO;
using System.Drawing;
using System.Net.Sockets;
using System.Windows.Forms;
using SohbetUygulamasi.Ag;
using SohbetUygulamasi.Yardimcilar;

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
            btnDuyuru.Click += BtnDuyuru_Click;
            txtDuyuru.KeyDown += TxtDuyuru_KeyDown;
            btnKayitKaydet.Click += BtnKayitKaydet_Click;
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
            btnDuyuru.Enabled = calisiyor;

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

        private async void BtnDuyuru_Click(object sender, EventArgs e)
        {
            string metin = txtDuyuru.Text.Trim();
            if (metin.Length == 0)
            {
                return;
            }
            if (sunucu.KatilanIstemciler().Count == 0)
            {
                MessageBox.Show("Şu an bağlı istemci yok, duyuru gönderilecek kimse bulunamadı.", "Duyuru",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            txtDuyuru.Clear();
            await sunucu.DuyuruGonderAsync(metin);
        }

        private void TxtDuyuru_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BtnDuyuru_Click(sender, e);
            }
        }

        private void BtnKayitKaydet_Click(object sender, EventArgs e)
        {
            if (lstKayitlar.Items.Count == 0)
            {
                MessageBox.Show("Kaydedilecek kayıt yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            dlgKaydet.FileName = "sunucu_kayitlari_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
            if (dlgKaydet.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            List<string> satirlar = new List<string>();
            foreach (object kayit in lstKayitlar.Items)
            {
                satirlar.Add(kayit.ToString());
            }

            try
            {
                DosyaKaydedici.TxtKaydet(dlgKaydet.FileName, "Sohbet Sunucusu Kayıtları", satirlar);
                lblBilgi.Text = "Kayıtlar kaydedildi: " + Path.GetFileName(dlgKaydet.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dosya kaydedilemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SunucuFormu_FormClosing(object sender, FormClosingEventArgs e)
        {
            sunucu.Durdur();
        }
    }
}
