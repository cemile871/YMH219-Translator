using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Net;
using System.Threading.Tasks;

namespace YMH219_Translator
{
    public class CeviriServisi
    {
        private static readonly HttpClient client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(20)
        };

        public async Task<string> CevirAsync(
            string metin, string kaynakDil, string hedefDil)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new ArgumentException("Lütfen bir metin giriniz.");

            if (kaynakDil == hedefDil)
                throw new ArgumentException("Kaynak ve hedef dil farklı olmalıdır.");

            if (Encoding.UTF8.GetByteCount(metin) > 500)
                throw new ArgumentException("Metin 500 baytı geçmemelidir.");

            string url = "https://api.mymemory.translated.net/get?q="
                + Uri.EscapeDataString(metin)
                + "&langpair=" + kaynakDil + "%7C" + hedefDil;

            using HttpResponseMessage cevap = await client.GetAsync(url);

            cevap.EnsureSuccessStatusCode();

            string json = await cevap.Content.ReadAsStringAsync();

            using JsonDocument belge = JsonDocument.Parse(json);

            JsonElement kok = belge.RootElement;

            if (kok.GetProperty("responseStatus").ToString() != "200")
            {
                throw new InvalidOperationException(
                    "Çeviri servisi şu anda isteği tamamlayamadı.");
            }

            string sonuc = kok.GetProperty("responseData")
                .GetProperty("translatedText").GetString() ?? "";

            return WebUtility.HtmlDecode(sonuc);
        }
    }
}