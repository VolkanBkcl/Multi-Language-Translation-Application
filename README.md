# 🌐 Çoklu Dil Çeviri Uygulaması

C# Windows Forms Application (.NET Framework) ile geliştirilmiş profesyonel çoklu dil çeviri uygulaması.

## 📋 Özellikler

- ✨ Modern ve kullanıcı dostu arayüz
- 🌍 26+ dil desteği
- 🔄 Aynı anda birden fazla dile çeviri yapabilme
- ⚡ Asenkron çeviri işlemleri
- 📊 Gerçek zamanlı ilerleme göstergesi
- 🎨 Sekme bazlı çeviri sonuçları görüntüleme
- 🔧 Google Translate ve Microsoft Translator API desteği (isteğe bağlı)
- 🎯 Demo modu (API anahtarı olmadan test edebilme)

## 🚀 Kurulum

### Gereksinimler

- Visual Studio 2017 veya üzeri
- .NET Framework 4.7.2 veya üzeri
- NuGet Package Manager

### Adımlar

1. Projeyi Visual Studio'da açın
2. NuGet paketlerini yükleyin:
   ```
   Install-Package Newtonsoft.Json
   ```
3. Projeyi derleyin (Build > Build Solution)
4. Uygulamayı çalıştırın (F5)

## 📖 Kullanım

1. **Kaynak Dil Seçin**: Üst panelden çevrilecek metnin dilini seçin
2. **Metin Girin**: Sol paneldeki metin kutusuna çevrilecek metni yazın
3. **Hedef Dilleri Seçin**: Orta paneldeki listeden çeviri yapılacak dilleri işaretleyin
4. **Çevir**: "🔄 Çevir" butonuna tıklayın
5. **Sonuçları Görüntüleyin**: Sağ paneldeki sekmelerde çeviri sonuçlarını görüntüleyin

## ⚙️ Yapılandırma

API kullanmak isterseniz `App.config` dosyasını düzenleyin:

```xml
<appSettings>
  <add key="TranslationApiKey" value="API_ANAHTARINIZ" />
  <add key="TranslationProvider" value="Google" />
  <!-- Seçenekler: Demo, Google, Microsoft -->
</appSettings>
```

### API Anahtarları

- **Google Translate API**: [Google Cloud Console](https://console.cloud.google.com/)
- **Microsoft Translator API**: [Azure Portal](https://portal.azure.com/)

## 📁 Proje Yapısı

```
ÇokluDilÇeviriUygulaması/
├── Models/
│   ├── Language.cs              # Dil modeli
│   └── TranslationResult.cs     # Çeviri sonuç modeli
├── Services/
│   └── TranslationService.cs    # Çeviri servisi
├── Properties/
│   ├── AssemblyInfo.cs
│   ├── Resources.resx
│   └── Settings.settings
├── Form1.cs                     # Ana form
├── Form1.Designer.cs            # Form tasarımı
├── Program.cs                   # Entry point
├── App.config                   # Uygulama ayarları
└── packages.config              # NuGet paketleri
```

## 🌍 Desteklenen Diller

Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, İtalyanca, Rusça, Arapça, Çince, Japonca, Korece, Portekizce, Felemenkçe, Lehçe, İsveççe, Danca, Norveççe, Fince, Yunanca, Çekçe, Macarca, Rumence, Bulgarca, Hırvatça, Slovakça, Slovence

## 📝 Lisans

Bu proje eğitim amaçlıdır.

## 👨‍💻 Geliştirici

C# Windows Forms Application ile geliştirilmiştir.

---

**Not**: Demo modunda çeviriler örnek formatlardadır. Gerçek çeviriler için API anahtarı eklemeniz gerekmektedir.