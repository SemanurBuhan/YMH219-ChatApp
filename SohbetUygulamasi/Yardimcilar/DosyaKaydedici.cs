using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SohbetUygulamasi.Yardimcilar
{
    public static class DosyaKaydedici
    {
        public static void TxtKaydet(string dosyaYolu, string baslik, IEnumerable<string> satirlar)
        {
            using (StreamWriter yazici = new StreamWriter(dosyaYolu, false, Encoding.UTF8))
            {
                yazici.WriteLine(baslik);
                yazici.WriteLine("Kaydedilme zamanı: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
                yazici.WriteLine(new string('-', 50));
                foreach (string satir in satirlar)
                {
                    yazici.WriteLine(satir);
                }
            }
        }
    }
}
