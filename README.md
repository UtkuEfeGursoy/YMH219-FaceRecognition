# YMH 219 — OpenCV ile Yüz Algılama ve Tanıma

## Proje Adı ve Kısa Açıklama
**YMH219-FaceRecognition**, Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C#, Windows Forms ve `OpenCvSharp4` kütüphanesi kullanılarak geliştirilmiş yerel yüz algılama ve etiket tabanlı yüz tanıma uygulamasıdır. Arayüzü Apple Photo Booth ve Inspector tasarım mimarisine uygun olarak hazırlanmıştır.

## Güvenlik ve Kapsam Sınırı
Bu çalışma yalnızca ders kapsamında yerel ve gönüllü örnek sınıflarla demonstrasyon amaçlıdır. Kamuya açık alanlarda izinsiz kimlik takibi, gizli görüntü toplama veya gerçek kişileri uzaktan izleme amacıyla kullanılamaz.

## Kullanılan Teknoloji ve NuGet Paketleri
- **Dil ve Çatı:** C# 12 / .NET 8 (`net8.0-windows`)
- **Arayüz:** Windows Forms + Apple HIG özel çizimli GDI+ kontrolleri (`AppleButton`, `AppleCardPanel`, `AppleStatusBadge`)
- **NuGet Paketleri:**
  - `OpenCvSharp4` (`4.10.0.20241108`)
  - `OpenCvSharp4.Extensions` (`4.10.0.20241108`)
  - `OpenCvSharp4.runtime.win` (`4.10.0.20241108`)
- **Algılama Modeli:** `Models/haarcascade_frontalface_default.xml` (OpenCV Haar Cascade)

## Kurulum ve Çalıştırma Adımları
### Visual Studio ile Çalıştırma
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/UtkuEfeGursoy/YMH219-FaceRecognition.git
   ```
2. `YMH219-FaceRecognition.sln` çözüm dosyasını Visual Studio 2022+ ile açın (NuGet paketleri geri yüklenir).
3. `F5` ile çalıştırın.

### .NET CLI ile Çalıştırma
```bash
cd YMH219-FaceRecognition
dotnet run --project YMH219-FaceRecognition/YMH219-FaceRecognition.csproj
```

## Uygulamanın Temel Özellikleri
- **Kamera ve Görüntü Desteği:** `Kamera Başlat` / `Kamera Durdur` (`VideoCapture`) veya `Görüntü Seç` ile dosya üzerinden yüz algılama.
- **Yüz Algılama ve İşaretleme:** Haar Cascade (`FaceDetectorService`) ile tespit edilen yüz bölgeleri dikdörtgen ve etiket/güven skoru ile işaretlenir.
- **Yerel Örneklerle Tanıma (LBPH Yaklaşımı):** `FaceRecognizerService`, `Dataset/<Etiket>/*.png` altındaki gönüllü yüz örneklerinden 4x4 uzamsal LBP histogram öznitelikleri çıkararak tahmin ve `%` güven skoru hesaplar.
- **Hata Yönetimi:** Kamera erişilemediğinde veya `haarcascade_frontalface_default.xml` bulunamadığında uygulama çökmeden açıklayıcı hata mesajı gösterir.
- **Ek Geliştirmeler:**
  - Arayüz üzerinden doğrudan gönüllü etiket girerek yeni yüz örneği ekleme (`Örnek Ekle (Eğit)`)
  - Birden fazla yüzü aynı karede işaretleme ve listeleme
  - Algılanan yüzü `Captures/` klasörüne kaydetme

## Ekran Görüntüleri

### Ana Ekran ve Model Hazır Durumu
![Ana Ekran](docs/screenshot-1.png)

### Eğitim / Veri Seti Paneli Görünümü
![Veri Seti Paneli](docs/screenshot-2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Bilgisayarda fiziksel kamera bağlı değilse `Görüntü Seç` butonu ile fotoğraf dosyası seçilerek yüz algılama ve tanıma test edilebilir.
- Varsayılan olarak `Dataset/` klasöründe kişisel veri saklanmaz; kullanıcı kendi gönüllü örneklerini arayüzden ekleyebilir.

## Öğrenci Bilgileri
- **Adı Soyadı:** Utku Efe Gürsoy
- **Öğrenci Numarası:** 250542005
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
