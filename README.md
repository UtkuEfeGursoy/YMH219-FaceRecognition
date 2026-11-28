# YMH 219 — OpenCV Vision Studio (Yüz Algılama ve Tanıma)

## Proje Adı ve Kısa Açıklama
**YMH219-FaceRecognition**, Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C#, Windows Forms ve `OpenCvSharp4` kullanılarak geliştirilmiş yerel yüz algılama ve LBPH tabanlı yüz tanıma uygulamasıdır. **v2.0 Studio Pro** güncellemesiyle Türkçe UTF-8 vizör kaplamaları, güven skoru ilerleme çubukları, 2 sınıflı hazır örnek veri seti ve tek tıkla **Demo Testi** eklenmiştir.

## Güvenlik ve Kapsam Sınırı
Bu çalışma yalnızca ders kapsamında yerel ve gönüllü örnek sınıflarla demonstrasyon amaçlıdır. Kamuya açık alanlarda izinsiz kimlik takibi, gizli görüntü toplama veya gerçek kişileri uzaktan izleme amacıyla kullanılamaz.

## Kullanılan Teknoloji ve NuGet Paketleri
- **Dil ve Çatı:** C# 12 / .NET 8 (`net8.0-windows`)
- **Arayüz:** Windows Forms + Özel GDI+ `StudioControls` (vizör köşe çerçeveleri + güven ilerleme çubuklu Inspector)
- **NuGet Paketleri:** `OpenCvSharp4`, `OpenCvSharp4.Extensions`, `OpenCvSharp4.runtime.win` (`4.10.0.20241108`)
- **Algılama Modeli:** `Models/haarcascade_frontalface_default.xml`

## Kurulum ve Çalıştırma Adımları
```bash
git clone https://github.com/UtkuEfeGursoy/YMH219-FaceRecognition.git
cd YMH219-FaceRecognition
dotnet run --project YMH219-FaceRecognition/YMH219-FaceRecognition.csproj
```

## Uygulamanın Temel Özellikleri
- **Kamera, Dosya ve Demo Testi:** `Kamera Başlat` / `Durdur`, `Görüntü Seç` ve kamerasız ortamlarda anında test sağlayan `Demo Testi` (`Samples/demo_yuzler.png`).
- **Haar Cascade Yüz Algılama & Vizör Çizimi:** Tespit edilen tüm yüzler köşe vizör çerçeveleri ve Türkçe karakter destekli yuvarlatılmış etiket rozetleriyle işaretlenir.
- **2 Sınıflı Yerel Tanıma (`FaceRecognizerService`):** `Dataset/Ornek_Kisi_1` ve `Dataset/Ornek_Kisi_2` örnek sınıflarıyla otomatik eğitilir; `Örnek Ekle` ile yeni gönüllü sınıflar eklenebilir.
- **Hata Yönetimi:** Kamera veya Haar Cascade XML dosyası bulunamadığında kullanıcıya anlaşılır uyarı verir.

## Tasarım Mimarisi ve Metrikleri (Studio Pro UI)
- **Bento & Inspector Mimarisi:** Solda koyu vizör çerçeveli kamera/görüntü kartı, sağda 2'li KPI şeridi (`Algılanan Yüz`, `Kayıtlı Sınıf`) ve yüzde ilerleme çubuklu Inspector kartı.

## Değişiklik Geçmişi / Neler Değişti (v2.0)
- **Türkçe Karakter & Görsel Düzeltmeler:** ASCII sınırlı `Cv2.PutText` yerine GDI+ ClearType vizör köşe çerçeveleri ve Türkçe etiket kapsülleri eklendi; sağ Inspector panelindeki taşma/kırpılma sorunu `Resize` hesaplamasıyla giderildi.
- **Hazır Demo & 2 Örnek Sınıf:** `haarcascade_frontalface_default.xml` tarafından doğrulanan `Samples/demo_yuzler.png` ve `Dataset/Ornek_Kisi_1`, `Dataset/Ornek_Kisi_2` sınıfları ile **Demo Testi** butonu eklendi.

## Ekran Görüntüleri

### OpenCV Vision Studio Başlangıç ve Hazır Veri Seti
![Başlangıç Ekranı](docs/screenshot-1.png)

### Demo Testi — Çoklu Yüz Algılama, Etiketleme ve Güven Çubukları
![Yüz Algılama ve Tanıma Ekranı](docs/screenshot-2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Fiziksel kamera bulunmayan bilgisayarlarda **Demo Testi** veya **Görüntü Seç** ile tüm yüz algılama ve tanıma işlevleri test edilebilir.

## Öğrenci Bilgileri
- **Adı Soyadı:** Utku Efe Gürsoy
- **Öğrenci Numarası:** 250542005
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
