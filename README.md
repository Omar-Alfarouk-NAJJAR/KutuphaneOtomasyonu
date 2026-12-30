# Kütüphane Otomasyonu

C# (Windows Forms), **DevExpress** ve **SQLite** kullanılarak katmanlı mimariyle geliştirilmiş, **Google Gemini Yapay Zeka Asistanı** destekli masaüstü Kütüphane Otomasyonu uygulaması.

## Özellikler

* **Güvenli Giriş ve Admin Yönetimi:** Şifre özetleme (hashing) destekli personel giriş ekranı (`admin` / `1234`) ve uygulama içinden kullanıcı adı/şifre güncelleme.
* **Kitap Yönetimi:** Kitap ekleme, düzenleme, silme, kategori takibi, toplam stok ve mevcut adet kontrolü.
* **Üye Yönetimi:** Üye kayıt, güncelleme, silme ve hızlı listeleme işlemleri.
* **Ödünç ve İade Takibi:** Kitap ödünç verme, iade alma, son teslim tarihi takibi ve geciken kitapların tespiti.
* **Dinamik Gecikme Cezası:** Günlük gecikme ceza tutarını ayarlardan dinamik olarak belirleme ve gecikme gününe göre otomatik ceza hesaplama.
* **Yapay Zeka Asistanı (Gemini API):**
  * Kütüphanedeki güncel kitap, üye, aktif ödünç ve ceza verilerini gerçek zamanlı olarak analiz eder.
  * Hızlı analiz butonları (*Kütüphane Genel Özeti*, *Gecikmiş Kitap Analizi*, *Müsait Kitap Önerisi*, *En Aktif Üyeler*).
  * Çoklu model yedekleme (`gemini-3.8-flash`, `gemini-2.5-flash-lite` vb.) ve zaman aşımı koruması.

## Proje Mimarisi

Proje, sürdürülebilir ve temiz bir yapı için katmanlı mimari prensiplerine göre düzenlenmiştir:

* **`Entities/`**: Veri modelleri (`Kitap`, `Uye`, `Odunc`, `Kullanici` vb.).
* **`DataAccess/`**: SQLite veritabanı bağlantısı (`DatabaseHelper`) ve Repository sınıfları (`KitapRepository`, `UyeRepository`, `OduncRepository`, `KullaniciRepository`).
* **`Business/`**: İş kuralları ve servis katmanı (`OduncService` vb.).
* **`Forms/`**: DevExpress tabanlı kullanıcı arayüzleri (`LoginForm`, `Form1`, `YapayZekaControl`, `AdminAyarlariForm` vb.).

## Kullanılan Teknolojiler

* **Dil & Platform:** C# (.NET Framework / Windows Forms)
* **Arayüz (UI):** DevExpress WinForms
* **Veritabanı:** SQLite (`System.Data.SQLite`)
* **Yapay Zeka:** Google Gemini REST API

## Kurulum ve Çalıştırma

1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone <repo-url>
   ```
2. Çözüm dosyasını (`.sln`) **Visual Studio** ile açın.
3. NuGet paketlerini geri yükleyin (**Restore NuGet Packages**) ve DevExpress referanslarının yüklü olduğundan emin olun.
4. Projeyi derleyip çalıştırın (`F5`).
5. Varsayılan giriş bilgileriyle sisteme giriş yapın:
   * **Kullanıcı Adı:** `admin`
   * **Şifre:** `1234`
6. **Yapay Zeka Asistanı** sekmesine geçerek [Google AI Studio](https://aistudio.google.com/) üzerinden aldığınız Gemini API anahtarını kaydedin.

## Güvenlik Notu

Veritabanı dosyaları (`*.db`) ve API anahtarı içeren yerel dosyalar (`apikey.txt`), kişisel verilerin ve anahtarların korunması amacıyla `.gitignore` kapsamına alınmıştır.