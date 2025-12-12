# MovieApp Project  
Veritabanı Yönetim Sistemleri - Film Uygulaması Projesi  

Bu proje, PostgreSQL veritabanı ve C# WinForms uygulaması kullanılarak geliştirilmiş bir film yönetim sistemidir.  
Proje kapsamında veri ekleme, silme, güncelleme, arama işlemleri ve saklı yordam/tetikleyici kullanımı yapılmıştır.  

---

## 📁 Proje Yapısı

MovieApp_Project/
│
├── sql/ # Veritabanı SQL dosyaları
│ ├── 01_create_tables.sql
│ ├── 02_insert_sample_data.sql
│ ├── 03_procedures.sql
│ └── 04_triggers.sql
│
├── src/ # C# WinForms uygulama kaynak kodları
│
├── erd/ # ER Diyagramı (PNG)
│
├── screenshots/ # Ekran görüntüleri
│
├── README.md
└── .gitignore


---

## 🗄️ Veritabanı Kurulumu

1. PostgreSQL ve pgAdmin kurun.  
2. pgAdmin üzerinde yeni bir veritabanı oluşturun.  
3. `/sql/` klasöründeki dosyaları aşağıdaki sırayla çalıştırın:
   1. `01_create_tables.sql`
   2. `02_insert_sample_data.sql`
   3. `03_procedures.sql`
   4. `04_triggers.sql`

---

## 💻 Uygulamanın Çalıştırılması

1. Visual Studio'yu açın.  
2. `src` klasöründeki WinForms projesini `MovieApp.csproj` dosyasıyla açın.  
3. `Database.cs` dosyasında bağlantı bilgilerini (connection string) kendi bilgisayarınıza göre düzenleyin.  
4. Uygulamayı çalıştırın (F5).

---

## ✨ Özellikler

- Film Ekleme / Silme / Güncelleme  
- Aktör Ekleme / Silme / Güncelleme  
- Rating ekleme & yönetimi  
- Arama fonksiyonu (Film adına göre)  
- Saklı yordamlar (4 adet)  
- Tetikleyiciler (4 adet)  
- PostgreSQL ile uyumlu çalışır  

---

## 📷 Ekran Görüntüleri  
Ekran görüntüleri `screenshots/` klasöründedir.

---

## 🔗 Kaynak Kod  
Kaynak kodlar GitHub deposunda bulunmaktadır.

---
