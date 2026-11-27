using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using SohbetUygulamasi.Ag;
using SohbetUygulamasi.Modeller;
using SohbetUygulamasi.Yardimcilar;

namespace SohbetUygulamasi
{
    public partial class IstemciFormu : Form
    {
        private static readonly Color SaatRengi = Color.FromArgb(140, 140, 140);
        private static readonly Color BenimRengim = Color.FromArgb(41, 98, 255);
        private static readonly Color DigerRengi = Color.FromArgb(39, 120, 70);
        private static readonly Color SistemRengi = Color.FromArgb(120, 120, 120);
        private static readonly Color OzelRengi = Color.FromArgb(142, 68, 173);
        private static readonly Color DuyuruRengi = Color.FromArgb(211, 84, 0);

        private readonly SohbetIstemcisi istemci = new SohbetIstemcisi();
        private readonly Font normalYazi;
        private readonly Font kalinYazi;
        private readonly Font egikYazi;
        private int mesajSayisi;

        public IstemciFormu()
        {
            InitializeComponent();
            cmbAlici.SelectedIndex = 0;
            normalYazi = new Font(rtbMesajlar.Font, FontStyle.Regular);
            kalinYazi = new Font(rtbMesajlar.Font, FontStyle.Bold);
            egikYazi = new Font(rtbMesajlar.Font, FontStyle.Italic);

            btnBaglan.Click += BtnBaglan_Click;
            btnKes.Click += BtnKes_Click;
            btnGonder.Click += BtnGonder_Click;
            txtMesaj.KeyDown += TxtMesaj_KeyDown;
            txtKullaniciAdi.KeyDown += TxtKullaniciAdi_KeyDown;
            btnEkranTemizle.Click += BtnEkranTemizle_Click;
            istemci.MesajGeldi += Istemci_MesajGeldi;
            istemci.BaglantiKoptu += Istemci_BaglantiKoptu;
            FormClosing += IstemciFormu_FormClosing;
            lstKullanicilar.DoubleClick += LstKullanicilar_DoubleClick;
            btnGecmisKaydet.Click += BtnGecmisKaydet_Click;
        }

        private async void BtnBaglan_Click(object sender, EventArgs e)
        {
            string sunucuAdresi = txtSunucu.Text.Trim();
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();

            if (sunucuAdresi.Length == 0)
            {
                MessageBox.Show("Sunucu adresini yazın. Aynı bilgisayarda deniyorsanız 127.0.0.1 yazabilirsiniz.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (kullaniciAdi.Length == 0)
            {
                MessageBox.Show("Bağlanmak için bir kullanıcı adı yazın.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtKullaniciAdi.Focus();
                return;
            }

            GirisleriKilitle(true);
            lblDurum.Text = "● Bağlanıyor...";
            lblDurum.ForeColor = Color.FromArgb(211, 84, 0);

            try
            {
                string hosGeldin = await istemci.BaglanAsync(sunucuAdresi, (int)nudPort.Value, kullaniciAdi);
                BaglantiDurumunuGoster();
                SistemYaz(hosGeldin);
                txtMesaj.Focus();
            }
            catch (InvalidOperationException ex)
            {
                BaglantiDurumunuGoster();
                MessageBox.Show("Sunucu bağlantıyı kabul etmedi:\n" + ex.Message, "Bağlantı Reddedildi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                BaglantiDurumunuGoster();
                MessageBox.Show("Sunucuya bağlanılamadı.\n\n" +
                    "- Sunucunun başlatıldığından emin olun.\n" +
                    "- IP adresi ve port numarasını kontrol edin.\n\n" +
                    "Ayrıntı: " + ex.Message, "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnKes_Click(object sender, EventArgs e)
        {
            istemci.BaglantiyiKes();
            BaglantiDurumunuGoster();
            SistemYaz("Sunucuyla bağlantınızı kestiniz.");
        }

        private async void BtnGonder_Click(object sender, EventArgs e)
        {
            string metin = txtMesaj.Text.Trim();
            if (metin.Length == 0 || !istemci.Bagli)
            {
                return;
            }

            Mesaj mesaj = new Mesaj(MesajTuru.Genel, istemci.KullaniciAdi, metin);
            if (cmbAlici.SelectedIndex > 0)
            {
                mesaj.Tur = MesajTuru.Ozel;
                mesaj.Alici = cmbAlici.SelectedItem.ToString();
            }

            try
            {
                await istemci.GonderAsync(mesaj);
                txtMesaj.Clear();
                txtMesaj.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mesaj gönderilemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtMesaj_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BtnGonder_Click(sender, e);
            }
        }

        private void TxtKullaniciAdi_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && btnBaglan.Enabled)
            {
                e.SuppressKeyPress = true;
                BtnBaglan_Click(sender, e);
            }
        }

        private void BtnEkranTemizle_Click(object sender, EventArgs e)
        {
            rtbMesajlar.Clear();
        }

        private void Istemci_MesajGeldi(Mesaj mesaj)
        {
            if (mesaj.Tur == MesajTuru.KullaniciListesi)
            {
                KullanicilariGoster(mesaj.Kullanicilar);
                return;
            }
            MesajYaz(mesaj);
        }

        private void Istemci_BaglantiKoptu(string neden)
        {
            BaglantiDurumunuGoster();
            SistemYaz("Bağlantı koptu: " + neden);
            MessageBox.Show(neden + "\n\nTekrar bağlanmak için Bağlan butonunu kullanabilirsiniz.", "Bağlantı Koptu",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BaglantiDurumunuGoster()
        {
            bool bagli = istemci.Bagli;
            GirisleriKilitle(bagli);
            btnKes.Enabled = bagli;
            txtMesaj.Enabled = bagli;
            btnGonder.Enabled = bagli;

            if (bagli)
            {
                lblDurum.Text = "● Bağlı: " + istemci.KullaniciAdi + " (" + txtSunucu.Text.Trim() + ":" + nudPort.Value + ")";
                lblDurum.ForeColor = Color.FromArgb(39, 174, 96);
                Text = "Sohbet İstemcisi - " + istemci.KullaniciAdi;
                lblBilgi.Text = "Bağlandı. Mesajınızı yazıp Enter'a basabilirsiniz.";
            }
            else
            {
                lblDurum.Text = "● Bağlı değil";
                lblDurum.ForeColor = Color.FromArgb(192, 57, 43);
                Text = "Sohbet İstemcisi";
                lblBilgi.Text = "Sunucuya bağlanmak için bilgileri girip Bağlan'a basın.";
                KullanicilariGoster(null);
            }
        }

        private void GirisleriKilitle(bool kilitli)
        {
            txtSunucu.Enabled = !kilitli;
            nudPort.Enabled = !kilitli;
            txtKullaniciAdi.Enabled = !kilitli;
            btnBaglan.Enabled = !kilitli;
        }

        private void KullanicilariGoster(List<string> kullanicilar)
        {
            lstKullanicilar.Items.Clear();
            string seciliAlici = cmbAlici.SelectedItem == null ? "Herkes" : cmbAlici.SelectedItem.ToString();
            cmbAlici.Items.Clear();
            cmbAlici.Items.Add("Herkes");

            if (kullanicilar != null)
            {
                foreach (string ad in kullanicilar)
                {
                    lstKullanicilar.Items.Add(ad == istemci.KullaniciAdi ? ad + " (sen)" : ad);
                    if (ad != istemci.KullaniciAdi)
                    {
                        cmbAlici.Items.Add(ad);
                    }
                }
            }

            int sira = cmbAlici.Items.IndexOf(seciliAlici);
            cmbAlici.SelectedIndex = sira >= 0 ? sira : 0;
        }

        private void MesajYaz(Mesaj mesaj)
        {
            ParcaEkle("[" + mesaj.SaatYazisi + "] ", SaatRengi, normalYazi);

            switch (mesaj.Tur)
            {
                case MesajTuru.Genel:
                    bool benim = mesaj.Gonderen == istemci.KullaniciAdi;
                    ParcaEkle(mesaj.Gonderen + ": ", benim ? BenimRengim : DigerRengi, kalinYazi);
                    ParcaEkle(mesaj.Metin + Environment.NewLine, Color.Black, normalYazi);
                    break;
                case MesajTuru.Ozel:
                    ParcaEkle("(Özel) " + mesaj.Gonderen + " -> " + mesaj.Alici + ": ", OzelRengi, kalinYazi);
                    ParcaEkle(mesaj.Metin + Environment.NewLine, OzelRengi, normalYazi);
                    break;
                case MesajTuru.Duyuru:
                    ParcaEkle("[Duyuru] " + mesaj.Metin + Environment.NewLine, DuyuruRengi, kalinYazi);
                    break;
                default:
                    ParcaEkle("* " + mesaj.Metin + Environment.NewLine, SistemRengi, egikYazi);
                    break;
            }

            if (mesaj.Tur != MesajTuru.Sistem)
            {
                mesajSayisi++;
                lblMesajSayisi.Text = "Mesaj: " + mesajSayisi;
            }
        }

        private void SistemYaz(string metin)
        {
            MesajYaz(new Mesaj(MesajTuru.Sistem, "", metin));
        }

        private void ParcaEkle(string metin, Color renk, Font yazi)
        {
            rtbMesajlar.SelectionStart = rtbMesajlar.TextLength;
            rtbMesajlar.SelectionLength = 0;
            rtbMesajlar.SelectionColor = renk;
            rtbMesajlar.SelectionFont = yazi;
            rtbMesajlar.AppendText(metin);
            rtbMesajlar.SelectionStart = rtbMesajlar.TextLength;
            rtbMesajlar.ScrollToCaret();
        }

        private void LstKullanicilar_DoubleClick(object sender, EventArgs e)
        {
            if (lstKullanicilar.SelectedItem == null)
            {
                return;
            }

            string ad = lstKullanicilar.SelectedItem.ToString();
            int sira = cmbAlici.Items.IndexOf(ad);
            if (sira > 0)
            {
                cmbAlici.SelectedIndex = sira;
                txtMesaj.Focus();
            }
        }

        private void BtnGecmisKaydet_Click(object sender, EventArgs e)
        {
            if (rtbMesajlar.TextLength == 0)
            {
                MessageBox.Show("Kaydedilecek mesaj yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string ad = istemci.KullaniciAdi ?? "istemci";
            dlgKaydet.FileName = "sohbet_" + ad + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
            if (dlgKaydet.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                DosyaKaydedici.TxtKaydet(dlgKaydet.FileName, "Sohbet Geçmişi - " + ad, rtbMesajlar.Lines);
                lblBilgi.Text = "Sohbet geçmişi kaydedildi: " + Path.GetFileName(dlgKaydet.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dosya kaydedilemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void IstemciFormu_FormClosing(object sender, FormClosingEventArgs e)
        {
            istemci.BaglantiyiKes();
            normalYazi.Dispose();
            kalinYazi.Dispose();
            egikYazi.Dispose();
        }
    }
}
