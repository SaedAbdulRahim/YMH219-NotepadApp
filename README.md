# 📝 YMH219 - Not Defteri Uygulaması (NotepadApp)

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET%2010.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)

**Nesne Tabanlı Programlama (YMH 219)** dersi kapsamında geliştirilmiş, notları kalıcı olarak saklayabilen C# Windows Forms masaüstü uygulamasıdır. Uygulama, dosya işlemleri (`File I/O`) ve **JSON serileştirme** kullanarak kapatılıp açıldığında dahi verilerin korunmasını sağlar.

---

## 🛠️ Kullanılan Teknolojiler

| Kategori | Teknoloji / Kütüphane |
| :--- | :--- |
| **Programlama Dili** | C# |
| **Platform & Çerçeve** | .NET 10.0 (Windows Forms) |
| **Dosya İşlemleri** | `System.IO` (`File`, `Path`) |
| **Serileştirme** | `System.Text.Json` (`JsonSerializer`) |
| **Harici NuGet Paketi** | Gerekmemektedir (Yerleşik .NET kütüphaneleri kullanılmıştır) |

---

## ✨ Uygulamanın Temel Özellikleri

- **Not Yönetimi (CRUD):** Başlık ve içerikten oluşan yeni not ekleme, listeleme, düzenleme ve onaylı silme.
- **Otomatik JSON Kayıt & Yükleme:** Her ekleme, güncelleme ve silme işleminde notlar otomatik olarak `notlar.json` dosyasına serileştirilir; uygulama açıldığında otomatik geri yüklenir.
- **Tarih Takibi:** Her not için oluşturma (`OlusturmaTarihi`) ve son düzenleme (`DuzenlemeTarihi`) zamanları tutulur.
- **Düz Metin (.txt) Dışa Aktarma:** Seçili notu `SaveFileDialog` aracılığıyla başlık, tarih ve içerik bilgileriyle `.txt` dosyası olarak dışa aktarma.
- **Menü ve Arayüz:** Üst `MenuStrip` (`Dosya` menüsü) ve sabit boyutlu pencere düzeni.
- **Hata Yönetimi:** Eksik veya bozuk JSON dosyaları ile dosya yazma/okuma hatalarına karşı `try-catch` koruması.

---

## 🚀 Kurulum ve Çalıştırma Adımları

1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/SaedAbdulRahim/YMH219-NotepadApp.git
   ```
2. Proje klasöründeki **`YMH219-NotepadApp.sln`** dosyasını **Visual Studio** ile açın.
3. Uygulamayı derleyip çalıştırmak için **`F5`** tuşuna basın.

---

## 📸 Ekran Görüntüleri

<img width="802" height="487" alt="resim" src="https://github.com/user-attachments/assets/aa801513-18dc-464c-b8ca-4c206e3870a9" />

  *Ana ekran: Kayıtlı notların listelenmesi, düzenlenmesi ve tarih bilgilerinin görüntülenmesi.*

<img width="1917" height="1037" alt="resim" src="https://github.com/user-attachments/assets/68949185-7693-4629-82d1-27474463cfa7" />

  *Seçili notun `.txt` formatında dışa aktarılması.*

---

## 📌 Bilinen Sınırlamalar / Geliştirme Notları

- Notlar, uygulamanın çalıştığı dizinde (`notlar.json`) yerel olarak saklanmaktadır.
- Arama/filtreleme, kategori/etiket desteği ve zengin metin biçimlendirme (kalın/italik) özellikleri henüz eklenmemiştir.

---

## 👤 Öğrenci Bilgileri

- **Ad Soyad:** Saed Abdul Rahim
- **Öğrenci Numarası:** 260541332
