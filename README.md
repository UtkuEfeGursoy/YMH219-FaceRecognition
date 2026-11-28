<div align="center">

# Vision OS Biometric Lab — OpenCV Yüz Algılama & Tanıma

**Haar Cascade Yüz Tespiti, Kırmızı Yabancı İşaretleme ve Sıfırlanabilir Yerel Veri Seti**

`YMH 219 · Nesne Tabanlı Programlama · Utku Efe Gürsoy (250542005)`

[![.NET](https://img.shields.io/badge/.NET-8.0%20LTS-512BD4?style=flat-square)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12-239120?style=flat-square)](#)
[![WinForms](https://img.shields.io/badge/UI-Windows%20Forms-0078D4?style=flat-square)](#)
[![NuGet](https://img.shields.io/badge/NuGet-OpenCvSharp4%204.10-10B981?style=flat-square)](#)

<br>

<img src="docs/screenshot-2.png" alt="Vision OS Yüz Algılama ve Kırmızı/Yeşil Ayrımı" width="820">

</div>

---

## Proje Adı ve Kısa Açıklama
**YMH219-FaceRecognition**, Nesne Tabanlı Programlama (`YMH 219`) dersi kapsamında `OpenCvSharp4` kullanılarak geliştirilmiş; kamera veya görüntü dosyası üzerinden yüz algılayan, kayıtlı kişileri **yeşil**, tanınmayan kişileri **kırmızı** ile işaretleyen ve yüz verilerini tek tıkla sıfırlayabilen masaüstü uygulamasıdır.

> [!IMPORTANT]
> **Kapsam ve Güvenlik Sınırı:** Bu çalışma yalnızca ders kapsamında yerel ve gönüllü örnek sınıflarla (`Dataset/`) demonstrasyon amaçlı geliştirilmiştir; kamuya açık alanlarda izinsiz kimlik takibi veya gizli veri toplama amacıyla kullanılamaz.

---

## Sınıf ve Mimari Yapı (OOP)

| Sınıf | Konum | Sorumluluk |
| :--- | :--- | :--- |
| `CameraService` | `Services/CameraService.cs` | Arka plan iş parçacığında `VideoCapture` ile sıfır gecikmeli kamera yakalama |
| `FaceDetectorService` | `Services/FaceDetectorService.cs` | Thread-safe CLAHE + adaptif ölçekleme + IoU NMS ile çoklu yüz tespiti |
| `FaceRecognizerService` | `Services/FaceRecognizerService.cs` | Saf C# çok ölçekli (`%90/%100/%110`) iç yüz ovali + 4 bant tutarlılığı + `8×8` LBP + `4×4` çakışmalı HOG tanıma, ayna artırımı ve `ResetDataset` |
| `FaceTrackerService` | `Services/FaceTrackerService.cs` | Canlı karelerde EMA kutu yumuşatma ve çoğunluk oylamalı etiket kararlılığı |
| `DetectedFace` | `Models/DetectedFace.cs` | Takip kimliği (`TrackId`), yüz konumu (`Rect`), tahmin edilen etiket ve güven skoru modeli |
| `VisionControls` | `UI/VisionControls.cs` | Koyu görüntüleme sahnesi ve sağ biyometrik inceleme paneli için özel kontroller |

```mermaid
classDiagram
    class MainForm
    class CameraService {
        +Start()
        +TryGetLatestFrame()
        +ReadFrame()
        +Stop()
    }
    class FaceDetectorService {
        +DetectFaces()
    }
    class FaceRecognizerService {
        +TrainFromDirectory()
        +AddSample()
        +Predict()
        +ResetDataset()
    }
    class FaceTrackerService {
        +Reset()
        +Update()
    }
    class DetectedFace {
        +TrackId
        +BoundingBox
        +PredictedLabel
        +Confidence
    }

    MainForm --> CameraService
    MainForm --> FaceDetectorService
    MainForm --> FaceRecognizerService
    MainForm --> FaceTrackerService
    FaceTrackerService ..> DetectedFace
    FaceRecognizerService ..> DetectedFace
```

---

## Kullanılan Teknoloji ve NuGet Paketleri

| Bileşen | Kullanım |
| :--- | :--- |
| **Dil ve Çatı** | C# 12 / `.NET 8.0` (`net8.0-windows`, Windows Forms) |
| **`OpenCvSharp4`** (`4.10.0.20241108`) | Görüntü işleme, `CascadeClassifier` yüz tespiti ve matris işlemleri |
| **`OpenCvSharp4.Extensions` & `.runtime.win`** | `Mat` <-> `Bitmap` dönüşümü ve yerel OpenCV çalışma zamanı |
| **Algılama Modeli** | `Models/haarcascade_frontalface_default.xml` |

---

## Kurulum ve Çalıştırma Adımları

### Visual Studio 2022+ ile Çalıştırma
1. Depoyu klonlayın: `git clone https://github.com/UtkuEfeGursoy/YMH219-FaceRecognition.git`
2. `YMH219-FaceRecognition.sln` dosyasını açın; NuGet paketleri indirildikten sonra `F5` ile çalıştırın.

### .NET CLI ile Çalıştırma
```bash
cd YMH219-FaceRecognition
dotnet run --project YMH219-FaceRecognition/YMH219-FaceRecognition.csproj
```

---

## Uygulamanın Temel Özellikleri
- **Sıfır Başlangıç & Verileri Sıfırla:** Uygulama başlangıçta kayıtlı yüz verisi olmadan başlar; sağ paneldeki `Verileri Sıfırla` butonuyla `Dataset/` içindeki tüm sınıflar tek tıkla silinebilir.
- **Kırmızı / Yeşil Vizör Ayrımı:** Veri setinde eşleşen kişiler **yeşil** (`#10B981`), tanınmayan/kayıtsız kişiler ise **kırmızı** (`#EF4444`) çerçeve ve `"Tanınmayan Kişi"` etiketiyle işaretlenir.
- **Seçili Yüzü Eğitme & Kaydetme:** Listeden seçilen yüz `Örnek Ekle` ile girilen etikete göre `Dataset/` altına kaydedilir; `Yüzü Kaydet` ile yüz kesitleri `Captures/` klasörüne arşivlenir.
- **Kamera, Dosya ve Demo Testi:** `Kamera Başlat`/`Durdur`, `Görüntü Seç` ve kamerasız ortamlar için `Demo Testi` (`Samples/demo_yuzler.png`) desteklenir.

---

## Arayüz Düzeni ve Yapılan İyileştirmeler
- Başlangıç veri seti temizlendi; `GetArray` tabanlı saf C# öznitelik çıkarımı (`%90/%100/%110` çok ölçekli yoğun kayma araması + 4 bant bölgesel tutarlılık + `8×8` LBP Ki-kare + `4×4` çakışmalı HOG) ve yatay ayna artırımıyla `~1,75 ms/yüz` tanıma ve yüksek tutarlılık sağlandı.
- Asenkron `CameraService` kare yakalama hattı, arka plan `Task.Run` işleme ve `FaceTrackerService` (EMA kutu yumuşatma + çoğunluk oylamalı histerezis) ile canlı yayında arayüz donması ve etiket titreşimi giderildi.
- Aynı karede bir yüzün yeşil (`Utku_Ornek`), diğer yüzün kırmızı (`Tanınmayan Kişi`) olarak işaretlendiği, 12 farklı kayma/ölçek/rotasyon/aydınlatma bozulmasına karşı tanımaya devam ettiği ve `ResetDataset()` ile tümünün sıfırlandığı testlerle doğrulandı.

| Bölge | Renk | Açıklama |
| :--- | :--- | :--- |
| **Karanlık Oda Sahnesi** | `#090A0F` | Vizör nişangâhlı görüntü alanı ve alt kamera kontrol rıhtımı |
| **Biyometrik İnceleme Paneli** | `#141720` | KPI kutuları, güven skoru çubukları, eğitim ve sıfırlama kontrolleri |
| **Yüz Çerçeve Vurguları** | `#10B981` / `#EF4444` | Tanınan yüzler **Yeşil**, tanınmayan yabancılar **Kırmızı** |

---

## Ekran Görüntüleri

<table>
  <tr>
    <td align="center"><img src="docs/screenshot-1.png" alt="Kayıtsız Yüzler Kırmızı İşaretli" width="420"><br><sub>Başlangıç (Veri Seti Sıfır) — Tanınmayan Yüzler Kırmızı</sub></td>
    <td align="center"><img src="docs/screenshot-2.png" alt="Tanınan Yeşil ve Tanınmayan Kırmızı Yüz" width="420"><br><sub>Kayıtlı Yüz (Yeşil) ve Tanınmayan Yüz (Kırmızı) Ayrımı</sub></td>
  </tr>
</table>

---

## Bilinen Sınırlamalar / Geliştirme Notları

> [!NOTE]
> Farklı bilgisayarlarda ve Visual Studio 2022+ sürümlerinde uyumluluk sorunu yaşanmaması için uzun süreli destek (LTS) sürümü olan **`.NET 8.0`** hedeflenmiştir; `.NET 8` ve `.NET 10` dâhil daha yeni SDK'larla sorunsuz derlenip çalışır.

- Fiziksel web kamerası bulunmayan bilgisayarlarda `Demo Testi` veya `Görüntü Seç` kullanılarak uygulamanın tüm algılama ve tanıma işlevleri çalıştırılabilir; `Captures/` klasörü `.gitignore` ile hariç tutulmuştur.

---

## Öğrenci Bilgileri

| Bilgi | Değer |
| :--- | :--- |
| **Adı Soyadı** | Utku Efe Gürsoy |
| **Öğrenci Numarası** | `250542005` |
| **Ders** | Nesne Tabanlı Programlama (`YMH 219`) |
