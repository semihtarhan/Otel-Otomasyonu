-- =====================================================================
-- Nocturnia - Örnek başlangıç verileri (gerçek kişisel bilgi içermez)
-- schema.sql'den SONRA çalıştırın.
--
-- Demo hesapları (hepsinin parolası: Nocturnia123!)
--   admin@nocturnia.local      Admin
--   manager@nocturnia.local    Manager
--   resepsiyon@nocturnia.local Receptionist
--   temizlik@nocturnia.local   Housekeeping
--   misafir@nocturnia.local    Guest
-- =====================================================================

BEGIN;

INSERT INTO roles (name, description) VALUES
    ('Guest',        'Müşteri portalı kullanıcısı'),
    ('Receptionist', 'Resepsiyon: rezervasyon, check-in/out, folio ve ödeme'),
    ('Housekeeping', 'Kat hizmetleri: temizlik görevleri'),
    ('Manager',      'Otel müdürü: operasyon, raporlar, personel, hizmet kataloğu'),
    ('Admin',        'Sistem yöneticisi: tüm modüller ve ayarlar');

INSERT INTO users (role_id, email, password_hash) VALUES
    ((SELECT id FROM roles WHERE name = 'Admin'),        'admin@nocturnia.local',      '$2b$11$siJo0KdJt1t4dJ8hGPKJi.FLhwU9fIAY/yBkN.iho3FNiJTQVG2LC'),
    ((SELECT id FROM roles WHERE name = 'Manager'),      'manager@nocturnia.local',    '$2b$11$F2ERpLDUuyUjmBDRpGtt9OholKPLoXdKi0jDQSXG22HveuLD58wlS'),
    ((SELECT id FROM roles WHERE name = 'Receptionist'), 'resepsiyon@nocturnia.local', '$2b$11$iOKecgGZpVgLlHStUB2ZbejTtmxcn3KhlDgvPrrqvW9XD574x7Qbm'),
    ((SELECT id FROM roles WHERE name = 'Housekeeping'), 'temizlik@nocturnia.local',   '$2b$11$qw98dfvT4acuCG3Y9bFkfuoDsUcUicpIqxp1sbg0IAYUrYnmkWZzO'),
    ((SELECT id FROM roles WHERE name = 'Guest'),        'misafir@nocturnia.local',    '$2b$11$8/elImi8kzPhXdS.d/r4l.8m8nJpFj0cdnsl885ZGKOSQdAIkSn32');

INSERT INTO employees (user_id, first_name, last_name, phone, hire_date) VALUES
    ((SELECT id FROM users WHERE email = 'admin@nocturnia.local'),      'Sistem',  'Yöneticisi', '0500 000 00 01', DATE '2024-01-15'),
    ((SELECT id FROM users WHERE email = 'manager@nocturnia.local'),    'Deniz',   'Yılmaz',     '0500 000 00 02', DATE '2024-03-01'),
    ((SELECT id FROM users WHERE email = 'resepsiyon@nocturnia.local'), 'Ece',     'Kaya',       '0500 000 00 03', DATE '2025-06-10'),
    ((SELECT id FROM users WHERE email = 'temizlik@nocturnia.local'),   'Mert',    'Demir',      '0500 000 00 04', DATE '2025-09-20');

INSERT INTO guests (user_id, first_name, last_name, phone, email) VALUES
    ((SELECT id FROM users WHERE email = 'misafir@nocturnia.local'), 'Ada', 'Örnek', '0555 111 11 11', 'misafir@nocturnia.local'),
    (NULL, 'Bora',  'Test',   '0555 222 22 22', 'bora.test@example.com'),
    (NULL, 'Ceren', 'Deneme', '0555 333 33 33', 'ceren.deneme@example.com');

INSERT INTO room_types (name, description, base_nightly_rate, default_capacity) VALUES
    ('Standard', 'Çift kişilik yatak, çalışma masası, şehir manzarası.',               2500.00, 2),
    ('Deluxe',   'Geniş oda, oturma köşesi, balkon ve deniz manzarası.',                4000.00, 3),
    ('Suite',    'Ayrı oturma odası, jakuzi, panoramik manzara ve VIP karşılama.',      7500.00, 4);

INSERT INTO rooms (room_number, room_type_id, floor, capacity, custom_nightly_rate, status) VALUES
    ('101', (SELECT id FROM room_types WHERE name = 'Standard'), 1, 2, NULL,    'Available'),
    ('102', (SELECT id FROM room_types WHERE name = 'Standard'), 1, 2, NULL,    'Available'),
    ('103', (SELECT id FROM room_types WHERE name = 'Standard'), 1, 2, NULL,    'Cleaning'),
    ('104', (SELECT id FROM room_types WHERE name = 'Standard'), 1, 1, 2000.00, 'Available'),
    ('201', (SELECT id FROM room_types WHERE name = 'Deluxe'),   2, 3, NULL,    'Available'),
    ('202', (SELECT id FROM room_types WHERE name = 'Deluxe'),   2, 3, NULL,    'Occupied'),
    ('203', (SELECT id FROM room_types WHERE name = 'Deluxe'),   2, 2, 3600.00, 'Available'),
    ('204', (SELECT id FROM room_types WHERE name = 'Deluxe'),   2, 3, NULL,    'Maintenance'),
    ('301', (SELECT id FROM room_types WHERE name = 'Suite'),    3, 4, NULL,    'Available'),
    ('302', (SELECT id FROM room_types WHERE name = 'Suite'),    3, 4, 8500.00, 'Available');

INSERT INTO services (name, description, unit_price) VALUES
    ('Restaurant',   'Restoran harcaması (kişi başı menü)',  850.00),
    ('Spa & Pool',   'Spa ve kapalı havuz girişi',           1200.00),
    ('Room Service', 'Oda servisi siparişi',                  450.00),
    ('Laundry',      'Çamaşır yıkama ve ütü (parça)',         150.00),
    ('Parking',      'Kapalı otopark (gecelik)',              300.00),
    ('Minibar',      'Minibar tüketimi',                      250.00);

INSERT INTO app_settings (setting_key, setting_value) VALUES
    ('ReservationApprovalMode', 'StaffApproval');

-- ---------------------------------------------------------------------
-- Demo rezervasyonları (tarihler bugüne göre hesaplanır)
-- ---------------------------------------------------------------------
-- 1) Konaklayan misafir: Bora Test, oda 202, 2 gün önce giriş, 2 gün sonra çıkış
INSERT INTO reservations (guest_id, room_id, check_in_date, check_out_date, guest_count, night_count,
                          nightly_rate_snapshot, total_amount, status, created_by)
SELECT g.id, r.id, CURRENT_DATE - 2, CURRENT_DATE + 2, 2, 4, 4000.00, 16000.00, 'CheckedIn', u.id
FROM guests g, rooms r, users u
WHERE g.email = 'bora.test@example.com' AND r.room_number = '202' AND u.email = 'resepsiyon@nocturnia.local';

INSERT INTO folios (reservation_id, status)
SELECT id, 'Open' FROM reservations WHERE status = 'CheckedIn';

INSERT INTO folio_charges (folio_id, service_id, charge_type, description, quantity, unit_price_snapshot, total_amount, created_by)
SELECT f.id, NULL, 'Accommodation', 'Konaklama - Oda 202 (4 gece)', 4, 4000.00, 16000.00, u.id
FROM folios f, users u WHERE u.email = 'resepsiyon@nocturnia.local';

INSERT INTO folio_charges (folio_id, service_id, charge_type, description, quantity, unit_price_snapshot, total_amount, created_by)
SELECT f.id, s.id, 'Service', s.name, 2, s.unit_price, 2 * s.unit_price, u.id
FROM folios f, services s, users u WHERE s.name = 'Restaurant' AND u.email = 'resepsiyon@nocturnia.local';

INSERT INTO payments (folio_id, amount, method, status, idempotency_key, processed_by)
SELECT f.id, 5000.00, 'Cash', 'Successful', 'a1b2c3d4-0000-4000-8000-000000000001', u.id
FROM folios f, users u WHERE u.email = 'resepsiyon@nocturnia.local';

-- Bekleyen bir hizmet talebi (Bora Test telefonla minibar istedi; resepsiyon kaydetti)
INSERT INTO service_orders (folio_id, service_id, quantity, unit_price_snapshot, note, requested_by)
SELECT f.id, s.id, 1, s.unit_price, 'Telefonla iletildi', u.id
FROM folios f, services s, users u WHERE s.name = 'Minibar' AND u.email = 'resepsiyon@nocturnia.local';

-- 2) Bugün gelecek: Ceren Deneme, oda 101, onaylı
INSERT INTO reservations (guest_id, room_id, check_in_date, check_out_date, guest_count, night_count,
                          nightly_rate_snapshot, total_amount, status, created_by)
SELECT g.id, r.id, CURRENT_DATE, CURRENT_DATE + 3, 2, 3, 2500.00, 7500.00, 'Confirmed', u.id
FROM guests g, rooms r, users u
WHERE g.email = 'ceren.deneme@example.com' AND r.room_number = '101' AND u.email = 'resepsiyon@nocturnia.local';

-- 3) Portal misafiri Ada Örnek: gelecek hafta için onay bekleyen talep, oda 301
INSERT INTO reservations (guest_id, room_id, check_in_date, check_out_date, guest_count, night_count,
                          nightly_rate_snapshot, total_amount, status, created_by)
SELECT g.id, r.id, CURRENT_DATE + 7, CURRENT_DATE + 10, 2, 3, 7500.00, 22500.00, 'Pending', u.id
FROM guests g, rooms r, users u
WHERE g.email = 'misafir@nocturnia.local' AND r.room_number = '301' AND u.email = 'misafir@nocturnia.local';

-- 4) Check-out sonrası temizlik görevi bekleyen oda 103
INSERT INTO housekeeping_tasks (room_id, assigned_employee_id, status, note)
SELECT r.id, e.id, 'Dirty', 'Check-out sonrası standart temizlik'
FROM rooms r, employees e JOIN users u ON u.id = e.user_id
WHERE r.room_number = '103' AND u.email = 'temizlik@nocturnia.local';

COMMIT;
