using System.Text.Json;
using System.Text.Json.Serialization;
using SohbetUygulamasi.Modeller;

namespace SohbetUygulamasi.Ag
{
    public static class MesajCevirici
    {
        private static readonly JsonSerializerOptions ayarlar = new JsonSerializerOptions
        {
            Converters = { new JsonStringEnumConverter() }
        };

        public static string SatiraCevir(Mesaj mesaj)
        {
            return JsonSerializer.Serialize(mesaj, ayarlar);
        }

        public static Mesaj SatirdanOku(string satir)
        {
            try
            {
                return JsonSerializer.Deserialize<Mesaj>(satir, ayarlar);
            }
            catch (JsonException)
            {
                return null;
            }
        }
    }
}
