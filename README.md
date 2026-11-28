# YMH 219 — Vision OS Biometric Lab (OpenCV Yüz Algılama ve Tanıma)

## Proje Adı ve Kısa Açıklama
**YMH219-FaceRecognition**, Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C#, Windows Forms ve `OpenCvSharp4` kullanılarak geliştirilmiş yerel yüz algılama ve LBPH/LBP tabanlı yüz tanıma uygulamasıdır. **v3.0 Vision OS Darkroom** güncellemesiyle yatay üst bar tamamen kaldırılmış; solda kenardan kenara koyu görüntüleme sahnesi ve alt kamera kontrol rıhtımı, sağda ise koyu biyometrik müfettiş panelinden oluşan uzman analiz arayüzüne geçilmiştir.

## Güvenlik ve Kapsam Sınırı
Bu çalışma yalnızca ders kapsamında yerel ve gönüllü örnek sınıflarla demonstrasyon amaçlıdır. Kamuya açık alanlarda izinsiz kimlik takibi, gizli görüntü toplama veya gerçek kişileri uzaktan izleme amacıyla kullanılamaz.

## Kullanılan Teknoloji ve NuGet Paketleri
- **Dil ve Çatı:** C# 12 / .NET 8 (`net8.0-windows`)
- **Arayüz:** Windows Forms + Özel GDI+ `VisionControls` (`VisionButton`, `VisionKpiBox`, `VisionTextInput`)
- **NuGet Paketleri:** `OpenCvSharp4`, `OpenCvSharp4.Extensions`, `OpenCvSharp4.runtime.win` (`4.10.0.20241108`)
- **Algılama Modeli:** `Models/haarcascade_frontalface_default.xml`

## Kurulum ve Çalıştırma Adımları
```bash
git clone https://github.com/UtkuEfeGursoy/YMH219-FaceRecognition.git
cd YMH219-FaceRecognition
dotnet run --project YMH219-FaceRecognition/YMH219-FaceRecognition.csproj
```

## Uygulamanın Temel Özellikleri
- **Kamera, Dosya ve Demo Testi:** Alt kamera kontrol çubuğundan `Kamera Başlat` / `Durdur`, `Görüntü Seç`, kamerasız ortamlarda anında test sağlayan `Demo Testi` (`Samples/demo_yuzler.png`) ve `Yüzü Kaydet`.
- **Haar Cascade Yüz Algılama & Köşe Vizörleri:** Tespit edilen tüm yüzler ClearType Türkçe karakter destekli köşe vizör çerçeveleri ve yuvarlatılmış güven rozetleriyle işaretlenir.
- **2 Sınıflı Yerel Tanıma (`FaceRecognizerService`):** `Dataset/Ornek_Kisi_1` ve `Dataset/Ornek_Kisi_2` örnek sınıflarıyla otomatik eğitilir; `Örnek Ekle` ile yeni sınıflar yerel klasöre eklenir.
- **Hata Yönetimi:** Kamera veya Haar Cascade XML dosyası bulunamadığında kullanıcıya açıklayıcı uyarı verir.

## Tasarım Mimarisi ve Metrikleri (Darkroom Vision Stage + Inspector)
- **Üst Barsız Karanlık Oda Sahnesi (`#090A0F`):** Solda vizör nişangâhlı (`reticle`) tam alanlı koyu sahne ve `64px` alt kamera rıhtımı (`#10131C`).
- **Sağ Biyometrik Müfettiş Paneli (`365px`, `#141720`):** `Algılanan Yüz` ve `Kayıtlı Sınıf` KPI kutuları, parlak Zümrüt (`#10B981`) / Kehribar (`#F59E0B`) güven skoru çubukları, kişi eğitim kartı ve kayıtlı veri seti sınıfları.

## Son Güncelleme — Neler Değişti (v3.0)?
- **Yatay Üst Bar Kaldırıldı:** Görüntü işleme odaklı karanlık oda (`VisionControls.cs`) sol sahne + sağ biyometrik müfettiş düzeni oluşturuldu.
- **Türkçe Karakter, KPI ve Etiket İyileştirmeleri (E2E Doğrulandı):** `tr-TR` büyük harf düzeltmesi, `&` anımsatıcı temizliği ve alt çizgi (`_`) kırpılmaması için satır yükseklik ayarı yapıldı; `demo_yuzler.png` üzerinde çoklu yüz tespiti (`%99,9` güven) ve eksik model XML hata yönetimi uçtan uca doğrulandı.

## Ekran Görüntüleri

### Vision OS Karanlık Oda Sahnesi (Vizör Nişangâhı ve Hazır Sınıflar)
![Başlangıç Ekranı](docs/screenshot-1.png)

### Demo Testi — Çoklu Yüz Algılama, Köşe Vizörleri ve Güven Çubukları
![Yüz Algılama ve Tanıma Ekranı](docs/screenshot-2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Fiziksel kamera bulunmayan sistemlerde **Demo Testi** veya **Görüntü Seç** ile tüm yüz algılama ve tanıma işlevleri test edilebilir.

## Öğrenci Bilgileri
- **Adı Soyadı:** Utku Efe Gürsoy
- **Öğrenci Numarası:** 250542005
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
