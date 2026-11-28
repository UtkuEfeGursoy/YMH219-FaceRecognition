<div align="center">

# Vision OS Biometric Lab — OpenCV Yüz Algılama & Tanıma (`YMH219-FaceRecognition`)

**Karanlık oda görüntüleme sahnesi, Haar Cascade çoklu yüz vizörleri ve yerel LBPH/LBP güven skoru müfettiş paneli.**

[![.NET](https://img.shields.io/badge/.NET-8.0%20LTS-512BD4?style=flat-square)](https://dotnet.microsoft.com/)
[![OpenCV](https://img.shields.io/badge/NuGet-OpenCvSharp4%204.10.0-10B981?style=flat-square)](#kullanılan-teknoloji-ve-nuget-paketleri)
[![UI](https://img.shields.io/badge/UI-Vision%20OS%20Darkroom-06B6D4?style=flat-square)](#tasarım-sistemi-ve-uiux-mimarisi)
[![E2E](https://img.shields.io/badge/E2E%20Doğrulama-Geçti-10B981?style=flat-square)](#bilinen-sınırlamalar--geliştirme-notları)

</div>

---

## Proje Adı ve Kısa Açıklama

**YMH219-FaceRecognition**, Nesne Tabanlı Programlama (`YMH 219`) dersi kapsamında `OpenCvSharp4` ile geliştirilmiş yerel yüz algılama ve gönüllü örnek sınıflar üzerinde tanıma/etiketleme yapan masaüstü görüntü işleme uygulamasıdır.

> [!IMPORTANT]
> **Etik ve Kapsam Sınırı:** Bu uygulama yalnızca ders kapsamında yerel ve gönüllü örnek sınıflarla (`Dataset/`) demonstrasyon amaçlı geliştirilmiştir; kamuya açık alanlarda izinsiz takip veya gizli veri toplama amacıyla kullanılamaz.

---

## Kullanılan Teknoloji ve NuGet Paketleri

| Katman | Teknoloji / Paket | Sürüm / Rolü |
| :--- | :--- | :--- |
| **Hedef Çatı** | `.NET 8.0 (LTS)` (`net8.0-windows`) | Visual Studio 2022+ ve yerel OpenCV çalışma zamanı ile yüksek kararlılık |
| **Dil & Arayüz** | C# 12 + Windows Forms + `VisionControls` | Karanlık oda sahnesi + sağ biyometrik müfettiş (`UI/VisionControls.cs`) |
| **NuGet Paketleri** | **`OpenCvSharp4`**, **`OpenCvSharp4.Extensions`**, **`OpenCvSharp4.runtime.win`** | `4.10.0.20241108` — Kamera kareleri, Haar Cascade ve LBP/histogram çıkarımı |
| **Algılama Modeli** | `Models/haarcascade_frontalface_default.xml` | Yüz bölgesi tespiti |

---

## Kurulum ve Çalıştırma Adımları

### 1. Visual Studio 2022+ ile Çalıştırma
```bash
git clone https://github.com/UtkuEfeGursoy/YMH219-FaceRecognition.git
```
1. `YMH219-FaceRecognition.sln` dosyasını Visual Studio'da açın.
2. NuGet paketleri geri yüklendikten sonra **`F5`** ile başlatın; kamerasız ortamlarda **`Demo Testi`** butonuna tıklayarak anında test edebilirsiniz.

### 2. .NET CLI ile Çalıştırma
```bash
cd YMH219-FaceRecognition
dotnet run --project YMH219-FaceRecognition/YMH219-FaceRecognition.csproj
```

---

## Uygulamanın Temel Özellikleri

- **Üç Kaynaklı İşleme Akışı:** Alt kamera rıhtımından canlı kamera (`Kamera Başlat`/`Durdur`), harici resim seçimi (`Görüntü Seç`) veya tek tıkla yerleşik `Samples/demo_yuzler.png` analizi (`Demo Testi`).
- **ClearType Türkçe Vizör Kaplaması:** Tespit edilen tüm yüzler köşe vizör çerçeveleri ve GDI+ yuvarlatılmış etiket kapsülleriyle (`Ornek_Kisi_1 • %99,9`) işaretlenir.
- **2 Sınıflı Hazır Veri Seti & Canlı Eğitim (`FaceRecognizerService`):** `Dataset/Ornek_Kisi_1` ve `Dataset/Ornek_Kisi_2` ile otomatik eğitilir; `Örnek Ekle` butonuyla yeni örnek sınıflar yerel klasöre kaydedilir ve `Yüzü Kaydet` ile yüz kesitleri arşivlenir.
- **Eksik Model/Kamera Koruması:** Kamera veya Haar Cascade XML bulunamadığında çökmeden net uyarı verir.

---

## Tasarım Sistemi ve UI/UX Mimarisi

| Tasarım Boyutu | Uygulanan Karar |
| :--- | :--- |
| **Yerleşim Geometrisi** | Üst barsız uzman laboratuvar düzeni: **Sol Karanlık Oda Sahnesi (`#090A0F`)** + `64px` Alt Kontrol Rıhtımı + **Sağ Biyometrik Müfettiş (`365px`, `#141720`)** |
| **Renk Paleti** | Karanlık Sahne `#090A0F` · Müfettiş `#141720` · Eşleşen Vizör Zümrüt `#10B981` · Bilinmeyen Kehribar `#F59E0B` · Camgöbeği `#06B6D4` |
| **Geri Bildirim** | Görsel yüklenmeden önce nişangâh (`reticle`) hedeflemesi; sağ panelde yüzde ilerleme çubuklu güven skoru kartları |

---

## Son Güncelleme — Neler Değişti (v3.0)?

- **Üst Bar Kaldırılarak Darkroom Laboratuvarı Kuruldu:** Ortak şablon yerine görüntü analiz yazılımlarına özgü nişangâhlı koyu sahne ve sağ biyometrik müfettiş (`VisionControls.cs`) tasarlandı.
- **Tipografi & E2E Doğrulama:** `tr-TR` büyük harf KPI düzeltmesi, `&` anımsatıcı temizliği ve alt çizgi (`_`) kırpılmaması için satır yüksekliği iyileştirildi; `demo_yuzler.png` üzerinde çoklu yüz algılama (`%99,9` güven) ve eksik XML hata kontrolü doğrulandı.

---

## Ekran Görüntüleri

### 1. Vision OS Karanlık Oda Sahnesi (Vizör Nişangâhı ve Hazır Veri Seti)
![Başlangıç Ekranı](docs/screenshot-1.png)

### 2. Demo Testi — Çoklu Yüz Algılama, Köşe Vizörleri ve Güven Çubukları
![Yüz Algılama ve Tanıma Ekranı](docs/screenshot-2.png)

---

## Bilinen Sınırlamalar / Geliştirme Notları

- **Neden `.NET 8.0 (LTS)` Seçildi?** Farklı bilgisayarlarda ve Visual Studio 2022+ kurulumlarında uyumluluk sorunu yaşanmaması için uzun süreli destek (LTS) sürümü olan `.NET 8.0` hedeflenmiştir; `.NET 8` ve `.NET 10` dâhil güncel SDK'larla sorunsuz derlenir.
- Fiziksel web kamerası bulunmayan bilgisayarlarda **Demo Testi** veya **Görüntü Seç** seçenekleriyle tüm yüz algılama ve tanıma yetenekleri eksiksiz test edilebilir; alınan yakalamalar (`Captures/`) `.gitignore` ile hariç tutulmuştur.

---

## Öğrenci Bilgileri

| Alan | Bilgi |
| :--- | :--- |
| **Adı Soyadı** | Utku Efe Gürsoy |
| **Öğrenci Numarası** | `250542005` |
| **Ders** | Nesne Tabanlı Programlama (`YMH 219`) |
