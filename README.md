# 🕵️ CepDedektifi

**CepDedektifi**, kişisel dijital aboneliklerinizi (Netflix, Spotify, bulut depolama, spor salonu vb.) takip etmenizi ve aylık toplam harcamalarınızın hangi kategorilere gittiğini görsel olarak analiz etmenizi sağlayan bir **C# Windows Forms** masaüstü uygulamasıdır.
---

## Özellikler

- **MSSQL Veritabanı Bağlantısı:** Tüm veriler `Microsoft.Data.SqlClient` kullanılarak MSSQL veritabanında (`CepDedektifiDB`) saklanır.
- **CRUD İşlemleri:** Abonelik ekleme (`INSERT`), listeleme (`SELECT`), güncelleme (`UPDATE`) ve silme (`DELETE`).
- **Dinamik Filtreleme:** Kategoriye ve aktif/pasif durumuna göre anlık sorgulama.
- **GDI+ Pasta Grafiği:** Aktif aboneliklerin kategori bazlı harcama dağılımı `System.Drawing` (`FillPie`, `DrawPie`, `DrawString`) kullanılarak dinamik pasta grafiği ve renkli açıklamalar (legend) halinde çizilir.
- **Tarih Takibi:** Her abonelik için `DateTimePicker` ile **Başlangıç Tarihi** ve **Bitiş Tarihi** kontrolü.
- **Formlar Arası Veri Transferi:** Yeni ekleme ve düzenleme işlemleri `AbonelikFormu` üzerinden `ShowDialog()` ve `public` özellikler aracılığıyla ana forma (`Form1`) aktarılır.
- **Hata Yönetimi:** Tüm veritabanı işlemleri `try-catch-finally` (`SqlException` ve `Exception`) blokları ile güvenli şekilde yönetilir; GDI+ ve SQL nesneleri bellek sızıntısını önlemek için `using` ve `Dispose()` ile temizlenir.

---

## Kullanılan Teknolojiler ve Kütüphaneler

- **Dil / Framework:** C# (.NET 8.0 Windows Forms)
- **Veritabanı:** Microsoft SQL Server (LocalDB / SQLEXPRESS)
- **Kütüphaneler:**
  - `Microsoft.Data.SqlClient`
  - `System.Drawing` (GDI+)
  - `System.Windows.Forms`

---

## Kurulum ve Çalıştırma

1. Depoyu bilgisayarınıza indirin:
   ```bash
   git clone [https://github.com/aysehumabayrak-art/cepDedektifi.git](https://github.com/aysehumabayrak-art/cepDedektifi.git)
