# YMH219-FaceRecognition — OpenCV ile Yüz Algılama ve Tanıma

## Proje Adı ve Kısa Açıklama
**YMH219-FaceRecognition**, Nesne Tabanlı Programlama (`YMH 219`) dersi kapsamında `OpenCvSharp4` kullanılarak geliştirilmiş; kamera veya görüntü dosyası üzerinden yüz algılayan ve yerel örnek sınıflar üzerinde etiket/güven skoru tahmini yapan masaüstü uygulamasıdır.

> **Kapsam ve Güvenlik Sınırı:** Bu çalışma yalnızca ders kapsamında yerel ve gönüllü örnek sınıflarla (`Dataset/`) demonstrasyon amaçlı geliştirilmiştir; kamuya açık alanlarda izinsiz kimlik takibi veya gizli veri toplama amacıyla kullanılamaz.

## Sınıf ve Mimari Yapı (OOP)
| Sınıf | Konum | Sorumluluk |
| :--- | :--- | :--- |
| `CameraService` | `Services/CameraService.cs` | OpenCV `VideoCapture` ile kamera başlatma, kare okuma ve durdurma |
| `FaceDetectorService` | `Services/FaceDetectorService.cs` | Haar Cascade (`haarcascade_frontalface_default.xml`) ile çoklu yüz tespiti |
| `FaceRecognizerService` | `Services/FaceRecognizerService.cs` | `Dataset/` klasöründeki sınıfları yükleme, örnek ekleme ve tahmin/güven skoru hesaplama |
| `DetectedFace` | `Models/DetectedFace.cs` | Yüz konumu (`Rect`), tahmin edilen etiket ve güven yüzdesi modeli |
| `VisionControls` | `UI/VisionControls.cs` | Koyu görüntüleme sahnesi ve sağ biyometrik inceleme paneli için özel kontroller |

## Kullanılan Teknoloji ve NuGet Paketleri
- **Dil ve Çatı:** C# 12 / `.NET 8.0` (`net8.0-windows`, Windows Forms)
- **NuGet Paketleri:** `OpenCvSharp4`, `OpenCvSharp4.Extensions`, `OpenCvSharp4.runtime.win` (`4.10.0.20241108`)
- **Algılama Modeli:** `Models/haarcascade_frontalface_default.xml`

## Kurulum ve Çalıştırma Adımları
### Visual Studio 2022+ ile Çalıştırma
1. Depoyu klonlayın: `git clone https://github.com/UtkuEfeGursoy/YMH219-FaceRecognition.git`
2. `YMH219-FaceRecognition.sln` dosyasını açın; NuGet paketleri indirildikten sonra `F5` ile çalıştırın.

### .NET CLI ile Çalıştırma
```bash
cd YMH219-FaceRecognition
dotnet run --project YMH219-FaceRecognition/YMH219-FaceRecognition.csproj
```

## Uygulamanın Temel Özellikleri
- **Kamera, Dosya ve Demo Testi:** `Kamera Başlat`/`Durdur`, `Görüntü Seç` ve kamerasız ortamlarda test edilebilmesi için yerleşik `Demo Testi` (`Samples/demo_yuzler.png`).
- **Çoklu Yüz Algılama ve Etiketleme:** Karedeki tüm yüzler köşe çerçeveleriyle işaretlenir ve Türkçe karakter destekli GDI+ etiket kapsülleri çizilir.
- **Yerel Örnek Veri Seti ve Eğitim:** `Dataset/Ornek_Kisi_1` ve `Dataset/Ornek_Kisi_2` hazır sınıflarıyla eğitim yapılır; `Örnek Ekle` ile yeni etiketler eklenebilir ve `Yüzü Kaydet` ile kesilen yüzler `Captures/` klasörüne kaydedilir.
- **Hata Yönetimi:** Kamera erişilemediğinde veya Haar Cascade XML dosyası bulunamadığında kullanıcı uyarılır.

## Arayüz Düzeni ve Yapılan İyileştirmeler
- Önceki ortak üst bar kaldırılarak solda koyu görüntüleme sahnesi + alt kamera kontrol çubuğu, sağda ise algılanan yüzlerin güven çubuklarını, eğitim formunu ve kayıtlı sınıfları gösteren inceleme paneli konumlandırıldı.
- `demo_yuzler.png` üzerinde çoklu yüz algılama ve tanıma (`Ornek_Kisi_1`, `%99,9` güven) ile eksik model XML hatası yönetimi test edildi; Türkçe büyük harf dönüşümü (`tr-TR`) ve satır yüksekliği kırpılması düzeltildi.

## Ekran Görüntüleri

### Başlangıç Görünümü ve Hazır Örnek Sınıflar
![Başlangıç Ekranı](docs/screenshot-1.png)

### Demo Testi — Çoklu Yüz Algılama, Etiketleme ve Güven Skorları
![Yüz Algılama ve Tanıma Ekranı](docs/screenshot-2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Farklı bilgisayarlarda ve Visual Studio 2022+ sürümlerinde uyumluluk sorunu yaşanmaması için uzun süreli destek (LTS) sürümü olan `.NET 8.0` hedeflenmiştir; `.NET 8` ve `.NET 10` dâhil daha yeni SDK'larla sorunsuz derlenip çalışır.
- Fiziksel web kamerası bulunmayan bilgisayarlarda `Demo Testi` veya `Görüntü Seç` kullanılarak uygulamanın tüm algılama ve tanıma işlevleri çalıştırılabilir; `Captures/` klasörü `.gitignore` ile hariç tutulmuştur.

## Öğrenci Bilgileri
- **Adı Soyadı:** Utku Efe Gürsoy
- **Öğrenci Numarası:** 250542005
- **Ders:** Nesne Tabanlı Programlama (`YMH 219`)
