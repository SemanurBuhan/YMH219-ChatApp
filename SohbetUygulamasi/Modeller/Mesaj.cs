using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SohbetUygulamasi.Modeller
{
    public class Mesaj
    {
        public MesajTuru Tur { get; set; }
        public string Gonderen { get; set; }
        public string Metin { get; set; }
        public DateTime Zaman { get; set; }
        public List<string> Kullanicilar { get; set; }

        public Mesaj()
        {
            Zaman = DateTime.Now;
        }

        public Mesaj(MesajTuru tur, string gonderen, string metin)
        {
            Tur = tur;
            Gonderen = gonderen;
            Metin = metin;
            Zaman = DateTime.Now;
        }

        [JsonIgnore]
        public string SaatYazisi => Zaman.ToString("HH:mm:ss");

        public override string ToString()
        {
            switch (Tur)
            {
                case MesajTuru.Genel:
                    return "[" + SaatYazisi + "] " + Gonderen + ": " + Metin;
                default:
                    return "[" + SaatYazisi + "] * " + Metin;
            }
        }
    }
}
