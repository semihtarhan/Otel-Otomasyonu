# Nocturnia · Otel Yönetim Sistemi (PMS)

Nocturnia, C# ve Windows Forms ile yazılmış, verilerini PostgreSQL veritabanında tutan bir **otel yönetim sistemidir
(Hotel Property Management System, PMS)**. Tek bir masaüstü uygulaması içinde iki ayrı kullanıcı deneyimi sunar:

- **Personel paneli:** resepsiyon, kat hizmetleri, müdür ve yönetici rolleri için rezervasyon, giriş/çıkış (check-in /
  check-out), folio ve ödeme, oda, kat hizmetleri, hizmet kataloğu, personel, rapor ve ayar ekranları.
- **Misafir portalı:** misafirin kendi hesabını açıp müsait oda araması, rezervasyon talebi oluşturması, konaklama
  sırasında otel hizmeti istemesi ve hesabını (folio) görmesi.

Hemen çalıştırmak için: [Kurulum ve Çalıştırma Rehberi](#9-kurulum-ve-çalıştırma-rehberi).

Bu belge projenin teknik dokümantasyonudur; dosya ve sınıf adları gerçek proje dosyalarıdır. Bulunmayan veya eksik özellikler [Projenin Mevcut Durumu ve Sınırlamalar](#13-projenin-mevcut-durumu-ve-sınırlamalar)
bölümünde açıkça belirtilmiştir.

> Ad hakkında: Uygulamanın, projenin ve namespace'lerin adı **Nocturnia**'dır. Veritabanı adı (`darknet_pms`) ve demo
> e-postalarının uzantısı (`@darknet.local`) geliştirmenin ilk adından kalmıştır; bu bir hata değildir.

---

## İçindekiler

1. [Proje Tanıtımı](#1-proje-tanıtımı)
2. [Proje Özellikleri](#2-proje-özellikleri)
3. [Kullanılan Teknolojiler](#3-kullanılan-teknolojiler)
4. [Sistem Mimarisi](#4-sistem-mimarisi)
5. [Klasör ve Dosya Yapısı](#5-klasör-ve-dosya-yapısı)
6. [Veritabanı Tasarımı](#6-veritabanı-tasarımı)
7. [Formlar ve Kullanıcı Arayüzü](#7-formlar-ve-kullanıcı-arayüzü)
8. [Önemli İş Akışları](#8-önemli-iş-akışları)
9. [Kurulum ve Çalıştırma Rehberi](#9-kurulum-ve-çalıştırma-rehberi)
10. [Kullanıcı Girişi ve Güvenlik](#10-kullanıcı-girişi-ve-güvenlik)
11. [Hata Yönetimi ve Veri Doğrulama](#11-hata-yönetimi-ve-veri-doğrulama)
12. [Test ve Doğrulama](#12-test-ve-doğrulama)
13. [Projenin Mevcut Durumu ve Sınırlamalar](#13-projenin-mevcut-durumu-ve-sınırlamalar)
14. [Teknik Terimler Sözlüğü](#14-teknik-terimler-sözlüğü)
---

## 1. Proje Tanıtımı

### 1.1. Amaç ve çözülen problem

Küçük ve orta ölçekli bir otelde rezervasyonlar, odaların temizlik durumu, misafirin harcamaları ve ödemeleri çoğu
zaman ayrı defterlerde veya tablolarda tutulur. Bu durum şu sorunlara yol açar:

- Aynı odanın aynı tarihlere iki kez satılması (çift rezervasyon),
- Misafir çıkış yaparken borcunun yanlış hesaplanması veya ödenmemiş borçla çıkış yapılması,
- Çıkıştan sonra odanın temizlenip temizlenmediğinin bilinmemesi,
- Kimin hangi işlemi yaptığının izlenememesi.

Nocturnia bu işlemleri tek bir veritabanında toplar ve kuralları hem uygulama kodunda hem de veritabanı
kısıtlarında uygular. Örneğin çakışan rezervasyon, PostgreSQL'in `EXCLUDE` kısıtıyla veritabanı seviyesinde de
engellenir.

### 1.2. Hedef kullanıcılar

| Kullanıcı | Sistemdeki rolü | Ne yapar? |
|---|---|---|
| Misafir | `Guest` | Hesap açar, oda arar, rezervasyon talebi verir, konaklarken hizmet ister, hesabını görür |
| Resepsiyonist | `Receptionist` | Rezervasyon, check-in/check-out, folio, ödeme, misafir kaydı, hizmet siparişleri |
| Kat hizmetleri personeli | `Housekeeping` | Temizlik görevlerini ilerletir |
| Müdür | `Manager` | Resepsiyonun yaptıkları + oda, hizmet kataloğu, personel, raporlar, temizlik görevi atama |
| Yönetici | `Admin` | Müdürün yaptıkları + ayarlar (rezervasyon onay modu), yönetici/müdür hesabı açma |

### 1.3. Temel kullanım senaryosu

1. Misafir giriş ekranındaki **Misafir Kaydı** sekmesinden hesap açar ve misafir portalına girer.
2. **Oda Ara** ekranında tarih ve kişi sayısı girip müsait odaları görür, bir odayı seçip rezervasyon talebi verir.
3. Ayarlara göre talep ya otomatik onaylanır ya da **Onay Bekliyor** durumunda resepsiyona düşer.
4. Resepsiyon talebi onaylar. Giriş günü **Giriş / Çıkış** ekranından check-in yapar: oda **Dolu** olur, misafire
   folio (hesap) açılır ve konaklama ücreti folio'ya yazılır.
5. Misafir konaklarken portaldan hizmet ister (oda servisi, spa vb.). Resepsiyon teslim edince ücret folio'ya eklenir.
6. Çıkışta resepsiyon ödemeyi alır (nakit veya simüle kart). Bakiye sıfırlanınca check-out yapılır: folio kapanır,
   oda **Temizlikte** durumuna geçer ve kat hizmetleri için temizlik görevi açılır.
7. Temizlik tamamlanıp müdür kontrol edince oda tekrar **Müsait** olur.

### 1.4. Eğitim ve yazılım geliştirme açısından amaç

Proje bir Görsel Programlama dersi dönem projesi olarak geliştirilmiştir. Öğretilen başlıca konular:

- Visual Studio Designer ile Windows Forms arayüzü tasarlamak (Form, UserControl, olay/event yapısı),
- Formu, iş kurallarını ve veri erişimini ayrı katmanlara ayırmak,
- İlişkisel veritabanı tasarlamak (birincil/yabancı anahtar, kısıtlar, indeksler),
- Parametreli SQL ile güvenli veri erişimi, transaction ile tutarlı veri değişikliği,
- `async/await` ile arayüzü dondurmadan veritabanı işlemi yapmak,
- Kimlik doğrulama, rol tabanlı yetkilendirme ve parola hash'leme.

### 1.5. Özet özellik listesi

- Rol tabanlı giriş (5 rol) ve misafir self-servis kaydı
- Müsait oda arama, rezervasyon oluşturma, onay/ret, iptal, "gelmedi" işaretleme
- Çakışan rezervasyonun veritabanı seviyesinde engellenmesi
- Check-in / check-out (tek transaction)
- Folio (misafir hesabı), hizmet ücreti ekleme, kısmi/tam ödeme, folio dökümü yazdırma
- Misafir hizmet talebi → resepsiyon teslimi → folio'ya otomatik ücret
- Oda ve oda kategorisi yönetimi, oda durumları (Müsait/Dolu/Temizlikte/Bakımda)
- Kat hizmetleri görev akışı (Kirli → Temizleniyor → Temiz → Kontrol Edildi)
- Personel hesabı yönetimi
- 6 sekmeli raporlar (tahsilat, doluluk, rezervasyon durumları, hizmet kullanımı, misafirler, işlem kayıtları)
- Her önemli işlemin `audit_logs` tablosuna kaydı
- Koyu temalı, tamamen Visual Studio Designer ile düzenlenebilir arayüz

---

## 2. Proje Özellikleri

Bu bölümde her özellik için amaç, ekran, kullanıcı işlemleri, akış, görevli sınıflar, etkilenen tablolar ve durum
verilmiştir. "Durum" sütunundaki **Tamamlandı** ifadesi, özelliğin kodda uçtan uca bulunduğu ve servis katmanında
otomatik testlerle denendiği anlamına gelir (bkz. [Test ve Doğrulama](#12-test-ve-doğrulama)). Arayüzün kendisi
Windows üzerinde elle denenmelidir.

### 2.1. Giriş, kayıt ve oturum

| | |
|---|---|
| **Amaç** | Kullanıcıyı doğrulamak ve rolüne uygun pencereyi açmak |
| **Ekran** | `Forms/Auth/AuthForm` (Giriş Yap / Misafir Kaydı sekmeleri) |
| **Kullanıcı ne yapar?** | E-posta ve parola ile giriş yapar; misafir ise ad, soyad, e-posta, telefon, parola ile hesap açar |
| **Nasıl çalışır?** | `AuthService.LoginAsync` e-postayı doğrular, kullanıcıyı `users` tablosundan okur, parolayı `PasswordHasher.Verify` (BCrypt) ile kontrol eder, rolüne göre `guests` veya `employees` profilini bulur ve `SessionContext.Start` ile oturumu başlatır |
| **Sınıflar** | `AuthForm`, `AuthService`, `UserRepository`, `GuestRepository`, `EmployeeRepository`, `PasswordHasher`, `SessionContext`, `Validator` |
| **Tablolar** | Okuma: `users`, `roles`, `guests`, `employees`. Kayıtta yazma: `users`, `guests`. Her ikisinde: `audit_logs` |
| **Durum** | Tamamlandı. Parola sıfırlama ("şifremi unuttum") yoktur |

`Program.cs` giriş başarılı olunca misafir için `GuestShellForm`, personel için `StaffShellForm` açar. **Çıkış Yap**
butonuna basılırsa oturum temizlenir ve giriş ekranı tekrar gösterilir.

### 2.2. Gösterge panelleri (Dashboard)

| | |
|---|---|
| **Amaç** | Otelin veya misafirin anlık durumunu tek bakışta göstermek |
| **Ekran** | Personel: `Views/Staff/StaffDashboardView` · Misafir: `Views/Guest/GuestDashboardView` |
| **Personel paneli** | 12 metrik kartı (toplam/müsait/dolu/temizlikte/bakımda oda, bugünkü giriş ve çıkışlar, aktif ve onay bekleyen rezervasyon, doluluk oranı, bugünkü ve bu ayki tahsilat) ve her oda için renkli bir oda kutucuğu (`RoomTileControl`) |
| **Misafir paneli** | Aktif rezervasyon sayısı, onay bekleyen talep sayısı, açık bakiye; sıradaki konaklamanın oda fotoğrafı, tarihleri, durumu ve tutarı; Oda Ara / Rezervasyonlarım / Otel Hizmetleri / Hesabım kısayol butonları |
| **Sınıflar** | `ReportService.GetDashboardStatsAsync`, `ReportRepository`, `RoomService.GetRoomsAsync`, `ReservationService.GetMyReservationsAsync`, `FolioService.GetMyFoliosAsync`, `MetricCardControl` |
| **Tablolar** | Yalnızca okuma: `rooms`, `reservations`, `payments`, `folios`, `folio_charges` |
| **Durum** | Tamamlandı (yalnızca görüntüleme) |

### 2.3. Oda ve oda kategorisi yönetimi

| | |
|---|---|
| **Amaç** | Odaları ve kategori (Standard/Deluxe/Suite) fiyatlarını yönetmek |
| **Ekran** | `Views/Staff/RoomManagementView` (menüde **Odalar**), `Forms/Modals/RoomEditorModal`, `Forms/Modals/RoomTypeEditorModal` |
| **Kullanıcı ne yapar?** | Yeni oda ekler, odayı düzenler (numara, kategori, kat, kapasite, odaya özel fiyat, aktiflik), odayı bakıma alır veya müsait yapar, kategori adını/açıklamasını/fiyatını/kapasitesini düzenler |
| **Nasıl çalışır?** | `RoomService.SaveRoomAsync` alanları doğrular ve `rooms` tablosuna INSERT/UPDATE yapar. `RoomService.ChangeStatusAsync` durum geçiş kurallarını uygular (dolu odanın durumu elle değiştirilemez, bakım durumunu yalnızca müdür/yönetici değiştirir, açık temizlik görevi varsa oda elle müsait yapılamaz) |
| **Fiyat kuralı** | Odanın özel fiyatı varsa o, yoksa kategori fiyatı kullanılır (`Room.EffectiveNightlyRate`) |
| **Tablolar** | `rooms`, `room_types`, `housekeeping_tasks` (okuma), `audit_logs` |
| **Durum** | Tamamlandı. **Yeni kategori ekleme yoktur**; yalnızca mevcut kategoriler düzenlenir (`RoomRepository.UpdateTypeAsync` yalnızca UPDATE yapar). Oda silme yoktur, oda "pasif" yapılarak satıştan kaldırılır |

### 2.4. Misafir yönetimi

| | |
|---|---|
| **Amaç** | Resepsiyonun misafir kartlarını yönetmesi |
| **Ekran** | `Views/Staff/GuestManagementView` (menüde **Misafirler**), `Forms/Modals/GuestEditorModal` |
| **Kullanıcı ne yapar?** | Ad, telefon veya e-postaya göre arar; yeni misafir ekler; misafiri düzenler; seçili misafirin konaklama geçmişini görür; seçili misafir için doğrudan rezervasyon oluşturur |
| **Nasıl çalışır?** | `GuestService.SearchAsync` `ILIKE` ile parametreli arama yapar (en fazla 500 kayıt). `GuestService.SaveGuestAsync` sisteme giriş hesabı **olmayan** misafir kaydı açar veya günceller |
| **Tablolar** | `guests`, `reservations` (geçmiş için okuma), `audit_logs` |
| **Durum** | Tamamlandı. Misafir silme yoktur |

Misafir kendi profilini `Views/Guest/GuestProfileView` (**Profilim**) ekranından günceller (ad, soyad, telefon) ve
parolasını değiştirir. E-posta bu ekranda değiştirilemez.

### 2.5. Rezervasyon yönetimi

| | |
|---|---|
| **Amaç** | Rezervasyonların oluşturulması ve yaşam döngüsünün yönetimi |
| **Ekranlar** | Personel: `ReservationManagementView` (**Rezervasyonlar**), `CreateReservationModal`, `ReservationDetailModal`. Misafir: `RoomListingView` (**Oda Ara**), `RoomDetailsModal`, `MyReservationsView` (**Rezervasyonlarım**) |
| **Kullanıcı ne yapar?** | Personel: duruma, tarih aralığına, misafir adı veya oda numarasına göre filtreler; yeni rezervasyon oluşturur; talepleri onaylar/reddeder; detayda iptal, gelmedi, check-in yapar. Misafir: müsait oda arar, rezervasyon yapar, kendi rezervasyonlarını görür ve iptal eder |
| **Nasıl çalışır?** | `ReservationService.CreateAsync`: tarih/kişi kontrolü (`ReservationRules.ValidateStay`), oda aktif mi, bakımda mı, kapasite yeterli mi, tarihler boş mu kontrol edilir. Fiyat ve toplam tutar rezervasyona **kopya (snapshot)** olarak yazılır. Personelin oluşturduğu rezervasyon doğrudan **Onaylandı**, misafirinki ayara göre **Onaylandı** veya **Onay Bekliyor** olur |
| **Durum geçişleri** | `ReservationRules.AllowedTransitions` sözlüğünde tanımlıdır (bkz. [8.3](#83-rezervasyon-durum-makinesi)) |
| **Tablolar** | `reservations`, `rooms`, `guests`, `app_settings` (onay modu), `audit_logs` |
| **Durum** | Tamamlandı. **Rezervasyon tarihini veya odasını değiştirme (güncelleme) yoktur**; iptal edip yeniden oluşturmak gerekir |

### 2.6. Check-in ve check-out

| | |
|---|---|
| **Amaç** | Misafirin otele girişini ve çıkışını kayda geçirmek |
| **Ekran** | `Views/Staff/CheckInOutView` (**Giriş / Çıkış**): "Bugün gelecekler" ve "Konaklayanlar" listeleri. Check-in ayrıca `ReservationDetailModal` içinden de yapılabilir |
| **Check-in** | `FrontDeskService.CheckInAsync`: rezervasyon onaylı olmalı, giriş günü gelmiş olmalı, oda fiziksel olarak **Müsait** olmalı. Tek transaction içinde rezervasyon **Konaklıyor**, oda **Dolu** olur, `folios` tablosuna folio açılır, konaklama ücreti `folio_charges` tablosuna yazılır |
| **Check-out** | `FrontDeskService.CheckOutAsync`: folio bakiyesi **0** olmalı. Tek transaction içinde rezervasyon **Çıkış Yaptı**, bekleyen hizmet talepleri iptal, folio **Kapalı**, oda **Temizlikte** (bakımdaysa bakımda kalır) olur ve `housekeeping_tasks` tablosuna temizlik görevi açılır |
| **Tablolar** | `reservations`, `rooms`, `folios`, `folio_charges`, `service_orders`, `housekeeping_tasks`, `audit_logs` |
| **Durum** | Tamamlandı. Erken check-in ve bakiye varken check-out reddedilir |

### 2.7. Folio, hizmet ücreti ve ödeme

| | |
|---|---|
| **Amaç** | Konaklayan misafirin borç-alacak hesabını tutmak |
| **Ekranlar** | `PaymentManagementView` (**Folio ve Ödeme**), `FolioSummaryModal`, `AddChargeModal`, `TakePaymentModal`, `FolioPanel` bileşeni; misafir için `GuestFolioView` (**Hesabım (Folio)**) |
| **Kullanıcı ne yapar?** | Açık folio'ları listeler, folio'ya hizmet ücreti ekler, nakit veya simüle kartla kısmi/tam ödeme alır, folio dökümünü yazdırır |
| **Bakiye** | Saklanmaz; her seferinde `toplam ücretler − başarılı ödemeler` olarak hesaplanır (`FolioRepository.GetBalanceAsync`) |
| **Ödeme kuralları** | `PaymentService.TakePaymentAsync`: folio satırı `FOR UPDATE` ile kilitlenir, tutar bakiyeyi aşamaz, en fazla 2 ondalık basamak olur, kapalı folio'ya ödeme alınmaz. Her ödeme penceresi bir `idempotency_key` (GUID) üretir; çift tıklama aynı ödemeyi iki kez kaydetmez. Reddedilen kart denemesi **Failed** olarak kaydedilir, bakiyeyi düşürmez |
| **Kart** | Gerçek kart bilgisi alınmaz. Kart ödemesi yalnızca "Onaylandı / Reddedildi" seçimiyle simüle edilir |
| **Yazdırma** | `FolioSummaryModal.btnPrint_Click` `PrintDialog` + `PrintDocument` ile metin tabanlı döküm yazdırır (PDF için Windows'un "Microsoft Print to PDF" yazıcısı seçilebilir) |
| **Tablolar** | `folios`, `folio_charges`, `payments`, `services`, `audit_logs` |
| **Durum** | Tamamlandı. **İade (refund) ve ödeme iptali yoktur** |

### 2.8. Hizmet kataloğu ve hizmet talepleri

| | |
|---|---|
| **Amaç** | Otelin sattığı ek hizmetleri tanımlamak ve misafir taleplerini folio'ya bağlamak |
| **Ekranlar** | Personel: `ServiceManagementView` (**Hizmet Kataloğu**), `ServiceEditorModal`, `ServiceOrdersView` (**Hizmet Siparişleri**). Misafir: `GuestServicesView` (**Otel Hizmetleri**), `ServiceRequestModal`, `ServiceCardControl` |
| **Kullanıcı ne yapar?** | Müdür hizmet ekler/düzenler (ad, açıklama, fiyat, satışta mı). Konaklayan misafir hizmet kartındaki **Talep Et** ile miktar ve not girerek talep gönderir, bekleyen talebini iptal edebilir. Resepsiyon talebi **Teslim Edildi · Folio'ya Yaz** ile teslim eder veya iptal eder |
| **Nasıl çalışır?** | `ServiceOrderService.RequestAsync` misafirin **Konaklıyor** durumundaki rezervasyonunun açık folio'sunu bulur ve fiyatı talep anındaki değeriyle kaydeder. `DeliverAsync` tek transaction içinde `folio_charges` kaydı açar ve talebi bu kayda bağlar; aynı talep iki kez teslim edilemez |
| **Tablolar** | `services`, `service_orders`, `folios`, `folio_charges`, `audit_logs` |
| **Durum** | Tamamlandı. Talep yalnızca konaklama sırasında verilebilir |

### 2.9. Kat hizmetleri (Housekeeping)

| | |
|---|---|
| **Amaç** | Check-out sonrası ve elle açılan temizlik görevlerini takip etmek |
| **Ekran** | `Views/Staff/HousekeepingView` (**Kat Hizmetleri**) |
| **Kullanıcı ne yapar?** | Görevleri listeler ("Yalnızca açık görevler"), seçili görevi **Sonraki Adım** ile ilerletir. Müdür/yönetici ayrıca görevi personele **Ata**r ve seçtiği oda için **Görev Aç**ar |
| **Durum akışı** | Kirli → Temizleniyor → Temiz → Kontrol Edildi (`HousekeepingService.NextStatus`). Son adımı (kontrol) yalnızca müdür/yönetici yapar; kontrol edilince oda **Temizlikte** ise **Müsait** olur |
| **Kurallar** | Kat görevlisi yalnızca kendisine atanmış veya atanmamış görevleri görür; atanmamış görevi ilerletince görev ona atanır. Bir odanın aynı anda tek açık görevi olabilir (`ux_housekeeping_open_task`). Dolu odaya görev açılamaz |
| **Tablolar** | `housekeeping_tasks`, `rooms`, `employees`, `audit_logs` |
| **Durum** | Tamamlandı |

### 2.10. Personel ve yetki yönetimi

| | |
|---|---|
| **Amaç** | Personel hesaplarını ve rollerini yönetmek |
| **Ekran** | `Views/Staff/EmployeeManagementView` (**Personel**), `Forms/Modals/EmployeeEditorModal` |
| **Kullanıcı ne yapar?** | Yeni personel ekler (ad, soyad, telefon, e-posta, rol, işe giriş tarihi, aktiflik, parola), düzenler, parolasını sıfırlar (parola alanı doluysa) |
| **Kurallar** | Müdür yalnızca Resepsiyonist ve Kat Hizmetleri rolü atayabilir; Yönetici tüm personel rollerini atayabilir (`EmployeeService.AssignableRoles`). Kişi kendi hesabını pasifleştiremez veya rolünü değiştiremez. Yeni hesapta parola zorunludur |
| **Tablolar** | `users`, `employees`, `roles`, `audit_logs` |
| **Durum** | Tamamlandı. Personel silme yoktur; pasif yapılan personel giriş yapamaz |

### 2.11. Raporlama

| | |
|---|---|
| **Amaç** | Yönetime dönemsel özet bilgi vermek |
| **Ekran** | `Views/Staff/ReportsView` (**Raporlar**), 6 sekme |
| **Sekmeler** | Tahsilat (günlük nakit/kart/toplam), Doluluk (günlük dolu oda / satılabilir oda), Rezervasyonlar (duruma göre sayı ve tutar), Hizmet kullanımı, Misafirler (konaklama sayısı, gece, harcama), İşlem kayıtları (son 300 audit kaydı) |
| **Nasıl çalışır?** | Tarih aralığı seçilip **Raporu Getir**'e basılır; `ReportService` aralığı doğrular (bitiş başlangıçtan önce olamaz, en fazla 1 yıl) ve `ReportRepository` içindeki SQL sorgularını çalıştırır |
| **Tablolar** | Yalnızca okuma: `payments`, `reservations`, `rooms`, `services`, `folio_charges`, `folios`, `guests`, `audit_logs`, `users` |
| **Durum** | Tamamlandı. Rapor sonuçları ekranda gösterilir; **Excel/PDF dışa aktarma yoktur** |

### 2.12. Ayarlar

| | |
|---|---|
| **Amaç** | Misafir rezervasyonlarının nasıl onaylanacağını belirlemek |
| **Ekran** | `Views/Staff/SettingsView` (**Ayarlar**, yalnızca Yönetici) |
| **Seçenekler** | Otomatik onay (misafir rezervasyonu hemen **Onaylandı**) veya Personel onayı (misafir talebi **Onay Bekliyor**) |
| **Tablolar** | `app_settings` (`ReservationApprovalMode` anahtarı), `audit_logs` |
| **Durum** | Tamamlandı. Başka ayar yoktur |

### 2.13. İşlem kaydı (Audit log)

Rezervasyon, check-in/out, ödeme, oda, misafir, personel, hizmet ve ayar değişikliklerinin tamamı
`ServiceBase.AuditAsync` ile, değişikliği yapan transaction'ın içinde `audit_logs` tablosuna yazılır. Parola veya kart
bilgisi bu tabloya yazılmaz. Kayıtlar **Raporlar > İşlem kayıtları** sekmesinde görülür.

### 2.14. Görseller (isteğe bağlı)

`Theme/AppImages.cs` uygulama klasöründeki `Resources/` altından görselleri okur:

| Klasör / dosya | Nerede görünür | Durum |
|---|---|---|
| `Resources/Rooms/Standard.jpg`, `Deluxe.jpg`, `Suite.jpg` | Oda kartları, oda detayı, misafir panelindeki sıradaki konaklama | Dosyalar projede **mevcut** |
| `Resources/Services/Restaurant.jpg`, `SpaPool.jpg`, `RoomService.jpg`, `Laundry.jpg`, `Parking.jpg`, `Minibar.jpg` | Misafir hizmet kartlarının üstü | Dosyalar projede **mevcut** (780×390) |
| `Resources/Logo/logo.png` | Giriş ekranının sol paneli ve menünün üstü | Dosya projede **mevcut** (şeffaf arka planlı, yatay) |
| `Resources/Logo/nocturnia.ico` | Uygulama (.exe) ve pencere simgesi | Dosya projede **mevcut** (16–256 px) |

Dosya silinirse veya yeni bir hizmet/oda kategorisi eklenip görseli konmazsa uygulama hata vermez; oda kartında
kategoriye göre çizilmiş bir görsel, hizmet kartında görselsiz sade kart, logo yerine "NOCTURNIA" yazısı gösterilir.
Yeni bir hizmetin görseli, adındaki harf ve rakamlarla adlandırılır ("Spa & Pool" → `SpaPool.jpg`).

---

## 3. Kullanılan Teknolojiler

| Teknoloji | Sürüm | Ne için kullanılıyor? | Nerede tanımlı? |
|---|---|---|---|
| C# | .NET 10 ile gelen sürüm | Uygulamanın programlama dili | Tüm `.cs` dosyaları |
| .NET | 10 (`net10.0-windows`) | Çalışma ortamı ve temel kütüphaneler | `Nocturnia/Nocturnia.csproj` |
| Windows Forms | .NET 10 ile gelir | Masaüstü arayüz (formlar, butonlar, tablolar) | `<UseWindowsForms>true</UseWindowsForms>` |
| PostgreSQL | 14 veya üzeri önerilir | İlişkisel veritabanı | `Nocturnia/SQL/schema.sql` |
| `btree_gist` (PostgreSQL eklentisi) | PostgreSQL ile gelir | Çakışan rezervasyonu engelleyen `EXCLUDE` kısıtı | `schema.sql` başı |
| Npgsql | 10.0.4 (NuGet) | C# kodundan PostgreSQL'e bağlanıp SQL çalıştırmak | `Nocturnia.csproj` |
| BCrypt.Net-Next | 4.2.1 (NuGet) | Parolaları geri döndürülemez şekilde hash'lemek | `Nocturnia.csproj`, `Helpers/PasswordHasher.cs` |
| System.Text.Json | .NET ile gelir | `appsettings.json` dosyasını okumak | `Helpers/AppConfig.cs` |
| System.Drawing.Printing | .NET ile gelir | Folio dökümünü yazdırmak | `Forms/Modals/FolioSummaryModal.cs` |
| Segoe UI / Segoe MDL2 Assets | Windows ile gelir | Yazı tipi ve menü ikonları (ek ikon kütüphanesi yok) | Designer dosyaları |
| Visual Studio Designer | Visual Studio 2022/2026 | Formları sürükle-bırak ile tasarlamak | Tüm `*.Designer.cs` dosyaları |
**Kullanılmayanlar:** Entity Framework veya başka bir ORM, Dapper, bağımlılık enjeksiyonu (DI) paketi, DevExpress /
Telerik / Guna / MaterialSkin gibi UI kütüphaneleri, xUnit/NUnit gibi test çatıları, web API. Projede yalnızca iki NuGet
paketi vardır: Npgsql ve BCrypt.Net-Next.

### Neden bu teknolojiler?

- **C# + Windows Forms:** Dersin konusu görsel programlamadır. Windows Forms, Visual Studio Designer ile formun
  sürükle-bırak tasarlanmasına, butona çift tıklayınca olay metodunun oluşmasına izin verir. Otel resepsiyonu gibi
  masaüstünde çalışan bir uygulama için uygundur.
- **PostgreSQL:** Ücretsiz ve güçlü bir ilişkisel veritabanıdır. Projede özellikle `EXCLUDE USING gist` kısıtı
  kullanıldı: "aynı oda için tarih aralıkları çakışamaz" kuralı tek bir satırla veritabanına yazılabiliyor. Bu özellik
  birçok veritabanında yoktur.
- **Npgsql (ORM yerine):** SQL'in ne yaptığını açıkça görmek ve öğrenmek için ORM kullanılmadı. Bütün sorgular
  repository sınıflarında, parametreli olarak yazıldı.
- **BCrypt:** Parolanın kendisi değil, tuzlanmış (salt) ve yavaş hesaplanan bir hash'i saklanır. Veritabanı ele
  geçirilse bile parolalar doğrudan okunamaz.

---

## 4. Sistem Mimarisi

### 4.1. Genel yapı

Nocturnia **tek projeli (monolitik) bir masaüstü uygulamasıdır** ve kodu klasörlere ayrılmış **katmanlı mimari**
ile düzenlenmiştir. MVC veya MVVM kullanılmaz. Katmanlar ayrı projeler değil, aynı projedeki klasörlerdir:

| Katman | Klasör | Görevi | Neyi bilmez? |
|---|---|---|---|
| Arayüz (Sunum) | `Forms`, `Views`, `Controls`, `Theme` | Kullanıcıdan veri alır, sonucu gösterir, olayları (Click, Load) karşılar | SQL yazmaz, iş kuralı uygulamaz |
| İş mantığı | `Services` | Doğrulama, yetki, durum geçişleri, transaction, audit log, hata mesajları | Hangi formdan çağrıldığını bilmez |
| Veri erişim | `Data/Repositories`, `Data/Database` | Parametreli SQL çalıştırır, satırları nesnelere çevirir | İş kuralı içermez |
| Model | `Models/Entities`, `Models/DTOs`, `Models/Enums` | Veriyi taşıyan sınıflar | Veritabanını veya arayüzü bilmez |
| Yardımcılar | `Helpers` | Oturum, parola hash, doğrulama, loglama, ayar okuma, biçimlendirme | |

```mermaid
flowchart TD
    U["Kullanıcı"] --> F["Formlar ve ekranlar<br/>Forms/ · Views/ · Controls/"]
    F -->|"_services.X.MetotAsync()"| A["AppServices<br/>(tüm servislerin kapsayıcısı)"]
    A --> S["Servisler<br/>Services/*Service.cs<br/>doğrulama · yetki · transaction · audit"]
    S --> R["Repository'ler<br/>Data/Repositories/*Repository.cs<br/>parametreli SQL"]
    R --> D["Db yardımcı sınıfı<br/>Data/Database/Db.cs"]
    S --> C["DbConnectionFactory<br/>NpgsqlDataSource (bağlantı havuzu)"]
    D --> P[("PostgreSQL<br/>darknet_pms")]
    C --> P
    S -.-> H["Helpers<br/>SessionContext · Validator · PasswordHasher · ErrorLogger"]
    F -.->|"Ui.RunAsync ile hata gösterimi"| H
```

### 4.2. Uygulamanın başlangıç süreci

Uygulama `Nocturnia/Program.cs` içindeki `Main` metodundan başlar:

1. `ApplicationConfiguration.Initialize()` ile Windows Forms ayarları yapılır, kültür `tr-TR` olarak ayarlanır.
2. Yakalanmamış hatalar için `Application.ThreadException` ve `AppDomain.UnhandledException` olaylarına log yazan
   metotlar bağlanır.
3. `AppConfig.LoadConnectionString()` uygulama klasöründeki `appsettings.json` dosyasından bağlantı cümlesini okur.
   Dosya yoksa Türkçe bir uyarı gösterilir ve uygulama kapanır.
4. `DbConnectionFactory` (bağlantı havuzu) ve `AppServices` (bütün servisler) **bir kez** oluşturulur.
5. Döngü başlar: `AuthForm` modal olarak açılır. Giriş başarılıysa misafir için `GuestShellForm`, personel için
   `StaffShellForm` `Application.Run` ile açılır. Kullanıcı **Çıkış Yap** derse oturum temizlenir ve döngü başa
   döner; pencereyi kapatırsa uygulama biter.

```mermaid
flowchart TD
    M["Program.Main"] --> CFG{"appsettings.json<br/>okunabildi mi?"}
    CFG -->|Hayır| ERR["Uyarı: Yapılandırma eksik<br/>uygulama kapanır"]
    CFG -->|Evet| SRV["DbConnectionFactory + AppServices oluşturulur"]
    SRV --> AUTH["AuthForm.ShowDialog()"]
    AUTH -->|"İptal / kapatıldı"| END["Uygulama biter"]
    AUTH -->|"Giriş başarılı"| ROLE{"Session.IsGuest?"}
    ROLE -->|Evet| GS["GuestShellForm<br/>(misafir portalı)"]
    ROLE -->|Hayır| SS["StaffShellForm<br/>(personel paneli)"]
    GS --> OUT{"Çıkış Yap'a mı<br/>basıldı?"}
    SS --> OUT
    OUT -->|Evet| AUTH
    OUT -->|"Hayır, pencere kapandı"| END
```

### 4.3. Formlar arasındaki ilişki

- **Kabuk (shell) formlar:** `StaffShellForm` ve `GuestShellForm` sol menü + üst başlık + içerik paneli içerir.
  Menü butonuna tıklanınca (`btnMenuX_Click`) ilgili ekran (`UserControl`) oluşturulur ve `ShowView` metodu ile
  `pnlContent` paneline yerleştirilir. Önceki ekran kapatılır (`Dispose`).
- **Ekranlar (View):** `Views/Staff` ve `Views/Guest` altındaki `UserControl` sınıflarıdır. Kendi başlarına pencere
  değildir; kabuk formun içinde görünür.
- **Modallar:** `Forms/Modals` altındaki `Form` sınıflarıdır, `ShowDialog(this)` ile açılır. Kayıt başarılı olursa
  `DialogResult.OK` döner; çağıran ekran bunu görünce listesini yeniler.
- **Misafir ekranları arası geçiş:** `GuestDashboardView` içindeki kısayol butonları `FindForm()` ile kabuk formu
  bulup `GuestShellForm.ShowRooms()`, `ShowMyReservations()`, `ShowHotelServices()`, `ShowFolio()` metotlarını çağırır;
  bu metotlar ilgili menü butonunun `PerformClick()` metodunu çalıştırır.

### 4.4. Formlar arası veri aktarımı

Veri, **kurucu (constructor) parametreleriyle** aktarılır. Örnekler:

- `new ReservationDetailModal(_services, reservationId)` → hangi rezervasyonun açılacağı
- `new TakePaymentModal(_services, folioId, balance)` → folio ve kalan bakiye
- `new CreateReservationModal(_services, guestId)` → misafir ekranından açılırsa misafir önceden seçili gelir
- `new RoomDetailsModal(_services, room, checkIn, checkOut, guests)` → misafirin seçtiği oda ve tarihler

Her ekran ve modalın ayrıca parametresiz bir kurucusu vardır; Visual Studio Designer formu açarken bunu kullanır.

Giriş yapmış kullanıcının bilgisi `SessionContext` nesnesindedir ve `AppServices.Session` üzerinden her yerden okunur.

### 4.5. İş mantığının yeri

Bütün iş kuralları `Services` klasöründeki sınıflardadır. Her servis `ServiceBase` sınıfından türer. `ServiceBase`
şunları sağlar:

- `RequireRole(...)`, `RequireGuestId()`: yetki kontrolü
- `WithConnectionAsync(...)`: okuma işlemleri için bağlantı açıp kapatma
- `InTransactionAsync(...)`: yazma işlemlerini tek transaction içinde çalıştırma; hata olursa `RollbackAsync`
- `Translate(PostgresException)`: veritabanı kısıt ihlallerini Türkçe mesaja çevirme
- `AuditAsync(...)`: işlem kaydı yazma

Veritabanı gerektirmeyen saf kurallar (tarih kontrolü, izinli durum geçişleri) `Services/ReservationRules.cs` içindedir.

### 4.6. Veri erişimi ve bağlantı yönetimi

- `Data/Database/DbConnectionFactory.cs`: Uygulama boyunca **tek** bir `NpgsqlDataSource` tutar. Bu, Npgsql'in bağlantı
  havuzudur. Bağlantı zaman aşımı 5 saniye, komut zaman aşımı 30 saniyedir.
- Her servis metodu işi için `Db.OpenAsync()` ile bağlantı alır ve `await using` sayesinde iş bitince bağlantıyı
  havuza geri verir. Uzun süre açık tutulan global bir bağlantı yoktur.
- `Data/Database/Db.cs`: `QueryAsync`, `QuerySingleAsync`, `ExecuteAsync`, `ScalarAsync` metotları komut oluşturur ve
  **değerleri her zaman `Parameters.AddWithValue` ile parametre olarak** ekler.
- `Data/Repositories/*Repository.cs`: Her tablo grubu için SQL'ler. Örneğin `RoomRepository.GetAvailableAsync` müsait
  odaları, `FolioRepository.GetBalanceAsync` bakiyeyi hesaplar.

### 4.7. Katmanlar arası iletişim örneği: "Ödemeyi Kaydet" butonu

```mermaid
sequenceDiagram
    actor R as Resepsiyonist
    participant M as TakePaymentModal
    participant UI as Ui.RunAsync
    participant PS as PaymentService
    participant FR as FolioRepository
    participant PR as PaymentRepository
    participant DB as PostgreSQL
    R->>M: btnSave_Click (Ödemeyi Kaydet)
    M->>M: btnSave.Enabled = false
    M->>UI: RunAsync(...)
    UI->>PS: TakePaymentAsync(folioId, tutar, yöntem, kartSonucu, idempotencyKey)
    PS->>PS: RequireRole(FrontDesk), tutar kontrolü
    PS->>DB: BEGIN
    PS->>FR: GetByIdAsync(forUpdate: true)
    FR->>DB: SELECT ... FOR UPDATE
    PS->>PR: GetByIdempotencyKeyAsync
    PS->>FR: GetBalanceAsync
    PS->>PR: InsertAsync(payment)
    PR->>DB: INSERT INTO payments ...
    PS->>DB: INSERT INTO audit_logs ...
    PS->>DB: COMMIT
    PS-->>M: PaymentResult
    M->>R: "… tahsil edildi" mesajı, DialogResult.OK
```

### 4.8. Sınıfların görev dağılımı (özet)

| Sınıf | Görev |
|---|---|
| `Program` | Başlangıç, hata yakalama, giriş/kabuk döngüsü |
| `AppServices` | Bütün servis nesnelerini bir kez oluşturan basit kapsayıcı (DI paketi yerine) |
| `SessionContext` | Giriş yapmış kullanıcının kimliği, rolü, misafir/personel profil numarası |
| `ServiceBase` | Servislerin ortak altyapısı (yetki, transaction, hata çevirisi, audit) |
| `AuthService` | Giriş, misafir kaydı, parola değiştirme, çıkış |
| `ReservationService` / `ReservationRules` | Rezervasyon oluşturma, onay, ret, iptal, gelmedi; durum kuralları |
| `FrontDeskService` | Check-in, check-out, gelecekler ve konaklayanlar listesi |
| `FolioService` / `PaymentService` | Folio özeti, hizmet ücreti ekleme / ödeme alma |
| `ServiceOrderService` / `ServiceCatalogService` | Hizmet talepleri / hizmet kataloğu |
| `RoomService` | Oda ve kategori kaydı, müsait oda arama, oda durumu değiştirme |
| `GuestService` | Misafir arama, kayıt, profil, konaklama geçmişi |
| `EmployeeService` | Personel kaydı ve rol atama kuralları |
| `HousekeepingService` | Temizlik görevi akışı |
| `ReportService` | Gösterge paneli ve raporlar |
| `SettingsService` | Rezervasyon onay modu ayarı |
| `Ui` (Controls/Ui.cs) | Arayüz yardımcıları: `RunAsync` (async çağrı + hata mesajı), `Bind` (tabloya veri bağlama), `Confirm/Info/Warn` |
| `ThemeManager` | Koyu tema renk paleti, yazı tipleri, durum renkleri |
| `AppImages` | `Resources/` altından isteğe bağlı görselleri güvenle yükleme |

---

## 5. Klasör ve Dosya Yapısı

```text
Otel-Otomasyonu/                    (depo kök klasörü)
├── Nocturnia.slnx                  Visual Studio çözüm dosyası (3 proje)
├── README.md                       Bu belge
├── .gitignore                      bin/, obj/, appsettings.json, logs/ Git'e girmez
├── Otel-Otomasyonu.csproj          Deponun ilk boş şablonu (Form1.cs ve Program.cs ile); Nocturnia bunu kullanmaz
├── tests/
│   ├── Nocturnia.ScenarioTests/    21 senaryolu iş kuralı testi (konsol uygulaması)
│   │   ├── Program.cs              Senaryolar
│   │   └── ScenarioRunner.cs       Test veritabanını kurma, kontrol ve raporlama altyapısı
│   └── Nocturnia.UiSmoke/          Windows'ta tüm ekranları açıp ekran görüntüsü alan duman testi
└── Nocturnia/                      Uygulama projesi
    ├── Nocturnia.csproj            Proje ayarları ve NuGet paketleri
    ├── Program.cs                  Giriş noktası (Main)
    ├── appsettings.example.json    Bağlantı ayarı şablonu (gerçek appsettings.json Git'e girmez)
    ├── SQL/
    │   ├── schema.sql              Tablolar, kısıtlar, indeksler (tekrar çalıştırılabilir)
    │   └── seed.sql                Örnek başlangıç verisi
    ├── Models/
    │   ├── Entities/               Tablo karşılığı sınıflar (Room, Reservation, Folio, Payment ...)
    │   ├── DTOs/                   Rapor ve özet sınıfları (DashboardStats, FolioSummary, ReportRows)
    │   └── Enums/                  Durum ve rol enum'ları + Türkçe görünen adları (EnumDisplay)
    ├── Data/
    │   ├── Database/               DbConnectionFactory (bağlantı havuzu), Db (komut yardımcıları)
    │   └── Repositories/           13 repository: tablo başına parametreli SQL
    ├── Services/                   17 dosya: iş kuralları, yetki, transaction, audit
    ├── Helpers/                    AppConfig, SessionContext, PasswordHasher, Validator, ErrorLogger,
    │                               DbErrorClassifier, Formatting
    ├── Theme/                      ThemeManager (renk paleti), AppImages (görseller)
    ├── Controls/                   Ui yardımcıları, FolioPanel, SortableBindingList, AccentRole
    │   ├── Shared/                 ShellHeaderControl, MetricCardControl, ReservationSummaryControl
    │   ├── Staff/                  RoomTileControl
    │   └── Guest/                  RoomCardControl, ServiceCardControl
    ├── Forms/
    │   ├── Auth/                   AuthForm (giriş + misafir kaydı)
    │   ├── Shells/                 StaffShellForm, GuestShellForm (ana pencereler)
    │   └── Modals/                 12 açılır pencere (rezervasyon, ödeme, düzenleyiciler ...)
    ├── Views/
    │   ├── Staff/                  12 personel ekranı (UserControl)
    │   └── Guest/                  6 misafir ekranı (UserControl)
    └── Resources/
        ├── Rooms/                  Standard.jpg, Deluxe.jpg, Suite.jpg
        ├── Services/               Restaurant, SpaPool, RoomService, Laundry, Parking, Minibar (.jpg)
        └── Logo/                   logo.png (yatay logo), nocturnia.ico (uygulama simgesi)
```

Her form, ekran ve bileşen üç dosyadan oluşur: `X.cs` (yazdığımız kod), `X.Designer.cs` (Visual Studio Designer'ın
ürettiği `InitializeComponent`) ve `X.resx` (Designer kaynak dosyası).

### Önemli dosyalar

| Dosya | Neden önemli? |
|---|---|
| `Program.cs` | Uygulamanın başladığı yer; giriş → rol bazlı ana pencere döngüsü |
| `Helpers/AppConfig.cs` | Bağlantı cümlesini `appsettings.json` dosyasından okur |
| `Data/Database/DbConnectionFactory.cs` | Veritabanı bağlantı havuzu |
| `Data/Database/Db.cs` | Bütün SQL komutlarının parametreli oluşturulduğu yer |
| `Services/ServiceBase.cs` | Transaction, rollback, yetki ve Türkçe hata çevirisi |
| `Services/ReservationService.cs` | Rezervasyon oluşturma ve durum değişiklikleri |
| `Services/ReservationRules.cs` | Rezervasyon durum makinesi ve tarih kuralları |
| `Services/FrontDeskService.cs` | Check-in ve check-out |
| `Services/PaymentService.cs` | Ödeme, kilitleme ve çift tahsilat koruması |
| `Controls/Ui.cs` | `RunAsync`: arayüzde bütün hataların kullanıcıya nasıl gösterildiği |
| `Forms/Auth/AuthForm.cs` | Giriş ve kayıt butonları |
| `Forms/Shells/StaffShellForm.cs` | Personel menüsü ve rol bazlı buton gizleme |
| `SQL/schema.sql` | Veritabanının tamamı (15 tablo) |

---

## 6. Veritabanı Tasarımı

Veritabanı PostgreSQL'dir. Şema `Nocturnia/SQL/schema.sql`, örnek veri `Nocturnia/SQL/seed.sql` dosyasındadır.
Şema **15 tablodan** oluşur. Bütün tablolarda birincil anahtar `id BIGINT GENERATED ALWAYS AS IDENTITY` (otomatik artan
sayı) olarak tanımlıdır; tek istisna `app_settings` tablosudur (anahtar `setting_key`). Bütün yabancı anahtarlar
`ON DELETE RESTRICT`'tir: başka kayıtta kullanılan bir kayıt silinemez.

### 6.1. Tablolar

Aşağıdaki tablolarda **Null** sütunu "Evet" ise alan boş bırakılabilir.

#### `roles` · Kullanıcı rolleri

| Kolon | Tip | Null | Varsayılan / Kısıt |
|---|---|---|---|
| id | BIGINT | Hayır | PK, identity |
| name | TEXT | Hayır | UNIQUE; yalnızca `Guest`, `Receptionist`, `Housekeeping`, `Manager`, `Admin` |
| description | TEXT | Evet | |

#### `users` · Giriş hesapları

| Kolon | Tip | Null | Varsayılan / Kısıt |
|---|---|---|---|
| id | BIGINT | Hayır | PK |
| role_id | BIGINT | Hayır | FK → `roles.id` |
| email | TEXT | Hayır | UNIQUE; küçük harf olmalı ve `@` içermeli |
| password_hash | TEXT | Hayır | BCrypt hash'i (parolanın kendisi değil) |
| is_active | BOOLEAN | Hayır | `TRUE` |
| created_at, updated_at | TIMESTAMPTZ | Hayır | `now()` |

#### `guests` · Misafir profilleri

| Kolon | Tip | Null | Varsayılan / Kısıt |
|---|---|---|---|
| id | BIGINT | Hayır | PK |
| user_id | BIGINT | Evet | FK → `users.id`, UNIQUE. **NULL ise** misafirin giriş hesabı yoktur (resepsiyonun açtığı kayıt) |
| first_name, last_name | TEXT | Hayır | Boşluktan oluşamaz (`length(trim(...)) > 0`) |
| phone, email | TEXT | Evet | |
| created_at | TIMESTAMPTZ | Hayır | `now()` |

#### `employees` · Personel profilleri

| Kolon | Tip | Null | Varsayılan / Kısıt |
|---|---|---|---|
| id | BIGINT | Hayır | PK |
| user_id | BIGINT | Hayır | FK → `users.id`, UNIQUE (her personelin bir hesabı vardır) |
| first_name, last_name | TEXT | Hayır | Boş olamaz |
| phone | TEXT | Evet | |
| hire_date | DATE | Hayır | `CURRENT_DATE` |
| is_active | BOOLEAN | Hayır | `TRUE` |

#### `room_types` · Oda kategorileri

| Kolon | Tip | Null | Varsayılan / Kısıt |
|---|---|---|---|
| id | BIGINT | Hayır | PK |
| name | TEXT | Hayır | UNIQUE |
| description | TEXT | Evet | |
| base_nightly_rate | NUMERIC(12,2) | Hayır | `> 0` |
| default_capacity | INT | Hayır | `> 0` |
| is_active | BOOLEAN | Hayır | `TRUE` |

#### `rooms` · Odalar

| Kolon | Tip | Null | Varsayılan / Kısıt |
|---|---|---|---|
| id | BIGINT | Hayır | PK |
| room_number | TEXT | Hayır | UNIQUE |
| room_type_id | BIGINT | Hayır | FK → `room_types.id` |
| floor | INT | Hayır | `>= 0` |
| capacity | INT | Hayır | `> 0` |
| custom_nightly_rate | NUMERIC(12,2) | Evet | NULL ise kategori fiyatı geçerlidir; doluysa `> 0` |
| status | TEXT | Hayır | `'Available'`; yalnızca `Available`, `Occupied`, `Cleaning`, `Maintenance` |
| is_active | BOOLEAN | Hayır | `TRUE` (pasif oda satışa kapalıdır) |

> Odanın durumunda bilerek **"Reserved" yoktur.** Bir odanın belirli tarihlerde dolu olup olmadığı `status`'tan değil,
> `reservations` tablosundan hesaplanır. `status` yalnızca odanın **bugünkü fiziksel** durumunu anlatır.

#### `reservations` · Rezervasyonlar

| Kolon | Tip | Null | Varsayılan / Kısıt |
|---|---|---|---|
| id | BIGINT | Hayır | PK |
| guest_id | BIGINT | Hayır | FK → `guests.id` |
| room_id | BIGINT | Hayır | FK → `rooms.id` |
| check_in_date, check_out_date | DATE | Hayır | `check_out_date > check_in_date` |
| guest_count | INT | Hayır | `> 0` |
| night_count | INT | Hayır | `= check_out_date - check_in_date` |
| nightly_rate_snapshot | NUMERIC(12,2) | Hayır | `> 0`; rezervasyon anındaki fiyatın kopyası |
| total_amount | NUMERIC(12,2) | Hayır | `= night_count * nightly_rate_snapshot` |
| status | TEXT | Hayır | `Pending`, `Confirmed`, `CheckedIn`, `CheckedOut`, `Cancelled`, `Rejected`, `NoShow` |
| created_at | TIMESTAMPTZ | Hayır | `now()` |
| created_by | BIGINT | Hayır | FK → `users.id` (kaydı oluşturan kullanıcı) |

Özel kısıt **`ex_reservation_overlap`**:

```sql
CONSTRAINT ex_reservation_overlap EXCLUDE USING gist (
    room_id WITH =,
    daterange(check_in_date, check_out_date, '[)') WITH &&
) WHERE (status IN ('Confirmed', 'CheckedIn'))
```

Anlamı: **Aynı oda** (`room_id WITH =`) için **tarih aralıkları kesişen** (`&&`) iki **Onaylı/Konaklıyor** rezervasyon
olamaz. `'[)'` aralığın giriş gününü kapsadığını, çıkış gününü kapsamadığını söyler; bu yüzden bir misafirin çıkış
günü başka bir misafir aynı odaya girebilir. `Pending` (onay bekleyen) kayıtlar bu kısıtın dışındadır; onaylanırken
yeniden kontrol edilir. İndeksler: `ix_reservations_guest`, `ix_reservations_status`, `ix_reservations_dates`.

#### `folios` · Misafir hesapları

| Kolon | Tip | Null | Varsayılan / Kısıt |
|---|---|---|---|
| id | BIGINT | Hayır | PK |
| reservation_id | BIGINT | Hayır | FK → `reservations.id`, UNIQUE (rezervasyon başına tek folio) |
| status | TEXT | Hayır | `'Open'`; `Open` veya `Closed` |
| opened_at | TIMESTAMPTZ | Hayır | `now()` |
| closed_at | TIMESTAMPTZ | Evet | `status = 'Closed'` ise dolu olmak zorunda, değilse boş (`ck_folio_closed`) |

#### `services` · Hizmet kataloğu

| Kolon | Tip | Null | Varsayılan / Kısıt |
|---|---|---|---|
| id | BIGINT | Hayır | PK |
| name | TEXT | Hayır | UNIQUE |
| description | TEXT | Evet | |
| unit_price | NUMERIC(12,2) | Hayır | `>= 0` |
| is_active | BOOLEAN | Hayır | `TRUE` (satışta mı) |

#### `folio_charges` · Folio'ya yazılan ücretler

| Kolon | Tip | Null | Varsayılan / Kısıt |
|---|---|---|---|
| id | BIGINT | Hayır | PK |
| folio_id | BIGINT | Hayır | FK → `folios.id` |
| service_id | BIGINT | Evet | FK → `services.id`; konaklama ücretinde NULL, hizmet ücretinde dolu (`ck_charge_service`) |
| charge_type | TEXT | Hayır | `Accommodation` (konaklama) veya `Service` |
| description | TEXT | Hayır | |
| quantity | INT | Hayır | `> 0` |
| unit_price_snapshot | NUMERIC(12,2) | Hayır | `>= 0` |
| total_amount | NUMERIC(12,2) | Hayır | `= quantity * unit_price_snapshot` |
| created_at | TIMESTAMPTZ | Hayır | `now()` |
| created_by | BIGINT | Hayır | FK → `users.id` |

Kısmi benzersiz indeks `ux_folio_single_accommodation`: bir folio'da **yalnızca bir** konaklama satırı olabilir
(çift check-in'e karşı veritabanı koruması).

#### `payments` · Ödemeler

| Kolon | Tip | Null | Varsayılan / Kısıt |
|---|---|---|---|
| id | BIGINT | Hayır | PK |
| folio_id | BIGINT | Hayır | FK → `folios.id` |
| amount | NUMERIC(12,2) | Hayır | `> 0` |
| method | TEXT | Hayır | `Cash` veya `SimulatedCard` |
| status | TEXT | Hayır | `Successful` veya `Failed`; nakit her zaman `Successful` (`ck_cash_always_successful`) |
| idempotency_key | UUID | Hayır | UNIQUE; aynı ödeme isteği iki kez kaydedilemez |
| created_at | TIMESTAMPTZ | Hayır | `now()` |
| processed_by | BIGINT | Hayır | FK → `users.id` |

#### `app_settings` · Uygulama ayarları

| Kolon | Tip | Null | Varsayılan / Kısıt |
|---|---|---|---|
| setting_key | TEXT | Hayır | PK (ör. `ReservationApprovalMode`) |
| setting_value | TEXT | Hayır | |
| updated_at | TIMESTAMPTZ | Hayır | `now()` |
| updated_by | BIGINT | Evet | FK → `users.id` |

#### `housekeeping_tasks` · Temizlik görevleri

| Kolon | Tip | Null | Varsayılan / Kısıt |
|---|---|---|---|
| id | BIGINT | Hayır | PK |
| room_id | BIGINT | Hayır | FK → `rooms.id` |
| reservation_id | BIGINT | Evet | FK → `reservations.id` (check-out'tan açıldıysa dolu) |
| assigned_employee_id | BIGINT | Evet | FK → `employees.id` |
| status | TEXT | Hayır | `'Dirty'`; `Dirty`, `Cleaning`, `Clean`, `Inspected` |
| note | TEXT | Evet | |
| created_at | TIMESTAMPTZ | Hayır | `now()` |
| completed_at | TIMESTAMPTZ | Evet | |

Kısmi benzersiz indeks `ux_housekeeping_open_task`: bir odanın aynı anda tek açık (Inspected olmayan) görevi olabilir.

#### `service_orders` · Misafir hizmet talepleri

| Kolon | Tip | Null | Varsayılan / Kısıt |
|---|---|---|---|
| id | BIGINT | Hayır | PK |
| folio_id | BIGINT | Hayır | FK → `folios.id` |
| service_id | BIGINT | Hayır | FK → `services.id` |
| quantity | INT | Hayır | `1..100` |
| unit_price_snapshot | NUMERIC(12,2) | Hayır | `>= 0`, talep anındaki fiyat |
| note | TEXT | Evet | |
| status | TEXT | Hayır | `'Requested'`; `Requested`, `Delivered`, `Cancelled` |
| requested_by | BIGINT | Hayır | FK → `users.id` |
| created_at | TIMESTAMPTZ | Hayır | `now()` |
| handled_at | TIMESTAMPTZ | Evet | `Requested` değilse dolu olmalı (`ck_order_handled`) |
| handled_by | BIGINT | Evet | FK → `users.id` |
| folio_charge_id | BIGINT | Evet | FK → `folio_charges.id`, UNIQUE; yalnızca `Delivered` iken dolu (`ck_order_delivered_charge`) |

#### `audit_logs` · İşlem kayıtları

| Kolon | Tip | Null | Varsayılan / Kısıt |
|---|---|---|---|
| id | BIGINT | Hayır | PK |
| user_id | BIGINT | Evet | FK → `users.id` |
| action | TEXT | Hayır | ör. `Create`, `CheckIn`, `Payment` |
| entity_type | TEXT | Hayır | ör. `Reservation`, `Folio` |
| entity_id | BIGINT | Evet | |
| description | TEXT | Evet | |
| created_at | TIMESTAMPTZ | Hayır | `now()`; `ix_audit_logs_created` indeksi |

### 6.2. ER diyagramı

```mermaid
erDiagram
    roles ||--o{ users : "rolü"
    users ||--o| guests : "misafir profili"
    users ||--|| employees : "personel profili"
    room_types ||--o{ rooms : "kategorisi"
    guests ||--o{ reservations : "yapar"
    rooms ||--o{ reservations : "için"
    users ||--o{ reservations : "oluşturur"
    reservations ||--o| folios : "hesabı"
    folios ||--o{ folio_charges : "ücretleri"
    services ||--o{ folio_charges : "hizmet ücreti"
    folios ||--o{ payments : "ödemeleri"
    folios ||--o{ service_orders : "talepleri"
    services ||--o{ service_orders : "istenen hizmet"
    folio_charges |o--o| service_orders : "teslimde yazılan ücret"
    rooms ||--o{ housekeeping_tasks : "temizlik"
    reservations |o--o{ housekeeping_tasks : "check-out kaynağı"
    employees |o--o{ housekeeping_tasks : "atanan"
    users |o--o{ audit_logs : "yapan"
    users |o--o{ app_settings : "güncelleyen"

    roles {
        bigint id PK
        text name UK
        text description
    }
    users {
        bigint id PK
        bigint role_id FK
        text email UK
        text password_hash
        boolean is_active
    }
    guests {
        bigint id PK
        bigint user_id FK "UNIQUE, NULL olabilir"
        text first_name
        text last_name
        text phone
        text email
    }
    employees {
        bigint id PK
        bigint user_id FK "UNIQUE"
        text first_name
        text last_name
        date hire_date
        boolean is_active
    }
    room_types {
        bigint id PK
        text name UK
        numeric base_nightly_rate
        int default_capacity
        boolean is_active
    }
    rooms {
        bigint id PK
        text room_number UK
        bigint room_type_id FK
        int floor
        int capacity
        numeric custom_nightly_rate
        text status
        boolean is_active
    }
    reservations {
        bigint id PK
        bigint guest_id FK
        bigint room_id FK
        date check_in_date
        date check_out_date
        int guest_count
        int night_count
        numeric nightly_rate_snapshot
        numeric total_amount
        text status
        bigint created_by FK
    }
    folios {
        bigint id PK
        bigint reservation_id FK "UNIQUE"
        text status
        timestamptz opened_at
        timestamptz closed_at
    }
    services {
        bigint id PK
        text name UK
        numeric unit_price
        boolean is_active
    }
    folio_charges {
        bigint id PK
        bigint folio_id FK
        bigint service_id FK
        text charge_type
        int quantity
        numeric unit_price_snapshot
        numeric total_amount
        bigint created_by FK
    }
    payments {
        bigint id PK
        bigint folio_id FK
        numeric amount
        text method
        text status
        uuid idempotency_key UK
        bigint processed_by FK
    }
    service_orders {
        bigint id PK
        bigint folio_id FK
        bigint service_id FK
        int quantity
        numeric unit_price_snapshot
        text status
        bigint requested_by FK
        bigint handled_by FK
        bigint folio_charge_id FK "UNIQUE"
    }
    housekeeping_tasks {
        bigint id PK
        bigint room_id FK
        bigint reservation_id FK
        bigint assigned_employee_id FK
        text status
    }
    app_settings {
        text setting_key PK
        text setting_value
        bigint updated_by FK
    }
    audit_logs {
        bigint id PK
        bigint user_id FK
        text action
        text entity_type
        bigint entity_id
    }
```

> Diyagramdaki `users ||--|| employees` ilişkisi her personelin bir hesabı olduğunu gösterir; her kullanıcı personel
> değildir (misafir hesapları `guests` ile eşleşir). Bu kural tabloda değil, `AuthService.LoginAsync` içinde
> rol ile profil türü karşılaştırılarak uygulanır.

### 6.3. Örnek veri (seed.sql)

`seed.sql` şunları ekler: 5 rol; her rol için bir demo kullanıcı (`@darknet.local` uzantılı); 4 personel ve 3 misafir
(biri portal hesabına bağlı); 3 oda kategorisi (Standard 2.500 ₺, Deluxe 4.000 ₺, Suite 7.500 ₺); 10 oda
(101-104, 201-204, 301-302; 103 temizlikte, 202 dolu, 204 bakımda); 6 hizmet (Restaurant, Spa & Pool, Room Service,
Laundry, Parking, Minibar); onay modu `StaffApproval`; 202 numaralı odada konaklayan bir misafir (folio bakiyesi
12.700 ₺ ve bekleyen bir minibar talebi), bugün giriş yapacak onaylı bir rezervasyon (101), portal misafiri için
gelecek hafta onay bekleyen bir talep (301) ve 103 numaralı oda için kirli oda görevi. Tarihler `CURRENT_DATE`'e göre
hesaplandığı için demo her gün güncel görünür.

> Demo hesaplarının ortak parolası README'ye bilerek yazılmamıştır. Parola, `seed.sql` dosyasının başındaki
> açıklamada yer alır; demo ortamı dışında bu hesapların parolaları değiştirilmeli veya hesaplar pasifleştirilmelidir.

| Demo e-posta | Rol |
|---|---|
| admin@darknet.local | Yönetici (Admin) |
| manager@darknet.local | Müdür (Manager) |
| resepsiyon@darknet.local | Resepsiyonist (Receptionist) |
| temizlik@darknet.local | Kat Hizmetleri (Housekeeping) |
| misafir@darknet.local | Misafir (Guest, "Ada Örnek") |

### 6.4. Bağlantı nasıl kuruluyor?

1. `Program.Main` → `AppConfig.LoadConnectionString()` uygulama klasöründeki `appsettings.json` dosyasının
   `ConnectionStrings:Default` değerini okur.
2. `new DbConnectionFactory(connectionString)` bir `NpgsqlDataSource` (bağlantı havuzu) oluşturur.
3. Servis metotları `await using var conn = await Db.OpenAsync();` ile havuzdan bağlantı alır; metot bitince bağlantı
   otomatik kapanır (havuza döner).
4. Uygulama kapanırken `Program.Main`'in `finally` bloğu havuzu kapatır.

### 6.5. CRUD işlemleri nasıl yapılıyor?

CRUD (Create, Read, Update, Delete) işlemleri repository sınıflarındaki parametreli SQL ile yapılır.

| İşlem | Nasıl? | Örnek |
|---|---|---|
| **Create (ekleme)** | `INSERT ... RETURNING id` + `Db.ScalarAsync<long>` ile yeni kaydın numarası alınır | `RoomRepository.InsertAsync`, `ReservationRepository.InsertAsync` |
| **Read (okuma)** | `Db.QueryAsync` satırları `Map` metoduyla nesneye çevirir; tek kayıt için `QuerySingleAsync` | `GuestRepository.SearchAsync`, `RoomRepository.GetAvailableAsync` |
| **Update (güncelleme)** | `UPDATE ... WHERE id = @id` + `Db.ExecuteAsync` | `RoomRepository.UpdateAsync`, `ReservationRepository.UpdateStatusAsync` |
| **Delete (silme)** | **Uygulamada fiziksel silme (DELETE) yoktur.** Kayıtlar `is_active = false` (oda, kategori, hizmet, personel) ya da durum değişikliği (rezervasyon `Cancelled`, talep `Cancelled`) ile devre dışı bırakılır | `RoomService.SaveRoomAsync` (pasifleştirme), `ReservationService.CancelAsync` |

Neden silme yok? Bir otelde geçmiş rezervasyon, ödeme ve folio kayıtları muhasebe ve denetim için saklanmalıdır.
Ayrıca bütün yabancı anahtarlar `ON DELETE RESTRICT` olduğu için kullanılan bir kayıt zaten silinemez.

Örnek ekleme kodu (`Data/Repositories/RoomRepository.cs`):

```csharp
public Task<long> InsertAsync(NpgsqlConnection conn, NpgsqlTransaction? tx, Room room) =>
    Db.ScalarAsync<long>(conn, tx, """
        INSERT INTO rooms (room_number, room_type_id, floor, capacity, custom_nightly_rate, status, is_active)
        VALUES (@no, @type, @floor, @cap, @rate, @status, @active) RETURNING id
        """, ("no", room.RoomNumber), ("type", room.RoomTypeId), ("floor", room.Floor), ("cap", room.Capacity),
        ("rate", room.CustomNightlyRate), ("status", room.Status.ToString()), ("active", room.IsActive));
```

### 6.6. Veri bütünlüğü nasıl korunuyor?

Kurallar iki katmanda uygulanır: önce servis katmanında (kullanıcıya anlaşılır mesaj vermek için), sonra veritabanında
(kod atlansa veya iki kullanıcı aynı anda işlem yapsa bile veri bozulmasın diye).

| Koruma | Veritabanında | Kodda |
|---|---|---|
| Çakışan rezervasyon | `ex_reservation_overlap` (EXCLUDE) | `RoomRepository.IsAvailableAsync` |
| Tutarlı tutar ve gece sayısı | `ck_reservation_nights`, `ck_reservation_total`, `ck_charge_total` | `ReservationService.CreateAsync` hesaplar |
| Tek folio, tek konaklama ücreti | `folios.reservation_id UNIQUE`, `ux_folio_single_accommodation` | `FrontDeskService.CheckInAsync` durum kontrolü |
| Çift ödeme | `payments.idempotency_key UNIQUE` | `PaymentService` aynı anahtarı arar |
| Eşzamanlı işlem | `SELECT ... FOR UPDATE` satır kilidi | `GetByIdAsync(..., forUpdate: true)` |
| Hep ya hep hiç | Transaction (`BEGIN/COMMIT/ROLLBACK`) | `ServiceBase.InTransactionAsync` |
| Geçerli değerler | `CHECK` kısıtları (durumlar, pozitif tutarlar) | `Validator`, enum'lar |

### 6.7. Hata durumunda ne oluyor?

`ServiceBase.InTransactionAsync` herhangi bir adımda hata olursa transaction'ı geri alır (`RollbackAsync`), böylece
yarım kalmış değişiklik veritabanına yazılmaz. PostgreSQL kısıt ihlalleri `ServiceBase.Translate` ile Türkçe mesaja
çevrilir (ör. `users_email_key` → "Bu e-posta adresiyle kayıtlı bir hesap zaten var."). Arayüzde `Ui.RunAsync` bu
mesajı uyarı kutusunda gösterir. Ayrıntılar için [Hata Yönetimi](#11-hata-yönetimi-ve-veri-doğrulama) bölümüne bakın.

---

## 7. Formlar ve Kullanıcı Arayüzü

### 7.1. Genel kurallar (bütün ekranlar için geçerli)

Proje klasik bir Visual Studio Windows Forms projesidir. Her form ve ekran Designer'da açılır; Toolbox, Properties ve
Events pencereleri normal çalışır.

- **Taban sınıf yoktur:** ekranlar `UserControl`'den, açılır pencereler (modallar) ve ana pencereler `Form`'dan türer.
  Servislere `_services` alanı ile erişilir.
- **Olaylar Designer'da bağlıdır:** butona çift tıklayınca `btnX_Click(object sender, EventArgs e)` metodu açılır.
  Buton olayları lambda ile gizlenmemiştir, kod `.cs` dosyasındadır.
- **Veri yükleme:** ekranların `Load` olayı (`XView_Load`) ekranın `LoadDataAsync` metodunu çağırır; modallarda `Shown`
  olayı kullanılır. Durum satırı `lblStatus` etiketine yazılır.
- **Standart "Kaydet" akışı** (her modalın `btnSave_Click` metodunda açıkça yazılıdır):
  1. `btnSave.Enabled = false` ile ikinci tıklama engellenir.
  2. `Ui.RunAsync(this, async () => { ... })` içinde ilgili servis metodu çağrılır.
  3. Başarılıysa `DialogResult = DialogResult.OK; Close();` ile pencere kapanır ve çağıran ekran listeyi yeniler.
  4. Hata varsa mesaj gösterilir, pencere açık kalır, buton tekrar etkinleşir.
- **"Vazgeç" butonu** (`btnCancel_Click`) hiçbir şey kaydetmeden `DialogResult.Cancel` ile pencereyi kapatır.
- **Tablolar:** `DataGridView` sütunları Designer'daki "Edit Columns" ile tanımlıdır. Veri `Ui.Bind` ile bağlanır,
  sütun başlığına tıklayınca sıralanır (`SortableBindingList`). Durum sütunlarının rengi `dgvX_CellFormatting`
  metotlarında verilir.
- **Tema:** bütün ekranlar koyu temadadır; renkler Designer'da Properties penceresinde yazılıdır, çalışma anında renk
  çevirisi yapılmaz.
- **Ortak bileşenler (UserControl):** `ShellHeaderControl` (sayfa başlığı ve kullanıcı adı), `MetricCardControl`
  (gösterge kartı), `ReservationSummaryControl` (rezervasyon özeti), `FolioPanel` (folio ücret/ödeme tabloları ve
  toplamlar), `RoomTileControl` (personel panelindeki oda kutucuğu), `RoomCardControl` (misafirin gördüğü oda kartı),
  `ServiceCardControl` (hizmet kartı).
- **Kontrol adları** klasik öneklidir: `btn`, `txt`, `lbl`, `cmb`, `dtp`, `nud`, `chk`, `rdb`, `dgv`, `col`, `pnl`,
  `flp`, `tlp`.

Arayüzde **33 pencere/ekran** vardır: 3 ana form (giriş + 2 kabuk), 12 modal, 12 personel ekranı, 6 misafir ekranı.
Bunlara 7 yeniden kullanılabilir UserControl bileşeni eşlik eder.

### 7.2. Ekran geçiş haritası

```mermaid
flowchart LR
    AUTH["AuthForm<br/>Giriş / Misafir Kaydı"] --> SS["StaffShellForm"]
    AUTH --> GS["GuestShellForm"]

    SS --> SD["Gösterge Paneli"]
    SS --> RM["Rezervasyonlar"]
    SS --> CIO["Giriş / Çıkış"]
    SS --> PM["Folio ve Ödeme"]
    SS --> SO["Hizmet Siparişleri"]
    SS --> GM["Misafirler"]
    SS --> RMV["Odalar"]
    SS --> HK["Kat Hizmetleri"]
    SS --> SC["Hizmet Kataloğu"]
    SS --> EM["Personel"]
    SS --> RP["Raporlar"]
    SS --> ST["Ayarlar"]

    RM --> CRM["CreateReservationModal"]
    RM --> RDM["ReservationDetailModal"]
    CIO --> RDM
    CIO --> FSM["FolioSummaryModal"]
    RDM --> FSM
    PM --> FSM
    PM --> ACM["AddChargeModal"]
    PM --> TPM["TakePaymentModal"]
    FSM --> ACM
    FSM --> TPM
    GM --> GEM["GuestEditorModal"]
    GM --> CRM
    RMV --> REM["RoomEditorModal"]
    RMV --> RTM["RoomTypeEditorModal"]
    SC --> SEM["ServiceEditorModal"]
    EM --> EEM["EmployeeEditorModal"]

    GS --> GD["Ana Sayfa"]
    GS --> RL["Oda Ara"]
    GS --> MR["Rezervasyonlarım"]
    GS --> GSV["Otel Hizmetleri"]
    GS --> GF["Hesabım (Folio)"]
    GS --> GP["Profilim"]
    RL --> RDT["RoomDetailsModal"]
    MR --> RDM
    GSV --> SRM["ServiceRequestModal"]
    GD -.->|kısayollar| RL
    GD -.-> MR
    GD -.-> GSV
    GD -.-> GF
```

### 7.3. Ana formlar

#### `AuthForm` · Giriş ve misafir kaydı (`Forms/Auth`)

- **Amaç:** Kullanıcı girişi ve misafirin kendi hesabını açması. Sol tarafta marka paneli (`pnlBrand`, `pnlBrand_Paint`
  ile çizilir; `Resources/Logo/logo.png` varsa logo çizilir), sağda iki sekme vardır.
- **Kontroller:** `btnLoginTab`, `btnRegisterTab` (sekme butonları), `pnlLogin` (`txtLoginEmail`, `txtLoginPassword`,
  `btnLogin`), `pnlRegister` (`txtFirstName`, `txtLastName`, `txtRegEmail`, `txtPhone`, `txtRegPassword`,
  `txtRegPassword2`, `btnRegister`).
- **Giriş Yap (`btnLogin_Click`):** Buton kilitlenir → `Ui.RunAsync` içinde `AuthService.LoginAsync(e-posta, parola)`
  çağrılır. E-posta biçimi `Validator.Email` ile, parola BCrypt ile kontrol edilir; hesap pasifse veya profil yoksa
  reddedilir. Başarılıysa `DialogResult.OK` ile form kapanır ve `Program.cs` rolüne göre ana pencereyi açar. Hatalıysa
  "E-posta veya parola hatalı." mesajı gösterilir (hangi alanın yanlış olduğu söylenmez), parola alanı seçilir.
- **Hesap Oluştur (`btnRegister_Click`):** `AuthService.RegisterGuestAsync` ad/soyad zorunluluğu, e-posta biçimi,
  parola kuralı (en az 8 karakter, harf ve rakam), parola tekrarı eşleşmesi ve e-postanın daha önce kullanılmamasını
  kontrol eder; tek transaction içinde `users` ve `guests` tablolarına kayıt ekler. Ardından otomatik giriş yapılır,
  "Hesabınız oluşturuldu" mesajı gösterilir ve misafir portalı açılır.
- **Not:** Giriş ekranında demo hesap veya parola bilgisi gösterilmez.

#### `StaffShellForm` · Personel ana penceresi (`Forms/Shells`)

- **Amaç:** Personel için sol menü (`pnlSidebar` > `pnlMenu`), üst başlık (`shellHeader`) ve içerik alanı
  (`pnlContent`).
- **Açılış (`StaffShellForm_Load`):** Logo/simge varsa gösterilir, başlığa kullanıcı adı ve rolü yazılır,
  **rolün açamayacağı menü butonları gizlenir**:

  | Menü butonu | Görünür olduğu roller |
  |---|---|
  | Gösterge Paneli | Herkes |
  | Rezervasyonlar, Giriş / Çıkış, Folio ve Ödeme, Hizmet Siparişleri, Misafirler | Resepsiyonist, Müdür, Yönetici |
  | Odalar, Hizmet Kataloğu, Personel, Raporlar | Müdür, Yönetici |
  | Kat Hizmetleri | Kat Hizmetleri, Müdür, Yönetici |
  | Ayarlar | Yalnızca Yönetici |

- **Menü butonları (`btnMenuX_Click`):** her biri ilgili ekranı oluşturup `ShowView(ekran, buton)` metodunu çağırır.
  `ShowView` seçili butonu altın renkle vurgular, sayfa başlığını değiştirir, eski ekranı `Dispose` eder ve yeni ekranı
  `pnlContent` içine yerleştirir.
- **Çıkış Yap (`btnLogout_Click`):** onay sorulur; `LogoutRequested = true` yapılıp pencere kapatılır, `Program.cs`
  giriş ekranını tekrar açar.
- **Veritabanı ilişkisi:** Doğrudan yoktur; ekranlar kendi servislerini çağırır.

> Menü butonunu gizlemek tek başına güvenlik değildir. Asıl yetki kontrolü her servis metodunun başındaki
> `RequireRole(...)` çağrısındadır.

#### `GuestShellForm` · Misafir ana penceresi (`Forms/Shells`)

- **Menü:** Ana Sayfa, Oda Ara, Rezervasyonlarım, Otel Hizmetleri, Hesabım (Folio), Profilim, Çıkış Yap.
- **Diğer ekranlardan geçiş için** `ShowRooms()`, `ShowMyReservations()`, `ShowHotelServices()`, `ShowFolio()`
  metotlarını sunar (ilgili menü butonunun `PerformClick()` metodunu çalıştırırlar).

### 7.4. Personel ekranları (`Views/Staff`)

#### Gösterge Paneli · `StaffDashboardView`
- **Amaç:** Otelin anlık özetini göstermek.
- **Kontroller:** 12 `MetricCardControl` (ör. `occupancyCard`, `todayCollectionCard`), oda panosu `flpBoard`
  (her oda için `RoomTileControl`), `btnRefresh`.
- **Metotlar:** `LoadDataAsync` → `ReportService.GetDashboardStatsAsync` ve `RoomService.GetRoomsAsync`.
- **Veritabanı:** `ReportRepository.GetDashboardStatsAsync` tek SQL ile oda sayılarını, bugünkü giriş/çıkışları,
  rezervasyon sayılarını ve tahsilatları sayar. Yalnızca okuma.

#### Rezervasyonlar · `ReservationManagementView`
- **Amaç:** Bütün rezervasyonları filtrelemek ve onay bekleyen talepleri işlemek.
- **Kontroller:** `cmbStatus` (durum filtresi), `dtpFrom`/`dtpTo` (tarih aralığı, isteğe bağlı), `txtSearch`
  (misafir adı veya oda numarası), `dgvReservations`.
- **Butonlar:**
  - **Filtrele** (`btnFilter_Click`, ayrıca aramada Enter): `ReservationService.SearchAsync` ile parametreli arama.
  - **Yeni Rezervasyon** (`btnNew_Click`): `CreateReservationModal` açar; OK dönerse liste yenilenir.
  - **Detay** (`btnDetails_Click`, satıra çift tıklama): `ReservationDetailModal` açar.
  - **Onayla** (`btnApprove_Click`): `ReservationService.ApproveAsync`. Giriş tarihi geçmişse, oda bakımdaysa veya tarih
    artık doluysa Türkçe hata verir. Başarılıysa durum satırında "Talep onaylandı."
  - **Reddet** (`btnReject_Click`): onay sorulur → `ReservationService.RejectAsync`.
- **Veritabanı:** `reservations` (UPDATE status), `audit_logs`.

#### Giriş / Çıkış · `CheckInOutView`
- **Amaç:** Günün girişlerini ve konaklayan misafirleri yönetmek.
- **Kontroller:** `dgvArrivals` (giriş tarihi bugün veya geçmiş, çıkışı gelmemiş onaylı rezervasyonlar),
  `dgvInHouse` (konaklayanlar).
- **Butonlar:**
  - **Check-in Yap** (`btnCheckIn_Click`): satır seçilmemişse "Listeden bir rezervasyon seçin." Onay sorulur →
    `FrontDeskService.CheckInAsync`. Başarılıysa "... check-in yaptı. Folio açıldı ve konaklama ücreti yazıldı."
  - **Check-out Yap** (`btnCheckOut_Click`): önce folio özeti okunur. Bakiye varsa "Kalan bakiye ... Folio açılsın mı?"
    sorulur ve `FolioSummaryModal` açılır. Bakiye sıfırsa onay sorulur → `FrontDeskService.CheckOutAsync`.
  - **Detay** (`btnArrivalDetails_Click`): `ReservationDetailModal`.
  - **Folio** (`btnFolio_Click`): konaklayanın `FolioSummaryModal` penceresi.
  - **Yenile.**
- **Veritabanı:** `reservations`, `rooms`, `folios`, `folio_charges`, `service_orders`, `housekeeping_tasks`, `audit_logs`.

#### Folio ve Ödeme · `PaymentManagementView`
- **Amaç:** Açık folio'ların ücret ve ödemelerini yönetmek.
- **Kontroller:** `dgvFolios` (konaklayanlar), sağda `folioPanel` (seçili folio'nun ücretleri, ödemeleri, toplam,
  ödenen, bakiye).
- **Butonlar:** **Hizmet Ekle** (`AddChargeModal`), **Ödeme Al** (`TakePaymentModal`), **Döküm / Yazdır**
  (`FolioSummaryModal`), **Yenile**. Satır değişince (`dgvFolios_SelectionChanged`) `FolioService.GetSummaryAsync`
  ile özet yüklenir.

#### Hizmet Siparişleri · `ServiceOrdersView`
- **Amaç:** Misafirlerin hizmet taleplerini teslim etmek veya iptal etmek.
- **Kontroller:** `chkOpenOnly` ("Yalnızca bekleyenler"), `dgvOrders`.
- **Butonlar:** **Teslim Edildi · Folio'ya Yaz** (`btnDeliver_Click`, satıra çift tıklama da aynı): onay sorulur →
  `ServiceOrderService.DeliverAsync` → "Talep teslim edildi, ücret folio'ya yazıldı." **Talebi İptal Et**
  (`btnCancelOrder_Click`) → `ServiceOrderService.CancelAsync`. İşlenmiş talepte "Bu talep zaten işlenmiş." uyarısı.

#### Misafirler · `GuestManagementView`
- **Amaç:** Misafir kartlarını aramak, eklemek, düzenlemek, geçmişini görmek.
- **Kontroller:** `txtSearch` (Enter ile arar), `dgvGuests`, `dgvHistory` (seçili misafirin rezervasyonları).
- **Butonlar:** **Ara**, **Yeni Misafir** / **Düzenle** (`GuestEditorModal`), **Rezervasyon Oluştur**
  (`CreateReservationModal`, misafir önceden seçili). Satır değişince `GuestService.GetHistoryAsync`.

#### Odalar · `RoomManagementView`
- **Amaç:** Odaları ve oda kategorilerini yönetmek.
- **Kontroller:** `dgvRooms`, `dgvTypes`.
- **Butonlar:** **Yeni Oda** / **Düzenle** (`RoomEditorModal`), **Bakıma Al** ve **Müsait Yap** (onay sorulur →
  `RoomService.ChangeStatusAsync`), **Kategori Düzenle** (`RoomTypeEditorModal`), **Yenile**.

#### Kat Hizmetleri · `HousekeepingView`
- **Amaç:** Temizlik görevlerini ilerletmek ve atamak.
- **Kontroller:** `chkOpenOnly`, `dgvTasks`, `cmbAssignee` (personel), `cmbRoom`, `txtNote`.
- **Butonlar:** **Sonraki Adım** (`btnAdvance_Click` → `HousekeepingService.AdvanceAsync`; buton metni seçili görevin
  bir sonraki durumunu gösterir), **Ata** (`AssignAsync`) ve **Görev Aç** (`CreateTaskAsync`): atama ve görev açma
  alanları müdür/yönetici içindir.

#### Hizmet Kataloğu · `ServiceManagementView`
- **Butonlar:** **Yeni Hizmet**, **Düzenle** (`ServiceEditorModal`), **Yenile**. Liste `ServiceCatalogService.GetAllAsync`
  ile pasif hizmetler dahil gösterilir.

#### Personel · `EmployeeManagementView`
- **Butonlar:** **Yeni Personel**, **Düzenle** (`EmployeeEditorModal`), **Yenile**.

#### Raporlar · `ReportsView`
- **Kontroller:** `dtpFrom`, `dtpTo`, `tabReports` (6 sekme: Tahsilat, Doluluk, Rezervasyonlar, Hizmet kullanımı,
  Misafirler, İşlem kayıtları), her sekmede bir `DataGridView`, `lblSummary` (özet satırı).
- **Butonlar:** **Raporu Getir** (`btnRun_Click`). Sekme değişince (`tabReports_SelectedIndexChanged`) o sekmenin raporu
  yüklenir. Sekme başlıkları koyu temayla `tabReports_DrawItem` metodunda çizilir.

#### Ayarlar · `SettingsView`
- **Kontroller:** `rdbAutomatic`, `rdbStaffApproval`.
- **Buton:** **Kaydet** → `SettingsService.SetApprovalModeAsync` (yalnızca Yönetici) → "Onay modu kaydedildi."

### 7.5. Misafir ekranları (`Views/Guest`)

| Ekran | Amaç ve kontroller | Butonlar ve akış |
|---|---|---|
| **Ana Sayfa** · `GuestDashboardView` | 3 metrik kartı (aktif rezervasyon, onay bekleyen, açık bakiye) ve sıradaki konaklama kutusu (`pnlUpcoming`, oda fotoğrafı `pnlNextImage`) | **Oda Ara**, **Rezervasyonlarım**, **Otel Hizmetleri**, **Hesabım**: kabuk formdaki ilgili menüye geçer |
| **Oda Ara** · `RoomListingView` | `dtpCheckIn` (en erken bugün), `dtpCheckOut`, `nudGuests`, oda kartları `flpCards` | **Müsait Odaları Ara** → `RoomService.SearchAvailableAsync`. Karttaki detay → `RoomDetailsModal`; rezervasyon yapılırsa **Rezervasyonlarım**'a geçilir |
| **Rezervasyonlarım** · `MyReservationsView` | `cmbFilter` (Tümü / Aktif / Geçmiş / İptal-Red), `dgvReservations` | **Detay** (`ReservationDetailModal`), **İptal Et** (onay → `ReservationService.CancelAsync`; yalnızca onay bekleyen veya onaylı), **Yenile** |
| **Otel Hizmetleri** · `GuestServicesView` | `lblStay` (konaklama bilgisi), hizmet kartları (`ServiceCardControl`), `dgvOrders` (taleplerim) | Karttaki **Talep Et** → `ServiceRequestModal`. **Seçili Talebi İptal Et**, **Yenile**. Konaklama yoksa talep butonları pasiftir |
| **Hesabım (Folio)** · `GuestFolioView` | `cmbFolio` (misafirin folio'ları, açık olan önce), `FolioPanel` | Yalnızca görüntüleme; ödeme resepsiyonda yapılır |
| **Profilim** · `GuestProfileView` | Ad, soyad, telefon (e-posta salt okunur); mevcut/yeni/tekrar parola | **Bilgileri Kaydet** → `GuestService.UpdateMyProfileAsync`; **Parolayı Değiştir** → `AuthService.ChangePasswordAsync` (mevcut parola doğrulanır) |

### 7.6. Açılır pencereler (`Forms/Modals`)

| Modal | Kim açar? | Kullanıcının doldurduğu alanlar | Kaydet butonu ve akış |
|---|---|---|---|
| `CreateReservationModal` | Rezervasyonlar, Misafirler | Misafir arama (`txtGuestSearch` + **Ara**), `cmbGuest`, `dtpCheckIn`, `dtpCheckOut`, `nudCount`, **Müsait Odaları Listele** → `cmbRoom`; özet `lblSummaryValue` (gece × fiyat = toplam) | **Rezervasyonu Oluştur**: misafir ve oda seçili değilse uyarı; `ReservationService.CreateAsync` → "Rezervasyon #N oluşturuldu ve onaylandı." Tarih veya kişi sayısı değişince oda listesi temizlenir |
| `ReservationDetailModal` | Rezervasyonlar, Giriş/Çıkış, Rezervasyonlarım | — (`ReservationSummaryControl` ile özet) | Duruma ve role göre görünen butonlar: **Onayla**, **Reddet**, **Check-in**, **Gelmedi**, **İptal Et**, **Folio**, **Kapat**. Örn. **Gelmedi** yalnızca onaylı ve giriş günü gelmiş rezervasyonda görünür |
| `RoomDetailsModal` | Oda Ara (misafir) | — (oda fotoğrafı, özellikler, fiyat) | **Rezervasyon Yap** → `ReservationService.CreateAsync`; onay moduna göre "talebiniz alındı / onaylandı" bilgisi |
| `FolioSummaryModal` | Giriş/Çıkış, Folio ve Ödeme, Rezervasyon detayı | — (`FolioPanel`) | **Hizmet Ekle**, **Ödeme Al**, **Yazdır** (`PrintDialog` + `PrintDocument`), **Kapat** |
| `AddChargeModal` | Folio ve Ödeme, Folio özeti | `cmbService`, `nudQuantity` (toplam canlı hesaplanır) | **Folio'ya Ekle** → `FolioService.AddServiceChargeAsync` |
| `TakePaymentModal` | Folio ve Ödeme, Folio özeti | `nudAmount` (en fazla bakiye), `rdbCash` / `rdbCard`, kart için `rdbCardApproved` / `rdbCardDeclined` | **Ödemeyi Kaydet** → `PaymentService.TakePaymentAsync`. Tekrar ise "zaten kaydedilmişti", kart reddedildiyse uyarı (pencere açık kalır, yeni işlem anahtarı üretilir), başarılıysa "... tahsil edildi" |
| `ServiceRequestModal` | Otel Hizmetleri (misafir) | `nudQuantity`, `txtNote` | **Talep Gönder** → `ServiceOrderService.RequestAsync` |
| `GuestEditorModal` | Misafirler | `txtFirstName`, `txtLastName`, `txtPhone`, `txtEmail` | **Kaydet** → `GuestService.SaveGuestAsync` (ad/soyad zorunlu, e-posta doluysa biçimi kontrol edilir) |
| `RoomEditorModal` | Odalar | `txtNumber`, `cmbType`, `nudFloor`, `nudCapacity`, `chkCustomRate` + `nudCustomRate`, `chkActive` | **Kaydet** → `RoomService.SaveRoomAsync` (numara zorunlu, kategori seçili, kapasite > 0; dolu oda pasifleştirilemez; aynı oda numarası "Bu oda numarası zaten kullanılıyor.") |
| `RoomTypeEditorModal` | Odalar | `txtName`, `txtDescription`, `nudRate`, `nudCapacity`, `chkActive` | **Kaydet** → `RoomService.SaveRoomTypeAsync` (yalnızca mevcut kategoriyi günceller) |
| `ServiceEditorModal` | Hizmet Kataloğu | `txtName`, `txtDescription`, `nudPrice`, `chkActive` | **Kaydet** → `ServiceCatalogService.SaveAsync` (ad zorunlu, fiyat negatif olamaz) |
| `EmployeeEditorModal` | Personel | `txtFirstName`, `txtLastName`, `txtPhone`, `txtEmail`, `cmbRole`, `dtpHire`, `chkActive`, `txtPassword` | **Kaydet** → `EmployeeService.SaveAsync` (yeni hesapta parola zorunlu; rol atama yetkisi kontrol edilir) |

---

## 8. Önemli İş Akışları

### 8.1. Kullanıcı girişi ve ana panele geçiş

```mermaid
flowchart TD
    A["AuthForm: e-posta + parola"] --> B["btnLogin_Click"]
    B --> C["Ui.RunAsync → AuthService.LoginAsync"]
    C --> D{"E-posta biçimi geçerli mi?<br/>(Validator.Email)"}
    D -->|Hayır| X["Uyarı: Geçerli bir e-posta adresi girin."]
    D -->|Evet| E["UserRepository.GetByEmailAsync<br/>SELECT ... WHERE email = @email"]
    E --> F{"Kullanıcı var ve<br/>BCrypt doğrulaması tamam mı?"}
    F -->|Hayır| Y["Uyarı: E-posta veya parola hatalı."]
    F -->|Evet| G{"Hesap aktif mi?"}
    G -->|Hayır| Z["Uyarı: Hesabınız pasif durumda."]
    G -->|Evet| H{"Rol Guest mi?"}
    H -->|Evet| I["GuestRepository.GetByUserIdAsync"]
    H -->|Hayır| J["EmployeeRepository.GetByUserIdAsync<br/>(personel aktif mi?)"]
    I --> K["SessionContext.Start(...)<br/>audit_logs: Login"]
    J --> K
    K --> L["DialogResult.OK → Program.cs"]
    L --> M{"Session.IsGuest"}
    M -->|Evet| N["GuestShellForm"]
    M -->|Hayır| O["StaffShellForm<br/>(rol bazlı menü)"]
```

### 8.2. Rezervasyon oluşturma

Personel `CreateReservationModal` üzerinden, misafir `RoomListingView` → `RoomDetailsModal` üzerinden aynı servis
metodunu (`ReservationService.CreateAsync`) çağırır.

```mermaid
flowchart TD
    A["Tarih + kişi sayısı girilir"] --> B["RoomService.SearchAvailableAsync<br/>RoomRepository.GetAvailableAsync"]
    B --> C["Oda seçilir → Kaydet / Rezervasyon Yap"]
    C --> D["ReservationService.CreateAsync"]
    D --> E["ReservationRules.ValidateStay<br/>çıkış > giriş, giriş ≥ bugün, ≤ 60 gece, kişi ≥ 1"]
    E --> F["BEGIN transaction"]
    F --> G{"Oda aktif, bakımda değil,<br/>kapasite yeterli,<br/>tarihler boş mu?"}
    G -->|Hayır| R["ROLLBACK + Türkçe uyarı"]
    G -->|Evet| H{"Kim oluşturuyor?"}
    H -->|Personel| I["Durum = Confirmed"]
    H -->|Misafir| J{"app_settings onay modu"}
    J -->|Automatic| I
    J -->|StaffApproval| K["Durum = Pending"]
    I --> L["INSERT reservations<br/>fiyat ve toplam snapshot"]
    K --> L
    L --> M{"EXCLUDE kısıtı:<br/>eşzamanlı çakışma var mı?"}
    M -->|Evet| R2["ROLLBACK: 'az önce başka bir misafire verildi'"]
    M -->|Hayır| N["INSERT audit_logs → COMMIT"]
    N --> O["Bilgi mesajı, modal OK ile kapanır"]
```

**Rezervasyon güncelleme:** Rezervasyonun tarihini, odasını veya kişi sayısını değiştiren bir ekran **yoktur**.
Değiştirilebilen tek şey durumudur (onay, ret, iptal, gelmedi, check-in, check-out).

### 8.3. Rezervasyon durum makinesi

`Services/ReservationRules.cs` içindeki `AllowedTransitions` sözlüğü izin verilen geçişleri tanımlar. Listede olmayan bir
geçiş istenirse "'X' durumundaki rezervasyon 'Y' durumuna geçirilemez." hatası verilir.

```mermaid
stateDiagram-v2
    [*] --> Pending: Misafir talebi (personel onayı modu)
    [*] --> Confirmed: Personel rezervasyonu / otomatik onay
    Pending --> Confirmed: Onayla
    Pending --> Rejected: Reddet
    Pending --> Cancelled: İptal
    Confirmed --> CheckedIn: Check-in
    Confirmed --> Cancelled: İptal
    Confirmed --> NoShow: Gelmedi
    CheckedIn --> CheckedOut: Check-out
    CheckedOut --> [*]
    Cancelled --> [*]
    Rejected --> [*]
    NoShow --> [*]
```

### 8.4. Check-in

```mermaid
flowchart TD
    A["Giriş / Çıkış: satır seç → Check-in Yap"] --> B["Ui.Confirm: check-in yapılsın mı?"]
    B --> C["FrontDeskService.CheckInAsync"]
    C --> D["BEGIN · rezervasyonu FOR UPDATE kilitle"]
    D --> E{"Durum Confirmed mi?<br/>Giriş günü geldi mi?<br/>Çıkış günü geçmedi mi?"}
    E -->|Hayır| X["ROLLBACK + uyarı"]
    E -->|Evet| F{"Oda fiziksel olarak<br/>Available mı?"}
    F -->|Hayır| X
    F -->|Evet| G["reservations.status = CheckedIn"]
    G --> H["rooms.status = Occupied"]
    H --> I["INSERT folios (Open)"]
    I --> J["INSERT folio_charges<br/>Accommodation: gece × snapshot fiyat"]
    J --> K["INSERT audit_logs → COMMIT"]
    K --> L["Liste yenilenir, durum satırı mesajı"]
```

### 8.5. Ödeme alma

```mermaid
flowchart TD
    A["Folio ve Ödeme → Ödeme Al"] --> B["TakePaymentModal açılır<br/>yeni idempotency_key (GUID)"]
    B --> C["Tutar + Nakit / Kart (Onaylandı/Reddedildi)"]
    C --> D["Ödemeyi Kaydet → PaymentService.TakePaymentAsync"]
    D --> E{"Tutar > 0 ve<br/>en fazla 2 ondalık mı?"}
    E -->|Hayır| X["Uyarı"]
    E -->|Evet| F["BEGIN · folio FOR UPDATE"]
    F --> G{"Aynı idempotency_key<br/>ile kayıt var mı?"}
    G -->|Evet| DUP["Mevcut ödeme döner:<br/>'zaten kaydedilmişti'"]
    G -->|Hayır| H{"Folio açık mı?<br/>Tutar ≤ bakiye mi?"}
    H -->|Hayır| X2["ROLLBACK + uyarı"]
    H -->|Evet| I["INSERT payments<br/>Nakit veya kart onaylı → Successful<br/>Kart reddedildi → Failed"]
    I --> J["INSERT audit_logs → COMMIT"]
    J --> K{"Successful mı?"}
    K -->|Evet| OK["'… tahsil edildi', pencere kapanır"]
    K -->|Hayır| FAIL["'Kart işlemi reddedildi', yeni anahtar,<br/>pencere açık kalır"]
```

### 8.6. Check-out

```mermaid
flowchart TD
    A["Giriş / Çıkış: konaklayan seç → Check-out Yap"] --> B["FolioService.GetSummaryByReservationAsync"]
    B --> C{"Bakiye > 0 mı?"}
    C -->|Evet| D["'Önce ödeme alınmalı. Folio açılsın mı?'<br/>→ FolioSummaryModal"]
    C -->|Hayır| E["Ui.Confirm → FrontDeskService.CheckOutAsync"]
    E --> F["BEGIN · rezervasyon ve folio FOR UPDATE"]
    F --> G{"CheckedIn → CheckedOut izinli mi?<br/>Folio açık mı? Bakiye = 0 mı?"}
    G -->|Hayır| X["ROLLBACK + uyarı"]
    G -->|Evet| H["reservations.status = CheckedOut"]
    H --> I["Bekleyen service_orders → Cancelled"]
    I --> J["folios.status = Closed, closed_at = now()"]
    J --> K["rooms.status = Cleaning<br/>(bakımdaysa değişmez)"]
    K --> L["INSERT housekeeping_tasks (Dirty)<br/>açık görev yoksa"]
    L --> M["INSERT audit_logs → COMMIT"]
```

### 8.7. Hizmet talebi → folio

```mermaid
sequenceDiagram
    actor G as Misafir
    actor R as Resepsiyon
    participant GSV as GuestServicesView
    participant SOS as ServiceOrderService
    participant DB as PostgreSQL
    G->>GSV: Hizmet kartı → Talep Et → miktar, not
    GSV->>SOS: RequestAsync(serviceId, quantity, note)
    SOS->>DB: Konaklayan rezervasyon + açık folio (FOR UPDATE)
    SOS->>DB: INSERT service_orders (Requested, fiyat snapshot)
    R->>SOS: Hizmet Siparişleri → Teslim Edildi · Folio'ya Yaz (DeliverAsync)
    SOS->>DB: Talep ve folio FOR UPDATE
    SOS->>DB: INSERT folio_charges (Service)
    SOS->>DB: UPDATE service_orders SET status = Delivered, folio_charge_id
    SOS->>DB: INSERT audit_logs, COMMIT
    Note over G,DB: Misafirin Hesabım ekranında ücret görünür
```

### 8.8. Oda temizlik döngüsü

```mermaid
flowchart LR
    CO["Check-out"] --> D["Görev: Kirli<br/>Oda: Temizlikte"]
    D -->|"Sonraki Adım (kat görevlisi)"| C1["Temizleniyor"]
    C1 -->|"Sonraki Adım"| C2["Temiz"]
    C2 -->|"Sonraki Adım (yalnızca müdür/yönetici)"| I["Kontrol Edildi"]
    I --> A["Oda: Müsait"]
```

### 8.9. Rapor oluşturma

Müdür **Raporlar** ekranında tarih aralığını seçer ve sekmeyi değiştirir veya **Raporu Getir**'e basar. `ReportsView`
seçili sekmeye göre `ReportService` metodunu çağırır (`GetCollectionsAsync`, `GetOccupancyAsync`,
`GetReservationStatusAsync`, `GetServiceUsageAsync`, `GetGuestStaysAsync`, `GetAuditLogsAsync`). Servis rolü ve tarih
aralığını kontrol eder, `ReportRepository` SQL'de `GROUP BY`, `sum`, `count` ve doluluk için `generate_series` ile
günlük satırlar üretir. Sonuç tabloya bağlanır, `lblSummary` etiketine toplamlar yazılır.

---

## 9. Kurulum ve Çalıştırma Rehberi

### 9.1. Gerekenler

| Yazılım | Not |
|---|---|
| Windows 10 veya 11 | Windows Forms yalnızca Windows'ta çalışır |
| .NET 10 SDK | `dotnet --version` komutu 10.x göstermeli |
| Visual Studio 2022 (17.x, .NET 10 destekli sürüm) veya Visual Studio 2026 | ".NET masaüstü geliştirme" iş yükü kurulu olmalı. `.slnx` çözüm biçimini açabilen güncel bir sürüm gerekir |
| PostgreSQL 14 veya üzeri | `btree_gist` eklentisi standart kurulumla gelir; `psql` komut satırı aracı veya pgAdmin |
| İnternet bağlantısı (ilk derlemede) | NuGet paketlerinin (Npgsql, BCrypt.Net-Next) indirilmesi için |

> Sürüm notu: Proje bu ortamda .NET 10 SDK ile derlendi ve PostgreSQL üzerinde test edildi. Visual Studio'nun tam
> hangi alt sürümüyle açıldığı kaynak koddan doğrulanamaz; `.slnx` dosyası eski Visual Studio sürümlerinde açılmazsa
> doğrudan `Nocturnia/Nocturnia.csproj` dosyası açılabilir.

### 9.2. Projeyi indirme

```bash
git clone https://github.com/semihtarhan/Otel-Otomasyonu.git
cd Otel-Otomasyonu
```

Aşağıdaki komutlar deponun kök klasöründe çalıştırılır.

### 9.3. Veritabanını kurma

PowerShell veya Komut İstemi'nde (PostgreSQL `bin` klasörü PATH'te olmalı):

```bash
createdb -U postgres darknet_pms
psql -U postgres -d darknet_pms -f Nocturnia/SQL/schema.sql
psql -U postgres -d darknet_pms -f Nocturnia/SQL/seed.sql
```

- `schema.sql` tabloları önce silip yeniden kurar. Demo verisine dönmek için iki dosyayı tekrar çalıştırmak yeterlidir.
- pgAdmin kullanılıyorsa: `darknet_pms` adlı veritabanını oluşturun, Query Tool'da önce `schema.sql`, sonra `seed.sql`
  dosyasını açıp çalıştırın.

### 9.4. Bağlantı ayarı

1. `Nocturnia/appsettings.example.json` dosyasını aynı klasöre `appsettings.json` adıyla kopyalayın.
2. İçindeki `ConnectionStrings:Default` değerinde sunucu, port, veritabanı, kullanıcı adı ve **kendi PostgreSQL
   parolanızı** girin.
3. `appsettings.json` `.gitignore` içindedir; gerçek parola depoya girmez. Proje dosyası bu dosyayı derleme sırasında
   çıktı klasörüne kopyalar (`CopyToOutputDirectory`).

Dosya yoksa uygulama açılışta "appsettings.json bulunamadı ..." uyarısı verip kapanır.

### 9.5. Derleme ve çalıştırma

**Visual Studio ile:**

1. `Nocturnia.slnx` dosyasını açın.
2. Solution Explorer'da `Nocturnia` projesine sağ tıklayıp **Set as Startup Project** seçin.
3. NuGet paketleri otomatik geri yüklenir (gerekirse: sağ tık > **Restore NuGet Packages**).
4. **F5** (hata ayıklayarak) veya **Ctrl+F5** ile çalıştırın.

**Komut satırı ile:**

```bash
dotnet restore Nocturnia.slnx
dotnet build Nocturnia.slnx
dotnet run --project Nocturnia
```

### 9.6. İlk giriş

Giriş ekranında demo hesaplarından biri kullanılabilir (e-postalar [6.3](#63-örnek-veri-seedsql) bölümünde, parola
`seed.sql` başındaki açıklamada) veya **Misafir Kaydı** sekmesinden yeni bir misafir hesabı açılabilir.

### 9.7. Görseller

Görseller projeyle birlikte gelir. Değiştirmek isterseniz aynı adla yeni dosya koyup yeniden derleyin:

| Dosya | Önerilen boyut |
|---|---|
| `Nocturnia/Resources/Services/Restaurant.jpg`, `SpaPool.jpg`, `RoomService.jpg`, `Laundry.jpg`, `Parking.jpg`, `Minibar.jpg` | 780×390 |
| `Nocturnia/Resources/Logo/logo.png` | Şeffaf arka planlı, yaklaşık 600×200 |
| `Nocturnia/Resources/Logo/nocturnia.ico` | 16/32/48/256 px katmanlı |

Dosyalar derlemede çıktı klasörüne kopyalanır. `.ico` dosyası varsa proje dosyası onu `.exe` simgesi olarak da kullanır (`ApplicationIcon`).

---

## 10. Kullanıcı Girişi ve Güvenlik

| Konu | Projedeki durumu | Nerede? |
|---|---|---|
| **Kimlik doğrulama** | E-posta + parola. Hatalı girişte hangi alanın yanlış olduğu söylenmez | `AuthService.LoginAsync` |
| **Parola saklama** | BCrypt, çalışma faktörü 11 (her parola için ayrı tuz). Düz metin parola hiçbir yerde saklanmaz veya loglanmaz | `Helpers/PasswordHasher.cs` |
| **Parola kuralı** | En az 8 karakter, en az bir harf ve bir rakam | `Validator.Password` |
| **Yetkilendirme** | Rol tabanlı. Her servis metodu başında `RequireRole(...)` veya `RequireGuestId()`; menü butonları ayrıca gizlenir | `ServiceBase`, her `*Service.cs`, `StaffShellForm_Load` |
| **Kayıt sahipliği** | Misafir yalnızca kendi rezervasyonunu, folio'sunu ve talebini görebilir; numara değiştirerek başkasınınkine erişemez | `ReservationService.EnsureOwnership`, `FolioService.BuildSummaryAsync`, `ServiceOrderService.CancelAsync` |
| **Rol yükseltme koruması** | Misafir kaydı yalnızca `Guest` rolü açar. Müdür yalnızca resepsiyon/kat hizmeti rolü atar; kişi kendi rolünü değiştiremez | `AuthService.RegisterGuestAsync`, `EmployeeService` |
| **Oturum yönetimi** | Oturum bellekte (`SessionContext`) tutulur; çıkışta `Clear()` ile temizlenir. Uygulama kapanınca oturum biter | `Helpers/SessionContext.cs`, `Program.cs` |
| **SQL Injection** | Bütün değerler `NpgsqlCommand.Parameters` ile gönderilir; SQL'e string birleştirmeyle kullanıcı verisi eklenmez | `Data/Database/Db.cs` |
| **Girdi doğrulama** | Servis katmanında: zorunlu alan, e-posta biçimi, pozitif sayı, tarih kuralları; veritabanında CHECK kısıtları | `Validator`, `ReservationRules`, `schema.sql` |
| **Hata mesajları** | Kullanıcıya teknik ayrıntı / stack trace gösterilmez; ayrıntı `logs/error-YYYY-MM-DD.log` dosyasına yazılır | `Ui.RunAsync`, `ErrorLogger` |
| **Hassas bilgi** | Bağlantı parolası `appsettings.json`'da, Git dışında. Kart numarası alınmaz. Audit log'a parola/kart yazılmaz | `.gitignore`, `PaymentService` |

### Eksikler (bilinçli veya zaman nedeniyle yapılmayanlar)

- Hatalı giriş denemesi sayısı sınırı / hesap kilitleme **yok**.
- Belirli süre işlem yapılmayınca otomatik oturum kapatma **yok**.
- "Şifremi unuttum" / e-posta ile parola sıfırlama **yok** (personel parolasını müdür/yönetici sıfırlayabilir).
- `appsettings.json` içindeki veritabanı parolası **şifrelenmeden** düz metin tutulur (yerel dosya).
- Veritabanı bağlantısında SSL zorunlu tutulmaz; bağlantı cümlesine göre değişir.
- Demo hesaplarının ortak parolası `seed.sql` içinde yazılıdır; gerçek kullanımda değiştirilmelidir.

---

## 11. Hata Yönetimi ve Veri Doğrulama

### 11.1. Hata katmanları

```mermaid
flowchart TD
    A["Buton olayı (ör. btnSave_Click)"] --> B["Ui.RunAsync(owner, işlem)"]
    B --> C{"Ne tür hata?"}
    C -->|"AuthorizationException"| D["'Yetki yok' uyarısı"]
    C -->|"BusinessException<br/>(iş kuralı, doğrulama, çevrilmiş DB kısıtı)"| E["Türkçe uyarı kutusu"]
    C -->|"Bağlantı hatası<br/>(DbErrorClassifier)"| F["Log + 'Veritabanına bağlanılamadı'<br/>Tekrar Dene / İptal"]
    C -->|"Diğer"| G["Log + 'Beklenmeyen bir hata oluştu'"]
    C -->|"Hata yok"| H["true döner → başarı mesajı"]
    B -.-> I["Yakalanmayan hatalar:<br/>Program.HandleFatal → log + genel mesaj"]
```

- **`BusinessException`** (`Services/BusinessException.cs`): mesajı doğrudan kullanıcıya gösterilebilecek Türkçe iş
  kuralı hatası. **`AuthorizationException`** bunun yetki için olan alt sınıfıdır.
- **`ServiceBase.Translate`**: PostgreSQL hata kodlarını çevirir (benzersizlik → "zaten kullanılıyor", CHECK → "Girilen
  değerler geçerli değil", yabancı anahtar → "kayıt başka kayıtlarda kullanılıyor", eşzamanlılık → "tekrar deneyin").
- **`DbErrorClassifier.IsConnectionError`**: sunucu kapalı, zaman aşımı, kimlik doğrulama, veritabanı yok gibi
  durumları tanır; kullanıcıya **Tekrar Dene** seçeneği sunulur.
- **`ErrorLogger.Log`**: teknik ayrıntıyı uygulama klasöründeki `logs/` dizinine yazar; log yazılamazsa uygulama çökmez.
- **İşlem sürerken** imleç bekleme imlecine döner ve buton pasifleşir (çift tıklama engeli).

### 11.2. Doğrulama örnekleri (kodda gerçekten bulunanlar)

| Kontrol | Mesaj (örnek) | Yer |
|---|---|---|
| Boş alan | "Ad boş bırakılamaz." | `Validator.Required` |
| E-posta biçimi | "Geçerli bir e-posta adresi girin." | `Validator.Email` |
| Parola | "Parola en az 8 karakter olmalıdır." / "...en az bir harf ve bir rakam içermelidir." | `Validator.Password` |
| Parola tekrarı | "Parolalar eşleşmiyor." | `AuthService` |
| Sayısal değer | "Kapasite sıfırdan büyük olmalıdır.", "Ödeme tutarı en fazla 2 ondalık basamak içerebilir." | `Validator.Positive`, `PaymentService` |
| Sayı girişleri | `NumericUpDown` kontrollerinin Minimum/Maximum değerleri metin girişini engeller | Designer dosyaları |
| Tarih | "Çıkış tarihi giriş tarihinden sonra olmalıdır.", "Giriş tarihi bugünden önce olamaz.", "Tek rezervasyonda en fazla 60 gece..." | `ReservationRules.ValidateStay` |
| Tarih seçici | Misafir ve rezervasyon ekranlarında `dtpCheckIn.MinDate = bugün`; giriş değişince çıkış en az bir gün sonraya çekilir | `RoomListingView`, `CreateReservationModal` |
| Kapasite | "Kişi sayısı oda kapasitesini (2) aşıyor." | `ReservationService.CreateAsync` |
| Çakışan rezervasyon | "Bu oda seçilen tarihlerde müsait değil." / eşzamanlı durumda "az önce başka bir misafire verildi" | `RoomRepository.IsAvailableAsync` + `ex_reservation_overlap` |
| Erken check-in | "Giriş tarihi ... Erken check-in yapılamaz." | `FrontDeskService.CheckInAsync` |
| Bakiye varken check-out | "Check-out için bakiye sıfır olmalıdır. Kalan bakiye: ..." | `FrontDeskService.CheckOutAsync` |
| Fazla ödeme | "Ödeme tutarı kalan bakiyeyi (...) aşamaz." | `PaymentService` |
| Geçersiz durum geçişi | "'İptal Edildi' durumundaki rezervasyon 'Konaklıyor' durumuna geçirilemez." | `ReservationRules.EnsureTransition` |
| Rapor aralığı | "Bitiş tarihi başlangıç tarihinden önce olamaz.", "Rapor aralığı en fazla 1 yıl olabilir." | `ReportService` |
| Seçim yok | "Listeden bir rezervasyon seçin." | Ekranlar (`Ui.Info`) |

### 11.3. Başarı ve onay bildirimleri

- Geri alınamaz işlemlerden önce `Ui.Confirm` ile Evet/Hayır sorulur (check-in, check-out, iptal, ret, bakıma alma,
  teslim, çıkış yapma).
- Başarılı işlemden sonra ya bilgi kutusu (`Ui.Info`, ör. "Rezervasyon #12 oluşturuldu ve onaylandı.") ya da ekranın
  alt kısmındaki durum satırı (`lblStatus`, ör. "Talep onaylandı.") kullanılır.

---

## 12. Test ve Doğrulama

### 12.1. Otomatik senaryo testleri (gerçekten var)

`tests/Nocturnia.ScenarioTests` bir **konsol uygulamasıdır** (xUnit/NUnit gibi bir test çatısı kullanılmaz). Uygulamanın
`Models`, `Data`, `Services` ve `Helpers` klasörlerini derlemeye dahil eder ve iş kurallarını **gerçek bir PostgreSQL
veritabanında** dener. Her senaryodan önce test veritabanı `schema.sql` + `seed.sql` ile sıfırlanır. Son çalıştırma:
**21/21 senaryo geçti**. Rapor, komutun çalıştırıldığı klasöre `test-results.md` olarak yazılır (Git'e girmez).

| # | Senaryo |
|---|---|
| 1 | Aynı oda çakışan tarihlerde iki kişiye onaylanamaz (eşzamanlı iki istek dahil) |
| 2 | Onay bekleyen talep müsaitliği kilitlemez; onayda yeniden kontrol edilir |
| 3 | Kişi sayısı oda kapasitesini aşamaz |
| 4 | Çıkış tarihi girişten önce veya aynı gün olamaz |
| 5 | Var olmayan / uygunsuz misafirle rezervasyon oluşturulamaz |
| 6 | İptal edilmiş veya reddedilmiş rezervasyona check-in yapılamaz |
| 7 | Başarısız kart simülasyonu bakiyeyi düşürmez ve Failed kaydedilir |
| 8 | Kısmi ödemeler bakiyeyi doğru azaltır; toplam borcu aşamaz |
| 9 | Aynı ödeme isteğinin tekrarı çift tahsilata yol açmaz |
| 10 | Folio = toplam ücretler − başarılı ödemeler |
| 11 | Bakiye varken check-out yapılamaz ve folio kapanmaz |
| 12 | Check-out sonrası oda temizliğe alınır; temizlik bitmeden check-in'e açılmaz |
| 13 | Bakımdaki oda rezervasyon ve check-in'e kapalı |
| 14 | Yetkisiz rol yönetim/ödeme işlemlerine erişemez |
| 15 | Misafir başka misafirin rezervasyon/folio bilgisine erişemez |
| 16 | PostgreSQL kapalıyken uygulama çökmez, bağlantı hatası tanınır |
| 17 | Check-in/check-out ara adımı hata verirse transaction tümüyle geri alınır |
| 18 | Fiyat önceliği ve snapshot (oda özel fiyatı > kategori fiyatı) |
| 19 | Gösterge paneli, raporlar, personel ve kat hizmetleri sorguları |
| 20 | Hizmet talebi teslim edilince talep anındaki fiyatla folio'ya yazılır, iki kez teslim edilemez |
| 21 | Hizmet talebinde yetki, sahiplik, iptal ve check-out kuralları |

Çalıştırma (ayrı bir **test** veritabanı ile; verilen veritabanı her senaryoda silinip yeniden kurulur, asıl
veritabanını vermeyin):

```bash
createdb -U postgres darknet_pms_test
dotnet run --project tests/Nocturnia.ScenarioTests -- "<test veritabanı bağlantı cümlesi>"
```

Argüman verilmezse `Program.cs` içindeki yerel varsayılan bağlantı cümlesi kullanılır.

### 12.2. Arayüz duman testi (Windows'ta çalıştırılmalı)

`tests/Nocturnia.UiSmoke` her ekranı, modalı ve bileşeni önce Designer kurucusuyla (servis olmadan) açar; ardından her
demo rolüyle giriş yapıp bütün ekranları ve modalları sırayla açar, ekran görüntüsü alır ve açılan hata kutularını
raporlar. Kayıt yapmaz. **Bu test yalnızca Windows'ta çalışır.**

```bash
dotnet run --project tests/Nocturnia.UiSmoke -- "<test veritabanı bağlantı cümlesi>" ui-smoke
```

Sonuç `ui-smoke/ui-smoke.md` ve `ui-smoke/*.png` olarak yazılır.

### 12.3. Önerilen manuel test senaryoları

Aşağıdaki testler arayüz üzerinden **elle yapılması önerilen** testlerdir; sonuçları bu belgede doğrulanmış değildir.

| # | Test | İşlem | Beklenen sonuç |
|---|---|---|---|
| M1 | Hatalı giriş | Doğru e-posta, yanlış parola | "E-posta veya parola hatalı." uyarısı, giriş ekranı açık kalır |
| M2 | Misafir kaydı | Misafir Kaydı sekmesinde geçerli bilgiler | "Hesabınız oluşturuldu", misafir portalı açılır |
| M3 | Zayıf parola | 6 karakterlik parola ile kayıt | "Parola en az 8 karakter olmalıdır." |
| M4 | Aynı e-posta | Var olan e-posta ile kayıt | "Bu e-posta adresiyle kayıtlı bir hesap zaten var." |
| M5 | Rol menüsü | Kat hizmetleri hesabıyla giriş | Yalnızca Gösterge Paneli ve Kat Hizmetleri menüsü görünür |
| M6 | Misafir rezervasyonu | Misafir: Oda Ara → oda → Rezervasyon Yap | "Rezervasyon talebiniz alındı", durum **Onay Bekliyor** (onay modu personel onayıyken) |
| M7 | Talep onayı | Resepsiyon: Rezervasyonlar → talep → Onayla | Durum **Onaylandı** |
| M8 | Kapasite | 2 kişilik odaya 3 kişi | Oda listede çıkmaz / "kapasiteyi aşıyor" |
| M9 | Çakışma | Aynı oda ve tarihe ikinci rezervasyon | "Bu oda seçilen tarihlerde müsait değil." |
| M10 | Check-in | Giriş / Çıkış → bugün gelen → Check-in Yap | Misafir "Konaklayanlar"a geçer, oda **Dolu**, folio açılır |
| M11 | Bakiye varken check-out | Ödeme almadan Check-out Yap | "Kalan bakiye ... Folio açılsın mı?" sorusu, check-out yapılmaz |
| M12 | Kısmi ödeme | Bakiyenin yarısını nakit öde | Bakiye yarıya düşer |
| M13 | Reddedilen kart | Kart + Reddedildi | Uyarı, bakiye değişmez, ödeme listesinde başarısız kayıt |
| M14 | Fazla ödeme | Tutara bakiyeden büyük değer girmeye çalış | Tutar alanı bakiyeyi aşamaz (Maximum) |
| M15 | Check-out | Bakiye sıfırken Check-out Yap | Oda **Temizlikte**, Kat Hizmetleri'nde yeni görev |
| M16 | Temizlik döngüsü | Görevi Sonraki Adım ile ilerlet; son adımı müdürle yap | Oda **Müsait** olur |
| M17 | Hizmet talebi | Konaklayan misafir hizmet ister, resepsiyon teslim eder | Ücret misafirin Hesabım ekranında görünür |
| M18 | Yazdırma | Folio özeti → Yazdır → Microsoft Print to PDF | Folio dökümü PDF olarak kaydedilir |
| M19 | DB kapalı | PostgreSQL servisini durdur, bir ekranı yenile | "Veritabanına bağlanılamadı ... Tekrar denemek ister misiniz?" |
| M20 | Raporlar | Müdür: Raporlar → her sekme | Tablolar dolar, özet satırı güncellenir |

---

## 13. Projenin Mevcut Durumu ve Sınırlamalar

### 13.1. Tamamlanan modüller

Giriş/kayıt, rol bazlı menü ve yetki, personel ve misafir gösterge panelleri, rezervasyon (oluşturma, onay, ret, iptal,
gelmedi), check-in/check-out, folio, hizmet ücreti, ödeme (nakit + simüle kart), folio yazdırma, hizmet kataloğu ve
hizmet talepleri, oda ve kategori düzenleme, kat hizmetleri, misafir ve personel yönetimi, 6 rapor, onay modu ayarı,
audit log, koyu tema ve Designer uyumlu arayüz. Servis katmanı 21 senaryoyla test edildi; çözüm 0 hata ve 0 uyarı ile
derleniyor.

### 13.2. Kısmen tamamlanan / eksik özellikler

| Konu | Durum |
|---|---|
| Rezervasyon güncelleme | Tarih, oda veya kişi sayısı değiştirilemez; iptal edip yeniden oluşturmak gerekir |
| Oda kategorisi ekleme | Yeni kategori ekranı yok; yalnızca mevcut 3 kategori düzenlenir (yeni kategori yalnızca SQL ile eklenebilir) |
| Silme | Hiçbir kayıt arayüzden silinmez; pasifleştirme veya iptal kullanılır (bilinçli tercih) |
| Ödeme | İade (refund) ve ödeme iptali yok; kart ödemesi yalnızca simülasyon, gerçek ödeme altyapısı yok |
| Fatura | Resmi fatura / e-fatura yok; yalnızca folio dökümü yazdırılır |
| Raporlar | Excel/PDF dışa aktarma yok (PDF için Windows'un PDF yazıcısı kullanılabilir) |
| Güvenlik | Giriş denemesi sınırı, oturum zaman aşımı, parola sıfırlama e-postası yok |
| Gelmedi (NoShow) | İşaretlenir ancak herhangi bir ceza ücreti uygulanmaz |
| Fiyatlandırma | Sezon, hafta sonu veya indirim fiyatı yok; tek gecelik fiyat (oda özel fiyatı veya kategori fiyatı) |
| Tarih / saat | "Bugün" bilgisayarın yerel tarihinden alınır (`Formatting.Today`); farklı saat dilimleri desteklenmez |

### 13.3. Doğrulama durumu ve bilinen riskler

- Çözüm Windows'ta 0 hata ve 0 uyarı ile derleniyor. Visual Studio Designer'da açılma yalnızca ilk pilot ekranlar için
  elle doğrulandı.
- Kodda bilinen, çözülmemiş bir hata kaydı yoktur; ancak bu, elle yapılmamış testlerde hata çıkmayacağı anlamına gelmez.
- Uygulama tek bilgisayarda çalışacak şekilde tasarlandı; birden fazla bilgisayar aynı veritabanına bağlanabilir
  (eşzamanlılık kilitleri buna göre yazıldı) ancak bu çok makineli senaryo elle denenmedi.

### 13.4. Geliştirme sırasında karşılaşılan sınırlamalar

- Arayüz önce koddan üretilen, kalıtım (base class) kullanan bir yapıdaydı. Visual Studio Designer'da miras alınan
  butonlar kilitli göründüğü ve butona çift tıklayınca kod açılmadığı için yapı **klasik Designer** düzenine çevrildi:
  taban sınıflar kaldırıldı, bütün kontroller ve olaylar her formun kendi Designer dosyasına taşındı.
### 13.5. İleride eklenebilecekler

Rezervasyon düzenleme, oda kategorisi ekleme ekranı, iade ve ödeme iptali, gerçek ödeme altyapısı (sanal POS),
sezonluk fiyatlandırma, Excel/PDF rapor dışa aktarma, e-posta ile rezervasyon onayı ve parola sıfırlama, giriş deneme
sınırı ve oturum zaman aşımı, grafiksel raporlar, çoklu dil, çok şubeli otel desteği.

---

## 14. Teknik Terimler Sözlüğü

| Terim | Tanım | Basit örnek | Bu projede nerede? |
|---|---|---|---|
| **Class (sınıf)** | Nesnelerin şablonu; veri (alan/özellik) ve davranış (metot) içerir | `class Room { ... }` | `Models/Entities/Room.cs`, `Services/ReservationService.cs` |
| **Object (nesne)** | Sınıftan `new` ile oluşturulan somut örnek | `var room = new Room();` | `new AppServices(db)` (`Program.cs`) |
| **Method (metot)** | Bir işi yapan kod bloğu | `CheckInAsync(id)` | `FrontDeskService.CheckInAsync` |
| **Property (özellik)** | Bir değeri okuma/yazma noktası; get/set içerir | `public string RoomNumber { get; set; }` | `Room.EffectiveNightlyRate` (hesaplanan özellik) |
| **Constructor (kurucu)** | Nesne oluşturulurken çalışan özel metot | `public TakePaymentModal(AppServices s, long folioId, decimal balance)` | Her modal; ekrana veri bu yolla aktarılır |
| **Primary constructor** | C# 12 ile gelen, parametrelerin sınıf adının yanında yazıldığı kısa kurucu | `class AuthService(DbConnectionFactory db, SessionContext s)` | Bütün servis sınıfları |
| **Event (olay)** | Bir şey olduğunda (tıklama, yükleme) haber veren yapı | `btnSave.Click` | Designer'da bağlanan bütün `Click`, `Load`, `Shown` olayları |
| **Event Handler** | Olay olunca çalışan metot | `private void btnSave_Click(object sender, EventArgs e)` | Her formun `.cs` dosyası |
| **Form** | Windows Forms'ta pencere | `class AuthForm : Form` | `Forms/` klasörü |
| **UserControl** | Formların içine yerleştirilen, kendi tasarımı olan parça | `class StaffDashboardView : UserControl` | `Views/`, `Controls/` |
| **Control (kontrol)** | Ekrandaki her öğe: Button, TextBox, Label, DataGridView ... | `txtLoginEmail` | Designer dosyaları |
| **Designer / InitializeComponent** | Visual Studio'nun formu sürükle-bırak tasarladığı ve kodunu ürettiği metot | `X.Designer.cs` | Her form |
| **Namespace** | Sınıfları gruplayan ad alanı | `namespace Nocturnia.Services;` | Her dosyanın başı |
| **Inheritance (kalıtım)** | Bir sınıfın başka bir sınıfın özelliklerini devralması | `class AuthService : ServiceBase` | Bütün servisler `ServiceBase`'den, formlar `Form`'dan türer |
| **Encapsulation (kapsülleme)** | Verinin dışarıdan doğrudan değiştirilmesini engellemek | `public long UserId { get; private set; }` | `SessionContext` (değerler yalnızca `Start` ile değişir) |
| **Abstract class** | Doğrudan nesnesi oluşturulamayan, ortak kod sağlayan taban sınıf | `abstract class ServiceBase` | `Services/ServiceBase.cs` |
| **Static class** | Nesne oluşturmadan kullanılan sınıf | `Validator.Email(...)` | `Validator`, `Ui`, `Db`, `ErrorLogger` |
| **Enum** | Sabit değer listesi | `enum RoomStatus { Available, Occupied, ... }` | `Models/Enums/Enums.cs` |
| **Record** | Değer karşılaştırmalı, kısa yazılan veri sınıfı | `record PaymentResult(Payment Payment, bool WasDuplicate)` | `PaymentService`, `ReportRows` |
| **Exception** | Çalışma sırasında oluşan hata nesnesi | `throw new BusinessException("...")` | `Services/BusinessException.cs` |
| **async / await** | Uzun işi beklerken arayüzü dondurmamak | `await _services.Auth.LoginAsync(...)` | Bütün veritabanı çağrıları |
| **Task** | Devam eden asenkron işi temsil eden nesne | `Task<List<Room>>` | Servis metotlarının dönüş tipi |
| **Lambda** | Kısa, isimsiz fonksiyon | `r => r.Status == ...` | LINQ sorguları ve `Ui.RunAsync(this, async () => ...)` |
| **LINQ** | C# içinde liste sorgulama | `rooms.Where(...).OrderBy(...)` | Ekranlarda listeleri satırlara çevirme |
| **CRUD** | Create, Read, Update, Delete | Ekle / listele / güncelle / sil | Bkz. [6.5](#65-crud-işlemleri-nasıl-yapılıyor) (silme yerine pasifleştirme) |
| **SQL** | İlişkisel veritabanı sorgu dili | `SELECT * FROM rooms` | `Data/Repositories/*.cs`, `SQL/*.sql` |
| **Primary Key (PK)** | Tablodaki her satırı benzersiz tanımlayan sütun | `id BIGINT ... PRIMARY KEY` | Bütün tablolar |
| **Foreign Key (FK)** | Başka tablonun PK'sine işaret eden sütun | `room_id REFERENCES rooms(id)` | `reservations.room_id` vb. |
| **Unique** | Sütunda aynı değerin iki kez bulunamaması | `email UNIQUE` | `users.email`, `rooms.room_number` |
| **CHECK kısıtı** | Değerin bir kurala uymasını zorunlu kılar | `CHECK (capacity > 0)` | `schema.sql` |
| **EXCLUDE kısıtı** | Belirli bir operatöre göre "çakışan" iki satırı engeller (PostgreSQL) | Aynı oda için kesişen tarih aralıkları | `ex_reservation_overlap` |
| **Index** | Aramayı hızlandıran yapı | `CREATE INDEX ix_reservations_dates ...` | `schema.sql` |
| **Relational Database** | Verinin ilişkili tablolarda tutulduğu veritabanı | PostgreSQL | Projenin veritabanı |
| **Transaction** | Birden çok işlemin hep birlikte başarılı ya da hep birlikte iptal olması | `BEGIN ... COMMIT / ROLLBACK` | `ServiceBase.InTransactionAsync` |
| **Row lock (FOR UPDATE)** | Bir satırı işlem bitene kadar başkasının değiştirmesine kapatmak | `SELECT ... FOR UPDATE` | Ödeme, check-in, check-out |
| **Idempotency** | Aynı isteğin tekrarlanmasının sonucu değiştirmemesi | Aynı ödeme anahtarı iki kez kaydedilmez | `payments.idempotency_key` |
| **Snapshot (fiyat kopyası)** | İşlem anındaki değeri kaydın içine kopyalamak | Rezervasyondaki `nightly_rate_snapshot` | Rezervasyon, folio ücreti, hizmet talebi |
| **Parametreli sorgu** | Kullanıcı verisini SQL metnine eklemeden ayrı parametre olarak göndermek | `WHERE email = @email` | `Data/Database/Db.cs` |
| **SQL Injection** | Kötü niyetli metnin SQL komutuna karışması saldırısı | `' OR 1=1 --` | Parametreli sorgularla engellenir |
| **Connection pool** | Açık bağlantıları tekrar kullanmak için havuz | `NpgsqlDataSource` | `DbConnectionFactory` |
| **Repository** | Veri erişim kodunu toplayan sınıf | `RoomRepository` | `Data/Repositories/` |
| **Service (iş katmanı)** | İş kurallarını toplayan sınıf | `ReservationService` | `Services/` |
| **DTO** | Ekrana veya rapora veri taşımak için kullanılan sınıf | `DashboardStats` | `Models/DTOs/` |
| **Validation (doğrulama)** | Girilen verinin kurallara uygun olup olmadığını kontrol etmek | Boş alan, e-posta biçimi | `Helpers/Validator.cs` |
| **Authentication** | "Sen kimsin?" sorusu: kimlik doğrulama | E-posta + parola | `AuthService.LoginAsync` |
| **Authorization** | "Bunu yapmaya yetkin var mı?" sorusu | Resepsiyon oda ekleyemez | `ServiceBase.RequireRole` |
| **Hash / BCrypt** | Geri döndürülemeyen özet; BCrypt parolalar için yavaş ve tuzlu hash algoritması | `$2b$11$...` | `PasswordHasher` |
| **Audit log** | Kimin ne zaman ne yaptığının kaydı | "CheckIn · Reservation #5" | `audit_logs` tablosu |
| **Framework** | Uygulama geliştirmek için hazır altyapı | .NET, Windows Forms | Proje `net10.0-windows` hedefler |
| **SDK** | Derleme ve çalıştırma araçları paketi | .NET 10 SDK (`dotnet build`) | Kurulum |
| **NuGet** | .NET paket yöneticisi | `Npgsql`, `BCrypt.Net-Next` | `Nocturnia.csproj` |
| **ORM** | Tabloları nesnelere otomatik eşleyen araç (ör. Entity Framework) | `context.Rooms.ToList()` | **Kullanılmadı**; SQL elle yazıldı, eşleme `Map` metotlarıyla yapılır |
| **API** | Programların birbirini çağırdığı arayüz | Npgsql'in `NpgsqlCommand` sınıfı | Projede web API yok; yalnızca kütüphane API'leri kullanılır |
| **PMS** | Property Management System: otel işletme yazılımı | Rezervasyon, folio, oda durumu | Projenin kendisi |
| **Folio** | Konaklayan misafirin hesap dökümü (ücretler ve ödemeler) | Konaklama 16.000 ₺ − ödeme 4.000 ₺ | `folios`, `folio_charges`, `payments` |
| **Check-in / Check-out** | Otele giriş ve otelden çıkış işlemleri | | `FrontDeskService` |
| **No-show** | Rezervasyonu olup gelmeyen misafir | | `ReservationStatus.NoShow` ("Gelmedi") |
| **Housekeeping** | Kat hizmetleri, oda temizliği | | `HousekeepingService` |
