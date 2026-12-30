using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using KutuphaneOtomasyonu.Entities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace KutuphaneOtomasyonu.Business
{
    public class GeminiService
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private const string ModelName = "gemini-2.5-flash";

        private string GetApiKey()
        {
            // 1. Önce ortam değişkenine bak
            string envKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
            if (!string.IsNullOrWhiteSpace(envKey))
                return envKey.Trim();

            // 2. Yoksa uygulamanın yanındaki apikey.txt dosyasına bak (.gitignore'da olmalı)
            string keyPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "apikey.txt");
            if (File.Exists(keyPath))
            {
                string fileKey = File.ReadAllText(keyPath).Trim();
                if (!string.IsNullOrWhiteSpace(fileKey))
                    return fileKey;
            }

            throw new Exception("Gemini API anahtarı bulunamadı. Lütfen bin\\Debug klasörüne 'apikey.txt' dosyası oluşturup anahtarınızı yapıştırın.");
        }

        public async Task<string> SorAsync(string prompt)
        {
            string apiKey = GetApiKey();
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/{ModelName}:generateContent?key={apiKey}";

            var body = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[] { new { text = prompt } }
                    }
                }
            };

            string json = JsonConvert.SerializeObject(body);
            using (var content = new StringContent(json, Encoding.UTF8, "application/json"))
            {
                var response = await _httpClient.PostAsync(url, content);
                string responseText = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception($"Yapay zeka servisi hatası ({(int)response.StatusCode}): {responseText}");

                var parsed = JObject.Parse(responseText);
                string sonuc = parsed["candidates"]?[0]?["content"]?["parts"]?[0]?["text"]?.ToString();
                return string.IsNullOrWhiteSpace(sonuc) ? "Yanıt alınamadı." : sonuc.Trim();
            }
        }

        public Task<string> KitapOzetleAsync(string baslik, string yazar)
        {
            string prompt = $"'{baslik}' (Yazar: {yazar}) kitabı hakkında Türkçe olarak kısa, anlaşılır ve en fazla 5 cümlelik bir tanıtım özeti yaz.";
            return SorAsync(prompt);
        }

        public Task<string> KitapOnerAsync(string ilgiAlani, List<Kitap> mevcutKitaplar)
        {
            string katalog = mevcutKitaplar.Count == 0
                ? "Kütüphanede henüz kayıtlı kitap yok."
                : string.Join("\n", mevcutKitaplar.Select(k => $"- {k.Baslik} ({k.Yazar}) [Kategori: {k.KategoriAdi}]"));

            string prompt = $"Bir kütüphane asistanı gibi davran. Kullanıcının ilgi alanı: '{ilgiAlani}'.\n" +
                            $"Kütüphanedeki mevcut kitaplar:\n{katalog}\n\n" +
                            $"Öncelikle kütüphanedeki kitaplardan uygun olanları öner ve nedenini 1 cümleyle açıkla. Uygun kitap yoksa genel olarak 3 kitap öner. Türkçe yanıt ver.";

            return SorAsync(prompt);
        }
    }
}