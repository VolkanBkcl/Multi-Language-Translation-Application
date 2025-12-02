using System.Collections.Generic;

namespace ÇokluDilÇeviriUygulaması.Models
{
    public class Language
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string NativeName { get; set; }

        public Language(string code, string name, string nativeName)
        {
            Code = code;
            Name = name;
            NativeName = nativeName;
        }

        public override string ToString()
        {
            return $"{Name} ({NativeName})";
        }

        public static List<Language> GetSupportedLanguages()
        {
            return new List<Language>
            {
                new Language("tr", "Turkish", "Türkçe"),
                new Language("en", "English", "English"),
                new Language("de", "German", "Deutsch"),
                new Language("fr", "French", "Français"),
                new Language("es", "Spanish", "Español"),
                new Language("it", "Italian", "Italiano"),
                new Language("ru", "Russian", "Русский"),
                new Language("ar", "Arabic", "العربية"),
                new Language("zh", "Chinese", "中文"),
                new Language("ja", "Japanese", "日本語"),
                new Language("ko", "Korean", "한국어"),
                new Language("pt", "Portuguese", "Português"),
                new Language("nl", "Dutch", "Nederlands"),
                new Language("pl", "Polish", "Polski"),
                new Language("sv", "Swedish", "Svenska"),
                new Language("da", "Danish", "Dansk"),
                new Language("no", "Norwegian", "Norsk"),
                new Language("fi", "Finnish", "Suomi"),
                new Language("el", "Greek", "Ελληνικά"),
                new Language("cs", "Czech", "Čeština"),
                new Language("hu", "Hungarian", "Magyar"),
                new Language("ro", "Romanian", "Română"),
                new Language("bg", "Bulgarian", "Български"),
                new Language("hr", "Croatian", "Hrvatski"),
                new Language("sk", "Slovak", "Slovenčina"),
                new Language("sl", "Slovenian", "Slovenščina")
            };
        }
    }
}
