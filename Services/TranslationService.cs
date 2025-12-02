using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ÇokluDilÇeviriUygulaması.Models;

namespace ÇokluDilÇeviriUygulaması.Services
{
    public class TranslationService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _provider;

        public TranslationService()
        {
            _httpClient = new HttpClient();
            _apiKey = ConfigurationManager.AppSettings["TranslationApiKey"] ?? "";
            _provider = ConfigurationManager.AppSettings["TranslationProvider"] ?? "Demo";
        }

        public async Task<Dictionary<string, TranslationResult>> TranslateToMultipleLanguagesAsync(
            string text, 
            string sourceLanguage, 
            List<string> targetLanguages)
        {
            var results = new Dictionary<string, TranslationResult>();

            if (string.IsNullOrWhiteSpace(text))
            {
                foreach (var lang in targetLanguages)
                {
                    results[lang] = new TranslationResult
                    {
                        IsSuccess = false,
                        ErrorMessage = "Çevrilecek metin boş olamaz."
                    };
                }
                return results;
            }

            var tasks = targetLanguages.Select(async lang =>
            {
                try
                {
                    var result = await TranslateAsync(text, sourceLanguage, lang);
                    return new { Language = lang, Result = result };
                }
                catch (Exception ex)
                {
                    return new { Language = lang, Result = new TranslationResult
                    {
                        IsSuccess = false,
                        ErrorMessage = $"Hata: {ex.Message}"
                    }};
                }
            });

            var completedTasks = await Task.WhenAll(tasks);
            
            foreach (var task in completedTasks)
            {
                results[task.Language] = task.Result;
            }

            return results;
        }

        public async Task<TranslationResult> TranslateAsync(string text, string sourceLanguage, string targetLanguage)
        {
            if (sourceLanguage == targetLanguage)
            {
                return new TranslationResult(text, sourceLanguage, targetLanguage);
            }

            switch (_provider.ToLower())
            {
                case "google":
                    return await TranslateWithGoogleAsync(text, sourceLanguage, targetLanguage);
                case "microsoft":
                    return await TranslateWithMicrosoftAsync(text, sourceLanguage, targetLanguage);
                case "demo":
                default:
                    return TranslateDemo(text, sourceLanguage, targetLanguage);
            }
        }

        private TranslationResult TranslateDemo(string text, string sourceLanguage, string targetLanguage)
        {
            var demoTranslations = new Dictionary<string, Dictionary<string, string>>
            {
                ["en"] = new Dictionary<string, string>
                {
                    ["tr"] = $"[DEMO ÇEVİRİ - İngilizce → Türkçe] {text}",
                    ["de"] = $"[DEMO ÜBERSETZUNG - Englisch → Deutsch] {text}",
                    ["fr"] = $"[TRADUCTION DEMO - Anglais → Français] {text}",
                    ["es"] = $"[TRADUCCIÓN DEMO - Inglés → Español] {text}"
                },
                ["tr"] = new Dictionary<string, string>
                {
                    ["en"] = $"[DEMO TRANSLATION - Turkish → English] {text}",
                    ["de"] = $"[DEMO ÜBERSETZUNG - Türkisch → Deutsch] {text}",
                    ["fr"] = $"[TRADUCTION DEMO - Turc → Français] {text}",
                    ["es"] = $"[TRADUCCIÓN DEMO - Turco → Español] {text}"
                }
            };

            if (demoTranslations.ContainsKey(sourceLanguage) && 
                demoTranslations[sourceLanguage].ContainsKey(targetLanguage))
            {
                return new TranslationResult(
                    demoTranslations[sourceLanguage][targetLanguage],
                    sourceLanguage,
                    targetLanguage
                );
            }

            return new TranslationResult(
                $"[DEMO - {sourceLanguage.ToUpper()} → {targetLanguage.ToUpper()}] {text}",
                sourceLanguage,
                targetLanguage
            );
        }

        private async Task<TranslationResult> TranslateWithGoogleAsync(string text, string sourceLanguage, string targetLanguage)
        {
            if (string.IsNullOrEmpty(_apiKey))
            {
                return new TranslationResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Google Translate API anahtarı bulunamadı. App.config dosyasına ekleyin."
                };
            }

            try
            {
                var url = $"https://translation.googleapis.com/language/translate/v2?key={_apiKey}";
                var escapedText = text.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r");
                var content = new StringContent(
                    $"{{\"q\":\"{escapedText}\",\"source\":\"{sourceLanguage}\",\"target\":\"{targetLanguage}\"}}",
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await _httpClient.PostAsync(url, content);
                var responseText = await response.Content.ReadAsStringAsync();

                return new TranslationResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Google Translate API entegrasyonu tamamlanmadı. Demo modunu kullanın."
                };
            }
            catch (Exception ex)
            {
                return new TranslationResult
                {
                    IsSuccess = false,
                    ErrorMessage = $"Google Translate hatası: {ex.Message}"
                };
            }
        }

        private async Task<TranslationResult> TranslateWithMicrosoftAsync(string text, string sourceLanguage, string targetLanguage)
        {
            if (string.IsNullOrEmpty(_apiKey))
            {
                return new TranslationResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Microsoft Translator API anahtarı bulunamadı. App.config dosyasına ekleyin."
                };
            }

            try
            {
                return new TranslationResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Microsoft Translator API entegrasyonu tamamlanmadı. Demo modunu kullanın."
                };
            }
            catch (Exception ex)
            {
                return new TranslationResult
                {
                    IsSuccess = false,
                    ErrorMessage = $"Microsoft Translator hatası: {ex.Message}"
                };
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}
