# YMH219-SpeechApp

YMH219 Nesne Tabanlı Programlama dersi için hazırlanmış, Windows Forms (C#) ile yazılan bir **metni sese çevirme (Text-to-Speech)** ve **sesi metne çevirme (Speech-to-Text)** uygulamasıdır.

**Ad Soyad:** ........................................

**Öğrenci No:** ........................................

## Amaç

* Yazılan metni sesli okutmak
* Mikrofondan konuşulanı Türkçe olarak metne çevirip metin alanına yazmak
* Hangi işlemin aktif olduğunu arayüzde açıkça göstermek

## Kullanılan teknolojiler

| Görev | Kütüphane |
|---|---|
| Arayüz | Windows Forms, .NET Framework 4.7.2 |
| Metin okuma (TTS) | `System.Speech.Synthesis` (.NET Framework içinde gelir, ayrıca paket kurmak gerekmez) |
| Konuşma tanıma (STT) | [Vosk](https://alphacephei.com/vosk/) (NuGet: `Vosk`) ve Türkçe model |
| Mikrofondan ses alma | NAudio (NuGet: `NAudio`) |

> **Neden konuşma tanımada Vosk?** `System.Speech.Recognition` yalnızca Windows'ta kurulu eski tanıma dillerini kullanır. Geliştirme bilgisayarında yalnızca İngilizce (en-US) vardı, Türkçe yoktu. Vosk Türkçe modeliyle çevrimdışı çalıştığı için tercih edildi.

## Proje yapısı

* `Form1.cs`: Sadece arayüz ve olaylar
* `SesOkuyucu.cs`: Metin okuma işi (`SpeechSynthesizer`)
* `SesTaniyici.cs`: Mikrofon ve konuşma tanıma işi (Vosk + NAudio)

## Kurulum ve çalıştırma

Gereksinimler: Windows 10/11, Visual Studio 2022 veya üzeri (".NET masaüstü geliştirme" iş yükü), çalışan bir mikrofon.

1. Repoyu indirin ve `YMH219-SpeechApp.slnx` dosyasını Visual Studio ile açın. NuGet paketleri (Vosk, NAudio) derleme sırasında kendiliğinden geri yüklenir.
2. **Türkçe modeli indirin** (yaklaşık 37 MB, repoda yoktur):
   <https://alphacephei.com/vosk/models/vosk-model-small-tr-0.3.zip>
3. Zip dosyasını açın ve **içindeki dosyaları** (`final.mdl`, `Gr.fst`, `ivector` vb.) `YMH219-SpeechApp/YMH219-SpeechApp/model/` klasörüne koyun. Klasör yoksa oluşturun. Derlemede bu klasör çıktı dizinine kopyalanır.
4. Platformun **x64** (veya Any CPU) olduğundan emin olup F5 ile çalıştırın.

Model klasörü yoksa uygulama açılışta bunu bildirir. Bu durumda dinleme kapalı kalır, metin okuma çalışmaya devam eder.

### Windows ayarları

* **Mikrofon izni:** Ayarlar > Gizlilik ve güvenlik > Mikrofon bölümünde "Masaüstü uygulamalarının mikrofona erişmesine izin ver" açık olmalıdır.
* **Doğru mikrofon:** Uygulamadaki "Mikrofon" listesinden kullandığınız mikrofonu seçebilirsiniz. Konuşurken yandaki ses çubuğu hareket etmelidir.
* **Okuma sesi:** Metin okuma, Windows'ta kurulu seslerle çalışır. Türkçe ses kurulu değilse Türkçe metin İngilizce aksanla okunur (Ayarlar > Zaman ve dil > Konuşma bölümünden ses eklenebilir).

## Özellikler

**Metin okuma**
* Yazılan metni sesli okuma
* Başlat, Duraklat/Devam, Durdur, Temizle butonları
* Okuma hızı ayarı (TrackBar) ve ses seçimi (ComboBox)

**Konuşma tanıma**
* "Dinlemeyi Başlat" / "Dinlemeyi Durdur" ile mikrofondan metne çevirme
* Mikrofon seçimi ve canlı ses seviyesi çubuğu
* Tanınan metni `.txt` dosyasına kaydetme

**Arayüz**
* Aktif işlem renkli etiketle gösterilir: *Beklemede* (gri), *Okunuyor* (mavi), *Duraklatıldı* (turuncu), *Dinleniyor* (kırmızı)
* Okuma ve dinleme aynı anda çalışmaz; biri aktifken diğerinin butonları pasif olur
* Boş metin okutma, mikrofon yok, model yok ve mikrofona erişim sorunlarında anlaşılır hata mesajı gösterilir
* Pencere yeniden boyutlandırılabilir (Anchor)

## Ekran görüntüleri

| Beklemede | Dinleme | Okuma |
|---|---|---|
| ![Beklemede](docs/ekran-1-beklemede.png) | ![Dinleme](docs/ekran-2-dinleme.png) | ![Okuma](docs/ekran-3-okuma.png) |

## Bilinen sınırlamalar

* Vosk'un küçük Türkçe modeli kullanıldığı için tanıma doğruluğu sınırlıdır. Metin noktalama işaretsiz ve küçük harfle yazılır.
* Tanınan cümleler konuşmada kısa bir duraklama olunca veya dinleme durdurulunca metne eklenir.
* Konuşma tanıma modeli repoya dahil değildir, ayrıca indirilmesi gerekir.
* Vosk yerel kütüphanesi nedeniyle uygulama 64 bit çalışır.
* Mikrofon izni kapalıysa Windows hata vermeden sessiz ses gönderebilir. Bu durumda dinleme sonunda "ses algılanamadı" uyarısı gösterilir.
* Metin okuma sesleri bilgisayarda kurulu seslerle sınırlıdır.
