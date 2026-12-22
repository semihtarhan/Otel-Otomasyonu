using Nocturnia.Data.Database;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;
using Nocturnia.Services;
using Nocturnia.ScenarioTests;
using Npgsql;

// =====================================================================
// Nocturnia - Zorunlu test senaryoları (master prompt bölüm 10)
// Her senaryodan önce veritabanı schema.sql + seed.sql ile sıfırlanır.
// UYARI: Verilen veritabanını siler ve yeniden kurar. Ayrı bir test veritabanı kullanın.
// =====================================================================

var connectionString = args.Length > 0
    ? args[0]
    : "Host=localhost;Port=5432;Database=nocturnia_test;Username=postgres;Password=postgres";

var runner = new ScenarioRunner(connectionString);
await runner.EnsureDatabaseAsync();

const string Pw = "Nocturnia123!";
var today = Formatting.Today;

await runner.Run(1, "Aynı oda çakışan tarihlerde iki kişiye Confirmed edilemez", async t =>
{
    var desk = await t.LoginAsync("resepsiyon@nocturnia.local", Pw);
    var bora = await t.GuestIdAsync("bora.test@example.com");
    var ceren = await t.GuestIdAsync("ceren.deneme@example.com");
    var room = await t.RoomIdAsync("102");

    var first = await desk.Reservations.CreateAsync(bora, room, today.AddDays(20), today.AddDays(23), 2);
    t.Assert(first.Status == ReservationStatus.Confirmed, "personel rezervasyonu doğrudan Confirmed");
    await t.ExpectBusinessError(() => desk.Reservations.CreateAsync(ceren, room, today.AddDays(21), today.AddDays(22), 1),
        "çakışan ikinci rezervasyon reddedildi");

    // Yarı açık aralık: çıkış günü başka misafir giriş yapabilir.
    var back2back = await desk.Reservations.CreateAsync(ceren, room, today.AddDays(23), today.AddDays(25), 1);
    t.Assert(back2back.Status == ReservationStatus.Confirmed, "çıkış günü yeni giriş kabul edildi ([giriş, çıkış))");

    // Eşzamanlı iki istek: EXCLUDE kısıtı yalnızca birine izin vermeli.
    var room104 = await t.RoomIdAsync("104");
    var deskA = await t.LoginAsync("resepsiyon@nocturnia.local", Pw);
    var deskB = await t.LoginAsync("manager@nocturnia.local", Pw);
    var results = await Task.WhenAll(
        Try(() => deskA.Reservations.CreateAsync(bora, room104, today.AddDays(40), today.AddDays(42), 1)),
        Try(() => deskB.Reservations.CreateAsync(ceren, room104, today.AddDays(41), today.AddDays(43), 1)));
    t.Assert(results.Count(ok => ok) == 1, "eşzamanlı iki istekten yalnızca biri başarılı oldu");
    t.Assert(await t.ScalarAsync<long>(
        $"SELECT count(*) FROM reservations WHERE room_id = {room104} AND status = 'Confirmed'") == 1,
        "veritabanında tek Confirmed kayıt var");
});

await runner.Run(2, "Pending müsaitliği bloke etmez; onayda müsaitlik yeniden kontrol edilir", async t =>
{
    var room = await t.RoomIdAsync("201");
    var anon = t.NewServices();
    await anon.Auth.RegisterGuestAsync("Deniz", "Ikinci", "ikinci@example.com", null, "Parola123", "Parola123");

    var ada = await t.LoginAsync("misafir@nocturnia.local", Pw);
    var second = await t.LoginAsync("ikinci@example.com", "Parola123");
    var r1 = await ada.Reservations.CreateAsync(null, room, today.AddDays(30), today.AddDays(33), 2);
    var r2 = await second.Reservations.CreateAsync(null, room, today.AddDays(31), today.AddDays(32), 2);
    t.Assert(r1.Status == ReservationStatus.Pending && r2.Status == ReservationStatus.Pending,
        "aynı oda/tarih için iki Pending talep oluşabildi");

    var available = await ada.Rooms.SearchAvailableAsync(today.AddDays(30), today.AddDays(33), 2);
    t.Assert(available.Any(r => r.Id == room), "Pending talep varken oda hâlâ müsait görünüyor");

    var desk = await t.LoginAsync("resepsiyon@nocturnia.local", Pw);
    await desk.Reservations.ApproveAsync(r1.Id);
    t.Assert((await desk.Reservations.GetAsync(r1.Id)).Status == ReservationStatus.Confirmed, "ilk talep onaylandı");
    await t.ExpectBusinessError(() => desk.Reservations.ApproveAsync(r2.Id), "çakışan ikinci talebin onayı reddedildi");
    t.Assert((await desk.Reservations.GetAsync(r2.Id)).Status == ReservationStatus.Pending, "ikinci talep Pending olarak kaldı");
    await desk.Reservations.RejectAsync(r2.Id);
    t.Assert((await desk.Reservations.GetAsync(r2.Id)).Status == ReservationStatus.Rejected, "personel talebi reddetti");

    // Otomatik onay modu
    var admin = await t.LoginAsync("admin@nocturnia.local", Pw);
    await admin.Settings.SetApprovalModeAsync(ApprovalMode.Automatic);
    var r3 = await ada.Reservations.CreateAsync(null, await t.RoomIdAsync("302"), today.AddDays(5), today.AddDays(6), 2);
    t.Assert(r3.Status == ReservationStatus.Confirmed, "Automatic modda misafir talebi doğrudan Confirmed");
});

await runner.Run(3, "Kişi sayısı oda kapasitesini aşamaz", async t =>
{
    var ada = await t.LoginAsync("misafir@nocturnia.local", Pw);
    await t.ExpectBusinessError(() => ada.Reservations.CreateAsync(null, t.RoomIdAsync("101").Result, today.AddDays(3), today.AddDays(4), 3),
        "2 kişilik odaya 3 kişi reddedildi");
    var rooms = await ada.Rooms.SearchAvailableAsync(today.AddDays(3), today.AddDays(4), 4);
    t.Assert(rooms.All(r => r.Capacity >= 4), "aramada yalnızca kapasitesi yeterli odalar listelendi");
});

await runner.Run(4, "Çıkış tarihi girişten önce veya aynı gün olamaz", async t =>
{
    var ada = await t.LoginAsync("misafir@nocturnia.local", Pw);
    var room = await t.RoomIdAsync("102");
    await t.ExpectBusinessError(() => ada.Reservations.CreateAsync(null, room, today.AddDays(5), today.AddDays(5), 1), "aynı gün reddedildi");
    await t.ExpectBusinessError(() => ada.Reservations.CreateAsync(null, room, today.AddDays(5), today.AddDays(3), 1), "önceki gün reddedildi");
    await t.ExpectBusinessError(() => ada.Reservations.CreateAsync(null, room, today.AddDays(-2), today.AddDays(1), 1), "geçmiş giriş tarihi reddedildi");
    // Veritabanı da korur:
    await t.ExpectDbError("INSERT INTO reservations (guest_id, room_id, check_in_date, check_out_date, guest_count, night_count, nightly_rate_snapshot, total_amount, status, created_by) VALUES (1, 1, CURRENT_DATE + 5, CURRENT_DATE + 5, 1, 0, 100, 0, 'Confirmed', 1)",
        "CHECK kısıtı aynı gün kaydı engelledi");
});

await runner.Run(5, "Var olmayan / uygunsuz misafirle rezervasyon oluşturulamaz", async t =>
{
    var desk = await t.LoginAsync("resepsiyon@nocturnia.local", Pw);
    var room = await t.RoomIdAsync("102");
    await t.ExpectBusinessError(() => desk.Reservations.CreateAsync(999999, room, today.AddDays(2), today.AddDays(3), 1), "var olmayan misafir reddedildi");
    await t.ExpectBusinessError(() => desk.Reservations.CreateAsync(null, room, today.AddDays(2), today.AddDays(3), 1), "misafir seçilmeden reddedildi");
    // Misafir, başka misafir adına rezervasyon açamaz: guestId parametresi yok sayılır.
    var ada = await t.LoginAsync("misafir@nocturnia.local", Pw);
    var bora = await t.GuestIdAsync("bora.test@example.com");
    var res = await ada.Reservations.CreateAsync(bora, room, today.AddDays(2), today.AddDays(3), 1);
    t.Assert(res.GuestId == ada.Session.GuestId, "misafirin gönderdiği başka guestId yok sayıldı, kendi adına açıldı");
});

await runner.Run(6, "İptal edilmiş veya reddedilmiş rezervasyona check-in yapılamaz", async t =>
{
    var desk = await t.LoginAsync("resepsiyon@nocturnia.local", Pw);
    var ceren = await t.GuestIdAsync("ceren.deneme@example.com");
    var r = await desk.Reservations.CreateAsync(ceren, await t.RoomIdAsync("102"), today, today.AddDays(1), 1);
    await desk.Reservations.CancelAsync(r.Id);
    await t.ExpectBusinessError(() => desk.FrontDesk.CheckInAsync(r.Id), "iptal edilmiş rezervasyona check-in reddedildi");

    var pendingId = await t.ScalarAsync<long>("SELECT id FROM reservations WHERE status = 'Pending' LIMIT 1");
    await desk.Reservations.RejectAsync(pendingId);
    await t.ExpectBusinessError(() => desk.FrontDesk.CheckInAsync(pendingId), "reddedilmiş rezervasyona check-in reddedildi");
    await t.ExpectBusinessError(() => desk.Reservations.ApproveAsync(pendingId), "reddedilmiş talep tekrar onaylanamadı");
});

await runner.Run(7, "Başarısız kart simülasyonu bakiyeyi düşürmez ve Failed kaydedilir", async t =>
{
    var desk = await t.LoginAsync("resepsiyon@nocturnia.local", Pw);
    var folioId = await t.InHouseFolioIdAsync();
    var before = (await desk.Folios.GetSummaryAsync(folioId)).Balance;
    var result = await desk.Payments.TakePaymentAsync(folioId, 1000m, PaymentMethod.SimulatedCard, false, Guid.NewGuid());
    var after = (await desk.Folios.GetSummaryAsync(folioId)).Balance;
    t.Assert(result.Payment.Status == PaymentStatus.Failed, "ödeme Failed olarak kaydedildi");
    t.Assert(before == after, $"bakiye değişmedi ({Formatting.Money(after)})");
    t.Assert(await t.ScalarAsync<long>($"SELECT count(*) FROM payments WHERE folio_id = {folioId} AND status = 'Failed'") == 1,
        "başarısız deneme izlenebilir şekilde veritabanında");
});

await runner.Run(8, "Kısmi ödemeler bakiyeyi doğru azaltır; toplam borcu aşamaz", async t =>
{
    var desk = await t.LoginAsync("resepsiyon@nocturnia.local", Pw);
    var folioId = await t.InHouseFolioIdAsync();
    var start = (await desk.Folios.GetSummaryAsync(folioId)).Balance;   // 16000 + 1700 - 5000 = 12700
    t.Assert(start == 12700m, $"başlangıç bakiyesi 12.700,00 ₺ ({Formatting.Money(start)})");

    await desk.Payments.TakePaymentAsync(folioId, 2000m, PaymentMethod.Cash, true, Guid.NewGuid());
    await desk.Payments.TakePaymentAsync(folioId, 700.55m, PaymentMethod.SimulatedCard, true, Guid.NewGuid());
    var mid = (await desk.Folios.GetSummaryAsync(folioId)).Balance;
    t.Assert(mid == 9999.45m, $"iki kısmi ödeme sonrası bakiye 9.999,45 ₺ ({Formatting.Money(mid)})");

    await t.ExpectBusinessError(() => desk.Payments.TakePaymentAsync(folioId, 9999.46m, PaymentMethod.Cash, true, Guid.NewGuid()),
        "kalan borcu 1 kuruş aşan ödeme reddedildi");
    await t.ExpectBusinessError(() => desk.Payments.TakePaymentAsync(folioId, 0m, PaymentMethod.Cash, true, Guid.NewGuid()),
        "sıfır tutarlı ödeme reddedildi");

    // Eşzamanlı iki ödeme toplamda borcu aşamaz (folio satır kilidi)
    var deskB = await t.LoginAsync("manager@nocturnia.local", Pw);
    var outcomes = await Task.WhenAll(
        Try(() => desk.Payments.TakePaymentAsync(folioId, 6000m, PaymentMethod.Cash, true, Guid.NewGuid())),
        Try(() => deskB.Payments.TakePaymentAsync(folioId, 6000m, PaymentMethod.Cash, true, Guid.NewGuid())));
    t.Assert(outcomes.Count(ok => ok) == 1, "eşzamanlı 6.000 + 6.000 ödemeden yalnızca biri kabul edildi");
    var end = (await desk.Folios.GetSummaryAsync(folioId)).Balance;
    t.Assert(end == 3999.45m, $"bakiye negatife düşmedi ({Formatting.Money(end)})");
    await desk.Payments.TakePaymentAsync(folioId, 3999.45m, PaymentMethod.Cash, true, Guid.NewGuid());
    t.Assert((await desk.Folios.GetSummaryAsync(folioId)).Balance == 0m, "birden fazla ödemeyle bakiye sıfırlandı");
});

await runner.Run(9, "Aynı ödeme isteğinin tekrarı çift tahsilata yol açmaz", async t =>
{
    var desk = await t.LoginAsync("resepsiyon@nocturnia.local", Pw);
    var folioId = await t.InHouseFolioIdAsync();
    var key = Guid.NewGuid();
    var first = await desk.Payments.TakePaymentAsync(folioId, 500m, PaymentMethod.Cash, true, key);
    var again = await desk.Payments.TakePaymentAsync(folioId, 500m, PaymentMethod.Cash, true, key);
    t.Assert(!first.WasDuplicate && again.WasDuplicate && again.Payment.Id == first.Payment.Id, "tekrar istek aynı kaydı döndürdü");

    // Çift tıklama: aynı anahtarla eşzamanlı iki istek
    var key2 = Guid.NewGuid();
    var deskB = await t.LoginAsync("resepsiyon@nocturnia.local", Pw);
    await Task.WhenAll(
        desk.Payments.TakePaymentAsync(folioId, 300m, PaymentMethod.Cash, true, key2),
        deskB.Payments.TakePaymentAsync(folioId, 300m, PaymentMethod.Cash, true, key2));
    t.Assert(await t.ScalarAsync<long>($"SELECT count(*) FROM payments WHERE idempotency_key = '{key2}'") == 1,
        "eşzamanlı çift istek tek kayıt oluşturdu");
    var balance = (await desk.Folios.GetSummaryAsync(folioId)).Balance;
    t.Assert(balance == 12700m - 800m, $"bakiye yalnızca bir kez düştü ({Formatting.Money(balance)})");
});

await runner.Run(10, "Folio = Toplam Ücretler - Başarılı Ödemeler (kuruşu kuruşuna)", async t =>
{
    var desk = await t.LoginAsync("resepsiyon@nocturnia.local", Pw);
    var folioId = await t.InHouseFolioIdAsync();
    var minibar = await t.ScalarAsync<long>("SELECT id FROM services WHERE name = 'Minibar'");
    var laundry = await t.ScalarAsync<long>("SELECT id FROM services WHERE name = 'Laundry'");
    await desk.Folios.AddServiceChargeAsync(folioId, minibar, 3);   // 750,00
    await desk.Folios.AddServiceChargeAsync(folioId, laundry, 7);   // 1.050,00
    await desk.Payments.TakePaymentAsync(folioId, 1234.56m, PaymentMethod.SimulatedCard, true, Guid.NewGuid());
    await desk.Payments.TakePaymentAsync(folioId, 99.99m, PaymentMethod.SimulatedCard, false, Guid.NewGuid());

    var s = await desk.Folios.GetSummaryAsync(folioId);
    var expectedCharges = 16000m + 1700m + 750m + 1050m;
    var expectedPaid = 5000m + 1234.56m;
    t.Assert(s.TotalCharges == expectedCharges, $"toplam ücret {Formatting.Money(s.TotalCharges)}");
    t.Assert(s.TotalPaid == expectedPaid, $"başarılı ödemeler {Formatting.Money(s.TotalPaid)} (başarısız 99,99 hariç)");
    t.Assert(s.Balance == expectedCharges - expectedPaid, $"bakiye {Formatting.Money(s.Balance)} = 13.265,44 ₺");
    var dbBalance = await t.ScalarAsync<decimal>($"""
        SELECT (SELECT sum(total_amount) FROM folio_charges WHERE folio_id = {folioId})
             - (SELECT sum(amount) FROM payments WHERE folio_id = {folioId} AND status = 'Successful')
        """);
    t.Assert(dbBalance == s.Balance, "SQL ile hesaplanan bakiye uygulamayla aynı");

    // Fiyat snapshot'ı: hizmet fiyatı değişse de geçmiş satır değişmez
    var manager = await t.LoginAsync("manager@nocturnia.local", Pw);
    var svc = (await manager.Catalog.GetAllAsync(true)).First(x => x.Id == minibar);
    svc.UnitPrice = 999m;
    await manager.Catalog.SaveAsync(svc);
    var after = await desk.Folios.GetSummaryAsync(folioId);
    t.Assert(after.Balance == s.Balance, "hizmet fiyatı değişince eski folio satırları değişmedi");
});

await runner.Run(11, "Bakiye varken check-out yapılamaz ve folio kapanmaz", async t =>
{
    var desk = await t.LoginAsync("resepsiyon@nocturnia.local", Pw);
    var resId = await t.ScalarAsync<long>("SELECT id FROM reservations WHERE status = 'CheckedIn'");
    var folioId = await t.InHouseFolioIdAsync();
    await t.ExpectBusinessError(() => desk.FrontDesk.CheckOutAsync(resId), "bakiye 12.700 ₺ iken check-out reddedildi");
    t.Assert(await t.ScalarAsync<string>($"SELECT status FROM folios WHERE id = {folioId}") == "Open", "folio açık kaldı");
    t.Assert(await t.ScalarAsync<string>($"SELECT status FROM reservations WHERE id = {resId}") == "CheckedIn", "rezervasyon CheckedIn kaldı");

    await desk.Payments.TakePaymentAsync(folioId, 12700m, PaymentMethod.Cash, true, Guid.NewGuid());
    await desk.FrontDesk.CheckOutAsync(resId);
    t.Assert(await t.ScalarAsync<string>($"SELECT status FROM folios WHERE id = {folioId}") == "Closed", "bakiye sıfırlanınca check-out yapıldı, folio kapandı");
    var minibar = await t.ScalarAsync<long>("SELECT id FROM services WHERE name = 'Minibar'");
    await t.ExpectBusinessError(() => desk.Folios.AddServiceChargeAsync(folioId, minibar, 1), "kapalı folio'ya ücret eklenemedi");
});

await runner.Run(12, "Check-out sonrası oda Cleaning olur; temizlik bitmeden check-in'e açılmaz", async t =>
{
    var desk = await t.LoginAsync("resepsiyon@nocturnia.local", Pw);
    var resId = await t.ScalarAsync<long>("SELECT id FROM reservations WHERE status = 'CheckedIn'");
    await desk.Payments.TakePaymentAsync(await t.InHouseFolioIdAsync(), 12700m, PaymentMethod.Cash, true, Guid.NewGuid());
    await desk.FrontDesk.CheckOutAsync(resId);
    var room202 = await t.RoomIdAsync("202");
    t.Assert(await t.ScalarAsync<string>($"SELECT status FROM rooms WHERE id = {room202}") == "Cleaning", "oda Cleaning oldu");
    var taskId = await t.ScalarAsync<long>($"SELECT id FROM housekeeping_tasks WHERE room_id = {room202} AND status = 'Dirty'");
    t.Assert(taskId > 0, "housekeeping için Dirty görev açıldı");

    var ceren = await t.GuestIdAsync("ceren.deneme@example.com");
    var newRes = await desk.Reservations.CreateAsync(ceren, room202, today, today.AddDays(1), 1);
    await t.ExpectBusinessError(() => desk.FrontDesk.CheckInAsync(newRes.Id), "temizlikteki odaya check-in reddedildi");

    var hk = await t.LoginAsync("temizlik@nocturnia.local", Pw);
    await hk.Housekeeping.AdvanceAsync(taskId);   // Dirty -> Cleaning
    await hk.Housekeeping.AdvanceAsync(taskId);   // Cleaning -> Clean
    await t.ExpectAuthError(() => hk.Housekeeping.AdvanceAsync(taskId), "kontrol adımı kat görevlisine kapalı");
    var manager = await t.LoginAsync("manager@nocturnia.local", Pw);
    await manager.Housekeeping.AdvanceAsync(taskId); // Clean -> Inspected
    t.Assert(await t.ScalarAsync<string>($"SELECT status FROM rooms WHERE id = {room202}") == "Available", "kontrol sonrası oda Available");
    await desk.FrontDesk.CheckInAsync(newRes.Id);
    t.Assert(await t.ScalarAsync<string>($"SELECT status FROM rooms WHERE id = {room202}") == "Occupied", "temizlik sonrası check-in yapıldı");
});

await runner.Run(13, "Maintenance oda rezervasyon ve check-in'e kapalı", async t =>
{
    var desk = await t.LoginAsync("resepsiyon@nocturnia.local", Pw);
    var ceren = await t.GuestIdAsync("ceren.deneme@example.com");
    var room204 = await t.RoomIdAsync("204");
    var search = await desk.Rooms.SearchAvailableAsync(today.AddDays(1), today.AddDays(2), 1);
    t.Assert(search.All(r => r.Id != room204), "bakımdaki oda aramada yok");
    await t.ExpectBusinessError(() => desk.Reservations.CreateAsync(ceren, room204, today.AddDays(1), today.AddDays(2), 1), "bakımdaki odaya rezervasyon reddedildi");

    var room203 = await t.RoomIdAsync("203");
    var r = await desk.Reservations.CreateAsync(ceren, room203, today, today.AddDays(2), 1);
    var manager = await t.LoginAsync("manager@nocturnia.local", Pw);
    await t.ExpectAuthError(() => desk.Rooms.ChangeStatusAsync(room203, RoomStatus.Maintenance), "resepsiyon odayı bakıma alamaz");
    await manager.Rooms.ChangeStatusAsync(room203, RoomStatus.Maintenance);
    await t.ExpectBusinessError(() => desk.FrontDesk.CheckInAsync(r.Id), "bakıma alınan odaya check-in reddedildi");
    await manager.Rooms.ChangeStatusAsync(room203, RoomStatus.Available);
    await desk.FrontDesk.CheckInAsync(r.Id);
    t.Assert(await t.ScalarAsync<string>($"SELECT status FROM rooms WHERE id = {room203}") == "Occupied", "bakımdan çıkınca check-in yapıldı");
});

await runner.Run(14, "Yetkisiz rol yönetim/ödeme işlemlerine erişemez", async t =>
{
    var folioId = await t.InHouseFolioIdAsync();
    var hk = await t.LoginAsync("temizlik@nocturnia.local", Pw);
    var ada = await t.LoginAsync("misafir@nocturnia.local", Pw);
    var desk = await t.LoginAsync("resepsiyon@nocturnia.local", Pw);
    await t.ExpectAuthError(() => hk.Payments.TakePaymentAsync(folioId, 10m, PaymentMethod.Cash, true, Guid.NewGuid()), "Housekeeping ödeme alamaz");
    await t.ExpectAuthError(() => ada.Payments.TakePaymentAsync(folioId, 10m, PaymentMethod.Cash, true, Guid.NewGuid()), "Guest ödeme alamaz");
    await t.ExpectAuthError(() => ada.Reservations.SearchAsync(null, null, null, null), "Guest tüm rezervasyonları listeleyemez");
    await t.ExpectAuthError(() => ada.Rooms.SaveRoomAsync(new Room { RoomNumber = "999", RoomTypeId = 1, Capacity = 1 }), "Guest oda ekleyemez");
    await t.ExpectAuthError(() => desk.Rooms.SaveRoomAsync(new Room { RoomNumber = "999", RoomTypeId = 1, Capacity = 1 }), "Resepsiyon oda ekleyemez");
    await t.ExpectAuthError(() => desk.Employees.GetAllAsync(), "Resepsiyon personel listesine erişemez");
    await t.ExpectAuthError(() => desk.Reports.GetCollectionsAsync(today, today), "Resepsiyon raporlara erişemez");
    await t.ExpectAuthError(() => hk.FrontDesk.CheckInAsync(1), "Housekeeping check-in yapamaz");
    var manager = await t.LoginAsync("manager@nocturnia.local", Pw);
    await t.ExpectAuthError(() => manager.Settings.SetApprovalModeAsync(ApprovalMode.Automatic), "Manager sistem ayarını değiştiremez");
    await t.ExpectAuthError(() => manager.Employees.SaveAsync(new Employee { FirstName = "X", LastName = "Y", Email = "x@y.com", Role = UserRole.Admin, HireDate = today, IsActive = true }, "Parola123"),
        "Manager Admin hesabı oluşturamaz");
    var anon = t.NewServices();
    await t.ExpectAuthError(() => anon.Rooms.GetRoomsAsync(), "oturumsuz erişim reddedildi");
});

await runner.Run(15, "Misafir başka misafirin rezervasyon/folio bilgisine erişemez", async t =>
{
    var ada = await t.LoginAsync("misafir@nocturnia.local", Pw);
    var boraRes = await t.ScalarAsync<long>("SELECT id FROM reservations WHERE status = 'CheckedIn'");
    var boraFolio = await t.InHouseFolioIdAsync();
    await t.ExpectAuthError(() => ada.Reservations.GetAsync(boraRes), "başka misafirin rezervasyonu ID ile açılamadı");
    await t.ExpectAuthError(() => ada.Folios.GetSummaryAsync(boraFolio), "başka misafirin folio'su açılamadı");
    await t.ExpectAuthError(() => ada.Folios.GetSummaryByReservationAsync(boraRes), "rezervasyon üzerinden folio açılamadı");
    var cerenRes = await t.ScalarAsync<long>("SELECT id FROM reservations WHERE status = 'Confirmed' LIMIT 1");
    await t.ExpectAuthError(() => ada.Reservations.CancelAsync(cerenRes), "başka misafirin rezervasyonu iptal edilemedi");
    var mine = await ada.Reservations.GetMyReservationsAsync();
    t.Assert(mine.Count > 0 && mine.All(r => r.GuestId == ada.Session.GuestId), "'Rezervasyonlarım' yalnızca kendi kayıtlarını içeriyor");
});

await runner.Run(16, "PostgreSQL kapalıyken uygulama çökmez, bağlantı hatası tanınır", async t =>
{
    var badCs = new NpgsqlConnectionStringBuilder(connectionString) { Port = 1, Timeout = 2 }.ConnectionString;
    await using var badDb = new DbConnectionFactory(badCs);
    var services = new AppServices(badDb);
    try
    {
        await services.Auth.LoginAsync("admin@nocturnia.local", Pw);
        t.Assert(false, "bağlantı hatası bekleniyordu");
    }
    catch (Exception ex)
    {
        t.Assert(DbErrorClassifier.IsConnectionError(ex), $"hata 'veritabanına ulaşılamıyor' olarak sınıflandı ({ex.GetType().Name})");
        t.Assert(ex is not BusinessException, "iş hatasıyla karıştırılmadı; arayüz 'Tekrar dene' sunabilir");
    }
    t.Assert(!DbErrorClassifier.IsConnectionError(new BusinessException("x")), "iş hatası bağlantı hatası sayılmadı");
});

await runner.Run(17, "Check-in/check-out ara adımı hata verirse transaction tümüyle geri alınır", async t =>
{
    var desk = await t.LoginAsync("resepsiyon@nocturnia.local", Pw);
    var cerenRes = await t.ScalarAsync<long>("SELECT id FROM reservations WHERE status = 'Confirmed' LIMIT 1");
    var room = await t.ScalarAsync<long>($"SELECT room_id FROM reservations WHERE id = {cerenRes}");

    // Folio ekleme adımında hata oluşturmak için geçici tetikleyici (yalnızca test).
    await t.ExecAsync("""
        CREATE FUNCTION fail_once() RETURNS trigger LANGUAGE plpgsql AS $$ BEGIN RAISE EXCEPTION 'test hatası'; END $$;
        CREATE TRIGGER trg_fail_folio BEFORE INSERT ON folio_charges FOR EACH ROW EXECUTE FUNCTION fail_once();
        """);
    await t.ExpectAnyError(() => desk.FrontDesk.CheckInAsync(cerenRes), "check-in, ücret yazma adımında hata verdi");
    t.Assert(await t.ScalarAsync<string>($"SELECT status FROM reservations WHERE id = {cerenRes}") == "Confirmed", "rezervasyon Confirmed'a geri döndü");
    t.Assert(await t.ScalarAsync<string>($"SELECT status FROM rooms WHERE id = {room}") == "Available", "oda Available'a geri döndü");
    t.Assert(await t.ScalarAsync<long>($"SELECT count(*) FROM folios WHERE reservation_id = {cerenRes}") == 0, "açılan folio geri alındı");
    await t.ExecAsync("DROP TRIGGER trg_fail_folio ON folio_charges;");

    // Check-out: housekeeping görevi yazılırken hata
    var boraRes = await t.ScalarAsync<long>("SELECT id FROM reservations WHERE status = 'CheckedIn'");
    var folioId = await t.InHouseFolioIdAsync();
    await desk.Payments.TakePaymentAsync(folioId, 12700m, PaymentMethod.Cash, true, Guid.NewGuid());
    await t.ExecAsync("CREATE TRIGGER trg_fail_hk BEFORE INSERT ON housekeeping_tasks FOR EACH ROW EXECUTE FUNCTION fail_once();");
    await t.ExpectAnyError(() => desk.FrontDesk.CheckOutAsync(boraRes), "check-out, temizlik görevi adımında hata verdi");
    t.Assert(await t.ScalarAsync<string>($"SELECT status FROM reservations WHERE id = {boraRes}") == "CheckedIn", "rezervasyon CheckedIn kaldı");
    t.Assert(await t.ScalarAsync<string>($"SELECT status FROM folios WHERE id = {folioId}") == "Open", "folio açık kaldı");
    t.Assert(await t.ScalarAsync<string>("SELECT status FROM rooms WHERE room_number = '202'") == "Occupied", "oda Occupied kaldı");
    await t.ExecAsync("DROP TRIGGER trg_fail_hk ON housekeeping_tasks; DROP FUNCTION fail_once();");

    // Çift check-in koruması
    await desk.FrontDesk.CheckInAsync(cerenRes);
    await t.ExpectBusinessError(() => desk.FrontDesk.CheckInAsync(cerenRes), "aynı rezervasyona ikinci check-in reddedildi");
    t.Assert(await t.ScalarAsync<long>($"SELECT count(*) FROM folio_charges c JOIN folios f ON f.id = c.folio_id WHERE f.reservation_id = {cerenRes} AND c.charge_type = 'Accommodation'") == 1,
        "oda ücreti yalnızca bir kez yazıldı");
});

await runner.Run(18, "Ek: fiyat önceliği ve snapshot (oda özel fiyatı > kategori fiyatı)", async t =>
{
    var desk = await t.LoginAsync("resepsiyon@nocturnia.local", Pw);
    var ceren = await t.GuestIdAsync("ceren.deneme@example.com");
    var r104 = await desk.Reservations.CreateAsync(ceren, await t.RoomIdAsync("104"), today.AddDays(10), today.AddDays(13), 1);
    t.Assert(r104.NightlyRateSnapshot == 2000m && r104.TotalAmount == 6000m, "özel fiyatlı oda: 3 x 2.000 = 6.000 ₺");
    var r102 = await desk.Reservations.CreateAsync(ceren, await t.RoomIdAsync("102"), today.AddDays(10), today.AddDays(12), 1);
    t.Assert(r102.NightlyRateSnapshot == 2500m && r102.TotalAmount == 5000m, "özel fiyatsız oda kategori fiyatını kullandı");

    var manager = await t.LoginAsync("manager@nocturnia.local", Pw);
    var standard = (await manager.Rooms.GetRoomTypesAsync()).First(x => x.Name == "Standard");
    standard.BaseNightlyRate = 3000m;
    await manager.Rooms.SaveRoomTypeAsync(standard);
    var reloaded = await desk.Reservations.GetAsync(r102.Id);
    t.Assert(reloaded.TotalAmount == 5000m, "kategori fiyatı değişti, eski rezervasyon tutarı değişmedi");
});

await runner.Run(19, "Ek: gösterge paneli, raporlar, personel ve kat hizmetleri sorguları", async t =>
{
    var manager = await t.LoginAsync("manager@nocturnia.local", Pw);
    var stats = await manager.Reports.GetDashboardStatsAsync();
    t.Assert(stats.TotalRooms == 10 && stats.OccupiedRooms == 1 && stats.CleaningRooms == 1 && stats.MaintenanceRooms == 1,
        $"oda sayıları doğru (toplam {stats.TotalRooms}, dolu {stats.OccupiedRooms}, temizlikte {stats.CleaningRooms}, bakımda {stats.MaintenanceRooms})");
    t.Assert(stats.TodayArrivals == 1 && stats.PendingReservations == 1, "bugünkü giriş 1, bekleyen talep 1");
    t.Assert(stats.TodayCollection == 5000m, $"bugünkü tahsilat {Formatting.Money(stats.TodayCollection)}");
    var from = today.AddDays(-7); var to = today.AddDays(7);
    t.Assert((await manager.Reports.GetCollectionsAsync(from, to)).Sum(r => r.Total) == 5000m, "tahsilat raporu yalnızca başarılı ödemeleri topladı");
    var occ = await manager.Reports.GetOccupancyAsync(from, to);
    t.Assert(occ.Count == 15 && occ.Any(r => r.OccupiedRooms == 1), "doluluk raporu günlük satır üretti");
    t.Assert((await manager.Reports.GetServiceUsageAsync(from, to)).Any(r => r.ServiceName == "Restaurant" && r.TotalAmount == 1700m), "hizmet kullanım raporu");
    t.Assert((await manager.Reports.GetReservationStatusAsync(from, to)).Sum(r => r.Count) >= 2, "rezervasyon durum raporu");
    t.Assert((await manager.Reports.GetGuestStaysAsync(from, to)).Count == 1, "misafir konaklama raporu");

    var id = await manager.Employees.SaveAsync(new Employee { FirstName = "Yeni", LastName = "Resepsiyon", Email = "yeni@nocturnia.local",
        Role = UserRole.Receptionist, HireDate = today, IsActive = true }, "Parola123");
    var newbie = await t.LoginAsync("yeni@nocturnia.local", "Parola123");
    t.Assert(newbie.Session.Role == UserRole.Receptionist, "Manager'ın açtığı personel hesabı giriş yapabildi");
    var emp = (await manager.Employees.GetAllAsync()).First(e => e.Id == id);
    emp.IsActive = false;
    await manager.Employees.SaveAsync(emp, null);
    await t.ExpectBusinessError(() => t.LoginAsync("yeni@nocturnia.local", "Parola123"), "pasifleştirilen personel giriş yapamadı");

    var hk = await t.LoginAsync("temizlik@nocturnia.local", Pw);
    t.Assert((await hk.Housekeeping.GetTasksAsync(true)).Count == 1, "kat görevlisi kendi görevini görüyor");
    var audit = await manager.Reports.GetAuditLogsAsync();
    t.Assert(audit.Any(a => a.Action == "Login") && audit.Any(a => a.EntityType == "Employee"), $"audit log kayıtları tutuldu ({audit.Count} kayıt)");
    t.Assert(audit.All(a => a.Description is null || !a.Description.Contains("Parola123")), "audit log'da parola yok");
});

await runner.Run(20, "Ek: hizmet talebi teslim edilince talep anındaki fiyatla folio'ya yazılır, iki kez teslim edilemez", async t =>
{
    var ada = await t.LoginAsync("misafir@nocturnia.local", Pw);
    var desk = await t.LoginAsync("resepsiyon@nocturnia.local", Pw);
    var roomService = await t.ScalarAsync<long>("SELECT id FROM services WHERE name = 'Room Service'");
    await t.ExpectBusinessError(() => ada.ServiceOrders.RequestAsync(roomService, 1, null), "konaklama yokken talep reddedildi");

    var adaGuest = await t.GuestIdAsync("misafir@nocturnia.local");
    var res = await desk.Reservations.CreateAsync(adaGuest, await t.RoomIdAsync("203"), today, today.AddDays(2), 1);
    await desk.FrontDesk.CheckInAsync(res.Id);
    t.Assert((await ada.ServiceOrders.GetMyStayAsync())?.Id == res.Id, "misafirin aktif konaklaması bulundu");

    var orderId = await ada.ServiceOrders.RequestAsync(roomService, 2, "Akşam 20:00");
    var folioId = await t.ScalarAsync<long>($"SELECT id FROM folios WHERE reservation_id = {res.Id}");
    t.Assert(await t.ScalarAsync<long>($"SELECT count(*) FROM folio_charges WHERE folio_id = {folioId} AND charge_type = 'Service'") == 0,
        "talep anında folio'ya ücret yazılmadı");

    await t.ExecAsync($"UPDATE services SET unit_price = 999.00 WHERE id = {roomService}");
    await desk.ServiceOrders.DeliverAsync(orderId);
    t.Assert(await t.ScalarAsync<decimal>($"SELECT total_amount FROM folio_charges WHERE folio_id = {folioId} AND charge_type = 'Service'") == 900m,
        "teslimde talep anındaki fiyat (2 x 450 ₺) yazıldı, sonraki fiyat değişikliği etkilemedi");
    t.Assert(await t.ScalarAsync<string>($"SELECT status FROM service_orders WHERE id = {orderId}") == "Delivered", "talep Delivered oldu");
    t.Assert(await t.ScalarAsync<bool>($"SELECT folio_charge_id IS NOT NULL FROM service_orders WHERE id = {orderId}"), "talep folio satırına bağlandı");

    await t.ExpectBusinessError(() => desk.ServiceOrders.DeliverAsync(orderId), "aynı talep ikinci kez teslim edilemedi");
    await t.ExpectBusinessError(() => ada.ServiceOrders.CancelAsync(orderId), "teslim edilmiş talep iptal edilemedi");

    // Eşzamanlı iki teslim isteği: satır kilidi yalnızca birine izin vermeli.
    var second = await ada.ServiceOrders.RequestAsync(roomService, 1, null);
    var deskB = await t.LoginAsync("manager@nocturnia.local", Pw);
    var results = await Task.WhenAll(Try(() => desk.ServiceOrders.DeliverAsync(second)), Try(() => deskB.ServiceOrders.DeliverAsync(second)));
    t.Assert(results.Count(ok => ok) == 1, "eşzamanlı iki teslimden yalnızca biri başarılı oldu");
    t.Assert(await t.ScalarAsync<long>($"SELECT count(*) FROM folio_charges WHERE folio_id = {folioId} AND charge_type = 'Service'") == 2,
        "folio'da tam olarak iki hizmet satırı var");
});

await runner.Run(21, "Ek: hizmet talebinde yetki, sahiplik, iptal ve check-out kuralları", async t =>
{
    var ada = await t.LoginAsync("misafir@nocturnia.local", Pw);
    var desk = await t.LoginAsync("resepsiyon@nocturnia.local", Pw);
    var hk = await t.LoginAsync("temizlik@nocturnia.local", Pw);
    var minibar = await t.ScalarAsync<long>("SELECT id FROM services WHERE name = 'Minibar'");
    var adaGuest = await t.GuestIdAsync("misafir@nocturnia.local");
    var res = await desk.Reservations.CreateAsync(adaGuest, await t.RoomIdAsync("203"), today, today.AddDays(1), 1);
    await desk.FrontDesk.CheckInAsync(res.Id);

    var orderId = await ada.ServiceOrders.RequestAsync(minibar, 1, null);
    await t.ExpectAuthError(() => hk.ServiceOrders.DeliverAsync(orderId), "kat görevlisi talebi teslim edemez");
    await t.ExpectAuthError(() => ada.ServiceOrders.DeliverAsync(orderId), "misafir kendi talebini teslim edemez");
    await t.ExpectAuthError(() => hk.ServiceOrders.SearchAsync(true), "kat görevlisi talep listesini göremez");
    await t.ExpectAuthError(() => desk.ServiceOrders.RequestAsync(minibar, 1, null), "personel misafir adına talep API'sini kullanamaz");
    await t.ExpectBusinessError(() => ada.ServiceOrders.RequestAsync(minibar, 0, null), "sıfır miktar reddedildi");

    var anon = t.NewServices();
    await anon.Auth.RegisterGuestAsync("Deniz", "Ikinci", "ikinci@example.com", null, "Parola123", "Parola123");
    var other = await t.LoginAsync("ikinci@example.com", "Parola123");
    await t.ExpectAuthError(() => other.ServiceOrders.CancelAsync(orderId), "başka misafirin talebi iptal edilemedi");
    t.Assert((await other.ServiceOrders.GetMyOrdersAsync()).Count == 0, "'Taleplerim' başka misafirin talebini göstermiyor");
    await t.ExpectBusinessError(() => other.ServiceOrders.RequestAsync(minibar, 1, null), "konaklaması olmayan misafir talep veremez");

    await t.ExecAsync($"UPDATE services SET is_active = false WHERE id = {minibar}");
    await t.ExpectBusinessError(() => ada.ServiceOrders.RequestAsync(minibar, 1, null), "satıştan kaldırılan hizmet talep edilemedi");
    await t.ExecAsync($"UPDATE services SET is_active = true WHERE id = {minibar}");

    await ada.ServiceOrders.CancelAsync(orderId);
    t.Assert(await t.ScalarAsync<string>($"SELECT status FROM service_orders WHERE id = {orderId}") == "Cancelled", "misafir bekleyen talebini iptal etti");
    await t.ExpectBusinessError(() => desk.ServiceOrders.DeliverAsync(orderId), "iptal edilmiş talep teslim edilemedi");

    var pending = await ada.ServiceOrders.RequestAsync(minibar, 2, null);
    var folioId = await t.ScalarAsync<long>($"SELECT id FROM folios WHERE reservation_id = {res.Id}");
    var balance = await t.ScalarAsync<decimal>($"""
        SELECT (SELECT coalesce(sum(total_amount), 0) FROM folio_charges WHERE folio_id = {folioId})
             - (SELECT coalesce(sum(amount), 0) FROM payments WHERE folio_id = {folioId} AND status = 'Successful')
        """);
    await desk.Payments.TakePaymentAsync(folioId, balance, PaymentMethod.Cash, true, Guid.NewGuid());
    await desk.FrontDesk.CheckOutAsync(res.Id);
    t.Assert(await t.ScalarAsync<string>($"SELECT status FROM service_orders WHERE id = {pending}") == "Cancelled",
        "check-out sırasında teslim edilmemiş talep iptal edildi");
    await t.ExpectBusinessError(() => ada.ServiceOrders.RequestAsync(minibar, 1, null), "check-out sonrası talep reddedildi");
    t.Assert(await t.ScalarAsync<long>("SELECT count(*) FROM audit_logs WHERE entity_type = 'ServiceOrder'") >= 3, "talep işlemleri audit log'a yazıldı");
});

return runner.Summarize();

static async Task<bool> Try(Func<Task> action)
{
    try { await action(); return true; }
    catch (BusinessException) { return false; }
}
