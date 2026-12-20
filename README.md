# Dream Kingdom Resort Boutique Hotel — Otel Rezervasyon ve Yönetim Sistemi

**Ders:** BGY203 / YBS223 – Nesne Tabanlı Programlama (Final Projesi)  
**Öğrenci:** Veysel Kaan Düman — **Okul No:** 25905009  
**Öğretim Elemanı:** Dr. Öğr. Üyesi Tohid YOUSEFİ  
**GitHub Repository:** https://github.com/veyselduman/25905009_VeyselKaanDuman_HotelManagementSystem

---

## 1. Proje Açıklaması ve Amacı
**Dream Kingdom Resort Boutique Hotel**, Muğla'nın doğayla iç içe bir tepesinde konumlanan, tepenin eteğinden zirvesine doğru yükseldikçe manzara ve donanım ayrıcalıklarının arttığı 4 katmanlı özgün bir butik otel yönetim sistemidir. Muğla'nın **13 ilçesi** otelin 13 benzersiz odasını temsil eder:

| Tepe Katı | Oda Türü | Odalar (Muğla İlçeleri) | Temel Ayrıcalıklar |
| :--- | :--- | :--- | :--- |
| **Kat 4 (Zirve)** | Zirve Kral Dairesi (`SummitRoyal`) | **Bodrum (401)** | Sonsuzluk havuzu, 360° panoramik manzara, jakuzi, şömine, odaya kahvaltı dahil |
| **Kat 3 (Üst Teras)** | VIP Teras Süit (`VipTerrace`) | **Fethiye (301), Marmaris (302), Datça (303), Köyceğiz (304)** | Özel havuz/jakuzi, panoramik manzara, geniş teras, odaya kahvaltı dahil |
| **Kat 2 (Orta Yamaç)** | Yamaç Konfor (`HillsideComfort`) | **Milas (201), Seydikemer (202), Ortaca (203), Dalaman (204)** | Havuz erişimi, jakuzi, klima, doğa manzarası, kahvaltı dahil |
| **Kat 1 (Giriş Kotu)** | Bahçe Giriş (`GardenEntry`) | **Menteşe (101), Yatağan (102), Ula (103), Kavaklıdere (104)** | Ekonomik segment; manzara ve odaya kahvaltı dahil değildir (ek hizmetle alınabilir) |

Uygulama; **OOP ilkeleri** (Kapsülleme, Kalıtım, Çok Biçimlilik, Soyutlama, Interface), **5 SOLID prensibi**, generic bellek içi koleksiyonlar (`List<T>`, `InMemoryRepository<T>`) ve **Delegate / Event** mekanizması üzerine inşa edilmiştir.

## 2. Temel Özellikler ve Uygulama Modülleri
1. **Ana Sayfa (Dashboard):** Dinamik 6 KPI kartı, 4 katmanlı tepe haritası ve `Delegate/Event` tabanlı canlı işlem günlüğü.
2. **Oda Türü Yönetimi:** 4 tepe katmanı ve imkan bayrakları için CRUD işlemleri.
3. **Oda Yönetimi:** 13 Muğla ilçe odası için CRUD, **kat 1–4 sınırı**, benzersiz oda numarası ve benzersiz oda adı (*"Bu isimde oda mevcut."*), sayı/noktalama kısıtlaması, **Oda Türü / Durum filtreleme**, **fiyat/kat/ad sıralama** ve aktif kaydı olan odanın silinmesinin engellenmesi.
4. **Müşteri Yönetimi:** `Person` (abstract) → `Customer` ve `VipCustomer` (%10 indirimli) alt sınıfları, sadeleştirilmiş hızlı kayıt formu, ad/soyadda sayı ve noktalama engeli, telefon/e-posta/kimlik doğrulama ve müşteri rezervasyon geçmişi.
5. **Rezervasyon Yönetimi:** Tarih aralığına göre yalnızca müsait odaların listelenmesi, tarih çakışması engeli, kapasite kontrolü, `IPricingStrategy` ile polimorfik ücret hesabı (**Standart**, **VIP %10**, **1 Haftalık / 7+ gece %10**, **1 Aylık / 30+ gece %25**) ve iptal işlemi.
6. **Check-in / Check-out:** Onaylı rezervasyona giriş (`Stay` kaydı + oda `Dolu`), aktif konaklamalara ek hizmet ücreti (ör. *Odaya Kahvaltı*), çıkışta toplam/kalan tutar gösterimi, ileri tarihli onaylı rezervasyon varsa odanın otomatik `Rezerve` durumuna alınması.
7. **Ödeme / Ücret Takibi:** `Ödenmedi`, `Kısmi Ödendi`, `Tam Ödendi` durumları; **Kredi Kartı** için 16 haneli (aynı rakamlardan oluşmayan) kart no + 3 haneli CVV, **Nakit** için elden ödeme, **Hesaptan Gönderme (Havale/EFT)** için benzersiz hesap numarası doğrulaması.
8. **Raporlama:** Tarih aralığına göre rezervasyonlar, oda durum dağılımı, oda türüne göre gelir özeti (LINQ) ve tek tıkla **HTML Rapor Dışa Aktarma**.

## 3. Kullanılan Teknolojiler ve Geliştirme Ortamı
- **Dil & Platform:** C# / .NET 8.0 (`net8.0-windows`)
- **Arayüz:** Windows Forms (WinForms)
- **IDE:** Visual Studio 2022
- **Veri Yönetimi:** Bellek içi generic koleksiyonlar (`List<T>`, `InMemoryRepository<T>`) ve LINQ
- **Sürüm Kontrolü:** Git ve GitHub (Private Repository)

## 4. Başlangıç Kayıtları ve İlk Açılış Ayarları
Uygulama ilk açıldığında `SeedDataLoader.cs` bellek içi koleksiyonlara otomatik olarak 4 tepe katmanı oda türünü, Muğla'nın 13 ilçesini temsil eden 13 odayı, 5 örnek müşteriyi (2 VIP, 3 Standart), 5 örnek rezervasyonu (1 haftalık %10 indirimli rezervasyon dâhil), 2 aktif konaklamayı ve 3 farklı yöntemle (Kart, Havale/EFT, Elden Nakit) alınmış örnek ödemeleri yükler.

## 5. Çalıştırma Adımları
### A) Hazır Çalıştırılabilir Dosya (.exe) ile Doğrudan Çalıştırma
1. `02_Application/Release/` klasörüne gidin.
2. **`DreamKingdomResort.exe`** dosyasına çift tıklayın (bağımsız `win-x64` paketidir; harici .NET kurulumu gerektirmez).

### B) Visual Studio ile Kaynak Koddan Çalıştırma
1. `01_SourceCode/HotelManagementSystem.sln` dosyasını Visual Studio 2022 ile açın.
2. Üst menüden **Release** veya **Debug** seçip **F5 (Start)** tuşuna basın.

## 6. Proje Klasör ve Dosya Yapısı
```text
25905009_VeyselKaanDuman_HotelManagementSystem.zip
├── 01_SourceCode/
│   ├── HotelManagementSystem.sln
│   └── HotelManagementSystem/
│       ├── Forms/          # MainForm, ThemeHelper ve 8 modül ekranı (*Control.cs)
│       ├── Models/         # Person (abstract), Customer, VipCustomer, Room, RoomType, Reservation, Stay, Payment
│       ├── Interfaces/     # IEntity, IRepository<T>, IPricingStrategy, IActivityNotifier ve servis arayüzleri
│       ├── Services/       # InMemoryRepository<T>, PricingStrategies ve 7 iş kuralı servisi
│       ├── Helpers/        # BusinessRuleException, ValidationHelper, ActivityNotifier, HtmlReportExporter, SeedDataLoader
│       └── Program.cs      # Composition Root (Dependency Injection)
├── 02_Application/
│   └── Release/
│       └── DreamKingdomResort.exe
├── 03_Report/
│   └── Proje_Raporu.pdf
├── 04_GitHub/
│   └── Repository_Link.txt
├── screenshots/            # Uygulama ekran görüntüleri (01_dashboard.png - 08_reports.png)
└── README.md
```

## 7. Uygulama Akış Adımları (Kullanım Senaryosu)

Uygulamanın baştan sona ilerleyişi aşağıda oklarla gösterilmiştir. Her adım ana ekran (Dashboard) üzerinden ilgili modüle geçilerek yapılır.

```text
[1] Uygulama Açılır (SeedDataLoader örnek kayıtları yükler)
        │
        ▼
[2] Ana Sayfa (Dashboard): toplam/müsait/dolu oda, müşteri, aktif rezervasyon, günlük giriş-çıkış
        │
        ▼
[3] Oda Türü Yönetimi ──► [4] Oda Yönetimi (kat 1–4, benzersiz no/ad, filtre-sıralama)
        │
        ▼
[5] Müşteri Yönetimi (Standart / VIP kaydı, doğrulama)
        │
        ▼
[6] Rezervasyon: müşteri seç ──► tarih aralığı seç ──► müsait odalar listelenir
        │                                   │
        │                     çakışma / kapasite / geçersiz tarih ──► hata mesajı (işlem durur)
        ▼
    Ücret hesabı (IPricingStrategy: Standart | VIP %10 | 7+ gece %10 | 30+ gece %25)
        │
        ▼
    Rezervasyon Onaylandı (durum: Onaylı)  ──► [İptal edilirse: Rezervasyon İptal, oda Müsait]
        │
        ▼
[7] Check-in: Stay kaydı oluşur ──► Oda durumu: Dolu
        │
        ▼
[8] Konaklama sırasında ek hizmet eklenir (ör. Odaya Kahvaltı)
        │
        ▼
[9] Check-out: toplam ve kalan tutar gösterilir ──► Oda durumu: Müsait (ileri tarihli rezervasyon varsa Rezerve)
        │
        ▼
[10] Ödeme: Kredi Kartı | Nakit | Havale/EFT ──► Ödenmedi → Kısmi Ödendi → Tam Ödendi
        │
        ▼
[11] Raporlama: tarih aralığı rezervasyonları, oda durum dağılımı, tür bazlı gelir ──► HTML dışa aktarma
```

Aynı akışın Mermaid diyagramı (GitHub üzerinde otomatik görüntülenir):

```mermaid
flowchart TD
    A[Uygulama Açılışı<br/>Örnek kayıtlar yüklenir] --> B[Ana Sayfa Dashboard]
    B --> C[Oda Türü Yönetimi] --> D[Oda Yönetimi]
    B --> E[Müşteri Yönetimi]
    D --> F[Rezervasyon]
    E --> F
    F --> G{Tarih, kapasite ve<br/>çakışma kontrolü}
    G -- Geçersiz --> H[Hata mesajı]
    H --> F
    G -- Uygun --> I[Ücret hesabı<br/>Standart / VIP / 7+ / 30+ gece]
    I --> J[Rezervasyon Onaylandı]
    J -- İptal --> K[İptal edildi, oda Müsait]
    J --> L[Check-in<br/>Stay oluşur, oda Dolu]
    L --> M[Ek hizmet ekleme]
    M --> N[Check-out<br/>Oda Müsait]
    N --> O[Ödeme<br/>Kart / Nakit / Havale]
    O --> P[Raporlama ve HTML dışa aktarma]
```

## 8. Uygulama Ekran Görüntüleri

### 1. Ana Sayfa (Dashboard) ve 4 Katmanlı Muğla Tepe Yerleşimi
![1 - Dashboard](screenshots/01_dashboard.png)

### 2. Oda Türü Yönetimi (4 Tepe Katmanı ve İmkan Bayrakları)
![2 - Oda Türü Yönetimi](screenshots/02_room_types.png)

### 3. Oda Yönetimi (Oda Türü Filtreleme, Sıralama ve Kat 1–4 Sınırı)
![3 - Oda Yönetimi](screenshots/03_rooms.png)

### 4. Müşteri Yönetimi (Sade Hızlı Kayıt & Standart/VIP Segmenti)
![4 - Müşteri Yönetimi](screenshots/04_customers.png)

### 5. Rezervasyon Yönetimi (1 Haftalık %10 / 1 Aylık %25 Polimorfik Fiyatlandırma)
![5 - Rezervasyon Yönetimi](screenshots/05_reservations.png)

### 6. Check-in / Check-out ve Ek Hizmet Yönetimi
![6 - Check-In / Check-Out](screenshots/06_checkinout.png)

### 7. Ödeme / Ücret Takibi (Kredi Kartı, Nakit, Havale/EFT ve Tahsilat Geçmişi)
![7 - Ödeme Yönetimi](screenshots/07_payments.png)

### 8. Raporlama (3 Dinamik LINQ Raporu ve HTML Dışa Aktarma)
![8 - Raporlar](screenshots/08_reports.png)

**Genel akış:** Ana Sayfa ➜ Oda Türü Yönetimi ➜ Oda Yönetimi ➜ Müşteri Yönetimi ➜ Rezervasyon ➜ Check-in / Check-out ➜ Ödeme / Ücret Takibi ➜ Raporlama

### Adım 1: Ana Sayfa (Dashboard)
Uygulama açılır; toplam/müsait/dolu oda, müşteri, aktif rezervasyon ve günlük giriş/çıkış sayıları ile 4 katlı tepe haritası görülür. Soldaki menüden modüllere geçilir.



&lt;p align=&quot;center&quot;&gt;&lt;b&gt;⬇️ Sonraki adım: Oda Türü Yönetimi ⬇️&lt;/b&gt;&lt;/p&gt;

### Adım 2: Oda Türü Yönetimi
4 tepe katmanına ait oda türleri (Zirve Kral Dairesi, VIP Teras Süit, Yamaç Konfor, Bahçe Giriş), taban gecelik ücretleri ve dahil olan imkan bayrakları yönetilir.



&lt;p align=&quot;center&quot;&gt;&lt;b&gt;⬇️ Sonraki adım: Oda Yönetimi ⬇️&lt;/b&gt;&lt;/p&gt;

### Adım 3: Oda Yönetimi
Odalar türe ve duruma göre filtrelenir, fiyat/kat/ada göre sıralanır; oda eklenir, güncellenir veya (aktif kaydı yoksa) silinir.



&lt;p align=&quot;center&quot;&gt;&lt;b&gt;⬇️ Sonraki adım: Müşteri Yönetimi ⬇️&lt;/b&gt;&lt;/p&gt;

### Adım 4: Müşteri Yönetimi
Standart veya VIP müşteri kaydedilir; telefon, e-posta ve kimlik doğrulanır, müşterinin rezervasyon geçmişi görüntülenir.



&lt;p align=&quot;center&quot;&gt;&lt;b&gt;⬇️ Sonraki adım: Rezervasyon Oluşturma ⬇️&lt;/b&gt;&lt;/p&gt;

### Adım 5: Rezervasyon Oluşturma
Müşteri ve tarih aralığı seçilir, yalnızca o tarihlerde müsait odalar listelenir. Kapasite ve çakışma kontrol edilir; toplam ücret (VIP / 1 haftalık / 1 aylık indirim dahil) hesaplanıp rezervasyon onaylanır.



&lt;p align=&quot;center&quot;&gt;&lt;b&gt;⬇️ Sonraki adım: Check-in / Check-out ⬇️&lt;/b&gt;&lt;/p&gt;

### Adım 6: Check-in / Check-out
Onaylı rezervasyon için giriş yapılır (konaklama kaydı oluşur, oda Dolu olur). Ek hizmet eklenebilir; çıkışta toplam ve kalan tutar görülür, oda tekrar uygun duruma alınır.



&lt;p align=&quot;center&quot;&gt;&lt;b&gt;⬇️ Sonraki adım: Ödeme / Ücret Takibi ⬇️&lt;/b&gt;&lt;/p&gt;

### Adım 7: Ödeme / Ücret Takibi
Rezervasyonların ödeme durumları (`Ödenmedi`, `Kısmi Ödendi`, `Tam Ödendi`) izlenir; Kredi Kartı (16 hane + CVV), Elden Nakit veya Hesaptan Gönderme (Havale/EFT) yöntemleriyle tahsilat kaydı oluşturulup tahsilat geçmişinde listelenir.



&lt;p align=&quot;center&quot;&gt;&lt;b&gt;⬇️ Sonraki adım: Raporlama ⬇️&lt;/b&gt;&lt;/p&gt;

### Adım 8: Raporlama
Tarih aralığına göre rezervasyonlar, oda durum dağılımı ve oda türüne göre gelir özeti görüntülenir; rapor HTML olarak dışa aktarılabilir.


