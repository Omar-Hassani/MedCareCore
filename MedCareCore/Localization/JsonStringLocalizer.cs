using System.Collections.Concurrent;
using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.Localization;

namespace MedCareCore.Localization
{
    /// <summary>
    /// مُترجم بسيط يعتمد على ملفات JSON داخل مجلد Resources (مثل ar.json).
    /// المفتاح هو النص الإنجليزي نفسه، فإذا لم توجد ترجمة يظهر النص الإنجليزي تلقائياً.
    /// </summary>
    public class JsonStringLocalizer : IStringLocalizer
    {
        private static readonly ConcurrentDictionary<string, Dictionary<string, string>> Languages = new();

        public static void Load(string folder)
        {
            if (!Directory.Exists(folder)) return;
            foreach (var file in Directory.GetFiles(folder, "*.json"))
            {
                var lang = Path.GetFileNameWithoutExtension(file).ToLowerInvariant();
                var json = File.ReadAllText(file);
                var map = JsonSerializer.Deserialize<Dictionary<string, string>>(json,
                    new JsonSerializerOptions { ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true })
                    ?? new Dictionary<string, string>();
                Languages[lang] = map;
            }
        }

        /// <summary>ترجمة نص حسب لغة الواجهة الحالية</summary>
        public static string Translate(string key)
        {
            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            if (Languages.TryGetValue(lang, out var map) && map.TryGetValue(key, out var value) && !string.IsNullOrEmpty(value))
                return value;
            return key;
        }

        private static bool Exists(string key)
        {
            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            return lang == "en" || (Languages.TryGetValue(lang, out var map) && map.ContainsKey(key));
        }

        public LocalizedString this[string name] => new(name, Translate(name), resourceNotFound: !Exists(name));

        public LocalizedString this[string name, params object[] arguments] =>
            new(name, string.Format(CultureInfo.CurrentCulture, Translate(name), arguments), resourceNotFound: !Exists(name));

        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures)
        {
            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            if (!Languages.TryGetValue(lang, out var map)) yield break;
            foreach (var kv in map) yield return new LocalizedString(kv.Key, kv.Value);
        }
    }

    public class JsonStringLocalizerFactory : IStringLocalizerFactory
    {
        private readonly JsonStringLocalizer _localizer = new();

        public JsonStringLocalizerFactory(IWebHostEnvironment env)
        {
            JsonStringLocalizer.Load(Path.Combine(env.ContentRootPath, "Resources"));
        }

        public IStringLocalizer Create(Type resourceSource) => _localizer;
        public IStringLocalizer Create(string baseName, string location) => _localizer;
    }

    /// <summary>صنف فارغ يُستخدم كنوع للمترجم المشترك في الكنترولرات</summary>
    public class SharedResource { }

    /// <summary>الثقافات المدعومة: الإنجليزية والعربية (سوريا) مع أرقام لاتينية موحّدة</summary>
    public static class AppCultures
    {
        public const string English = "en-US";
        public const string Arabic = "ar-SY";

        public static CultureInfo CreateEnglish()
        {
            var c = (CultureInfo)CultureInfo.GetCultureInfo(English).Clone();
            c.NumberFormat.CurrencySymbol = "SYP ";
            c.NumberFormat.CurrencyPositivePattern = 0;
            return c;
        }

        public static CultureInfo CreateArabic()
        {
            var c = (CultureInfo)CultureInfo.GetCultureInfo(Arabic).Clone();
            // نستخدم تنسيق أرقام لاتيني (1,234.50) حتى تُقرأ الأرقام المرسلة من حقول number بشكل صحيح
            var nf = (NumberFormatInfo)CultureInfo.GetCultureInfo(English).NumberFormat.Clone();
            nf.CurrencySymbol = "ل.س";
            nf.CurrencyPositivePattern = 3; // "1,234.50 ل.س"
            nf.CurrencyNegativePattern = 8;
            c.NumberFormat = nf;
            c.DateTimeFormat.Calendar = new GregorianCalendar(GregorianCalendarTypes.Localized);
            return c;
        }
    }
}
