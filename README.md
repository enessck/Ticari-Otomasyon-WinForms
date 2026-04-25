# Ticari Otomasyon Projesi 🚀

Bu proje, C# WinForms ve DevExpress kullanılarak geliştirilmekte olan, modüler yapıya sahip kapsamlı bir Ticari (Genel) Otomasyon sistemidir. Ön muhasebe ve stok takibi gibi temel şirket işlemlerini dijitalleştirmek amacıyla tasarlanmıştır.

> **⚠️ Durum:** Proje şu anda aktif geliştirme aşamasındadır (Work in Progress). Tasarım ve modüler yapı büyük oranda tamamlanmış olup, veritabanı entegrasyonu ve CRUD işlemleri için geliştirmeler devam etmektedir.

## 📦 Mevcut Modüller

Proje, kurumsal bir otomasyon sisteminde bulunması gereken temel modülleri barındıracak şekilde tasarlanmıştır:

- **👥 Cari Modülü:** Cari açılış kartları, cari listesi ve cari hareketlerinin takibi.
- **📦 Stok Modülü:** Stok kartları, stok grupları ve stok listelerinin yönetimi.
- **💰 Kasa Modülü:** Kasa açılış kartı, kasa tahsilat/ödeme, kasa devir ve kasa hareketleri.
- **🏦 Banka Modülü:** Banka açılış kartı, banka listesi, banka işlemi ve para transferleri.
- **📄 Çek Modülü:** Kendi çekimiz, müşteri çeki, bankaya veya cariye çek çıkışı işlemleri ve çek listesi.

## 🛠️ Kullanılan Teknolojiler

- **Dil:** C#
- **Platform:** .NET Framework (WinForms)
- **Arayüz (UI):** DevExpress v25.2 (Modern Ribbon ve NavBar tasarımları)
- **Veritabanı:** MS SQL Server (Entegrasyon aşamasında)

## 🚀 Kurulum ve Çalıştırma

1. Projeyi bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/KULLANICI_ADIN/REPO_ADI.git
   ```
2. Çözüm (Solution) dosyasını (`Otomasyon.sln`) Visual Studio ile açın.
3. Projede DevExpress bileşenleri kullanıldığı için, DevExpress'in bilgisayarınızda kurulu olduğundan emin olun.
4. Gerekli referans güncellemelerini yaptıktan sonra projeyi `Start (F5)` ile başlatabilirsiniz.

## 📌 Yapılacaklar (TODO)
- [ ] Formların `DatabaseHelper` ile SQL veritabanına bağlanması.
- [ ] Veritabanı tablolarının ve ilişkilerinin (Foreign Keys) oluşturulması.
- [ ] Kaydet, Sil, Güncelle işlemlerinin (CRUD) aktif hale getirilmesi.
- [ ] Liste formlarındaki DataGrid'lere verilerin dinamik olarak çekilmesi.

---
*Bu proje, nesne yönelimli programlama (OOP) ve katmanlı mimari mantığını anlamak/uygulamak amacıyla geliştirilmektedir.*
