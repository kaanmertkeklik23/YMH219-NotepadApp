# YMH219-NotepadApp — Not Defteri Uygulaması (Dosya İşlemleri ve Serileştirme)

Bu proje, **Nesne Tabanlı Programlama (YMH 219)** dersi kapsamında geliştirilmiş, kullanıcı notlarını **JSON serileştirme (`System.Text.Json`)** ile kalıcı olarak diske kaydeden ve **düz metin (`.txt`)** olarak dışa aktarabilen bir C# Windows Forms masaüstü uygulamasıdır.

## Kullanılan Teknolojiler ve Kütüphaneler

- **Dil & Platform:** C# 12 · .NET 10 (`net10.0-windows`)
- **Arayüz:** Windows Forms (WinForms)
- **Kütüphaneler:**
  - `System.IO` (`File`, `StreamReader`, `StreamWriter`)
  - `System.Text.Json` (`JsonSerializer`, `JsonSerializerOptions`)
  - `System.Collections.Generic` (`List<NotItem>`)

## Kurulum ve Çalıştırma Adımları

1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/kaanmertkeklik23/YMH219-NotepadApp.git
   cd YMH219-NotepadApp
   ```
2. Projeyi derleyin ve çalıştırın:
   ```bash
   dotnet run
   ```
   *(Alternatif olarak Visual Studio 2026 ile `.csproj` dosyasını açıp **F5** tuşuna basarak çalıştırabilirsiniz.)*

## Uygulamanın Temel Özellikleri

- **Not Yönetimi (CRUD):** Başlık, kategori (`Genel`, `Ders`, `Ödev`, `Kişisel`) ve zengin metin içeriğinden oluşan not ekleme, listeleme, düzenleme ve silme.
- **JSON Serileştirme ve Otomatik Geri Yükleme:** Tüm notlar `List<NotItem>` koleksiyonunda tutulur; uygulama açıldığında `notlar.json` dosyasından otomatik yüklenir ve her işlemden sonra otomatik kaydedilir.
- **Düz Metin (`.txt`) Dışa Aktarma:** Seçili notu başlık, kategori, oluşturma/düzenleme tarihi ve içeriğiyle birlikte `.txt` dosyası olarak kaydetme.
- **Arama ve Kategori Filtreleme:** Başlık veya içerik metnine göre anlık arama ve kategori bazlı filtreleme.
- **Zengin Metin Biçimlendirme:** `RichTextBox` üzerinde kalın (`Bold`), italik (`Italic`) ve altı çizili (`Underline`) yazı stili desteği.
- **Hata Yönetimi:** Dosya bulunamadığında veya JSON formatı bozuk olduğunda uygulamanın çökmesini önleyen `try-catch` hata kontrolü ve durum çubuğu bilgilendirmesi.

## Ekran Görüntüleri

### 1. Ana Ekran ve Kayıtlı Notların Listelenmesi
![Ana Ekran](screenshots/ekran1.png)

### 2. Yeni Not Ekleme ve Arama / Kategori Filtreleme Görünümü
![Arama ve Filtreleme](screenshots/ekran2.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- Notlar yerel diskte uygulama çalışma dizinindeki `notlar.json` dosyasında saklanmaktadır.
- İlerleyen sürümlerde bulut senkronizasyonu ve şifreli not saklama özelliği eklenebilir.

## Öğrenci Bilgileri

- **Ad Soyad:** Kaan Mert KEKLİK
- **Öğrenci Numarası:** 250541053
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
