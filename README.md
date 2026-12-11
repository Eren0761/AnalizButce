# 📊 Analiz Bütçe

**Analiz Bütçe**, bireysel kullanıcıların gelir ve giderlerini maaş/hesap kesim döngülerine göre takip edebildiği, interaktif grafiklerle finansal analizler yapabildiği ve Excel/PDF raporları alabildiği ASP.NET Core MVC tabanlı kişisel finans yönetim platformudur.

🌐 **Canlı Demo:** 
Uygulamayı doğrudan tarayıcınız üzerinden test edebilirsiniz:
👉 **[Analiz Bütçe - Canlı Uygulama](https://analizbutce-f7a8auh4hga3cqcx.spaincentral-01.azurewebsites.net)**

> **Not:** Uygulama Azure App Service (Free F1) üzerinde barındırıldığı için uzun süre istek gelmediğinde uyku moduna geçebilir; ilk açılışta sayfanın yüklenmesi yaklaşık 10-15 saniye sürebilir. Ek olarak ilk kayıt olma sürecinde tarafımızca gönderilen doğrulama kodları spam kutusu düşebilir.
---

## 🚀 Öne Çıkan Özellikler

* **Maaş Döngüsüne Göre Bütçe Takibi:** Kullanıcıların belirlediği maaş/hesap kesim gününe göre aylık periyotları otomatik hesaplar.
* **İnteraktif Finansal Grafikler:** Chart.js ile kategori bazlı gelir-gider dağılımları ve zaman serisi analizleri sunar.
* **Excel ve PDF Raporlama:** ClosedXML ile filtrelenmiş tarih aralıklarına göre Excel (`.xlsx`) çıktısı ve tek tıkla PDF raporu oluşturur.
* **Güvenli Kimlik Doğrulama:** SHA-256 şifreleme, e-posta doğrulama kodu ile kayıt, şifre sıfırlama ve KVKK onay süreci içerir.
* **Rol Bazlı Yönetici Paneli:** Demografik analiz grafikleri, canlı destek talebi mesajlaşma sistemi ve kritik işlem log kayıtları sunar.
* **Dosya Yükleme Güvenliği:** Profil fotoğrafları ve destek talebi eklerinde boyut, uzantı ve dosya başlığı (magic-byte) doğrulaması uygular.

---

## 🛠️ Kullanılan Teknolojiler

* **Backend:** C#, ASP.NET Core MVC, Entity Framework Core
* **Veritabanı:** Microsoft SQL Server
* **Frontend:** Razor Views, HTML5, CSS3, Bootstrap 5, JavaScript, Chart.js, SweetAlert2
* **Kütüphaneler:** ClosedXML (Excel), html2canvas & jsPDF (PDF)

---

## 📸 Ekran Görüntüleri

### Ana Sayfa Site Tanıtım Videosu
<img width="1135" height="801" alt="Ekran görüntüsü 2026-12-10 101733" src="https://github.com/user-attachments/assets/dd28a12b-5cba-43c4-94bb-6a6499f09489" />

### Kullanıcı Paneli
<img width="1917" height="625" alt="Ekran görüntüsü 2026-12-10 101847" src="https://github.com/user-attachments/assets/855acba5-ad19-41b6-9146-2da5ae918c57" />

### Finansal Rapor ve Grafikler
<img width="1601" height="917" alt="Ekran görüntüsü 2026-12-10 104847" src="https://github.com/user-attachments/assets/05e9f372-771a-4fc0-a098-52754399f35b" />
<img width="1595" height="597" alt="Ekran görüntüsü 2026-12-10 104854" src="https://github.com/user-attachments/assets/4d068b4a-73e9-4099-b16a-f07429973085" />
<img width="1586" height="762" alt="Ekran görüntüsü 2026-12-10 104901" src="https://github.com/user-attachments/assets/63755385-8c89-4a4f-9934-a2fd700e3637" />

### Yönetici Paneli
<img width="1917" height="1031" alt="Ekran görüntüsü 2026-12-10 102005" src="https://github.com/user-attachments/assets/8fdf0b15-259d-4fdd-8fd0-16de19fa99b9" />
