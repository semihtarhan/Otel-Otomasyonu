-- =====================================================================
-- Nocturnia - PostgreSQL şeması
-- Çalıştırma (PowerShell / CMD):
--   psql -U postgres -c "CREATE DATABASE darknet_pms;"
--   psql -U postgres -d darknet_pms -f SQL/schema.sql
--   psql -U postgres -d darknet_pms -f SQL/seed.sql
-- Not: Script yeniden çalıştırılabilir; mevcut tabloları silip baştan kurar.
-- =====================================================================

BEGIN;

CREATE EXTENSION IF NOT EXISTS btree_gist;

DROP TABLE IF EXISTS audit_logs, service_orders, housekeeping_tasks, payments, folio_charges, folios,
    reservations, services, rooms, room_types, employees, guests, app_settings, users, roles CASCADE;

-- ---------------------------------------------------------------------
-- Kimlik ve profiller
-- ---------------------------------------------------------------------
CREATE TABLE roles (
    id          BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name        TEXT NOT NULL UNIQUE
                CHECK (name IN ('Guest', 'Receptionist', 'Housekeeping', 'Manager', 'Admin')),
    description TEXT
);

CREATE TABLE users (
    id            BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    role_id       BIGINT NOT NULL REFERENCES roles(id) ON DELETE RESTRICT,
    email         TEXT NOT NULL UNIQUE CHECK (email = lower(email) AND position('@' IN email) > 1),
    password_hash TEXT NOT NULL,
    is_active     BOOLEAN NOT NULL DEFAULT TRUE,
    created_at    TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at    TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE TABLE guests (
    id         BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    user_id    BIGINT UNIQUE REFERENCES users(id) ON DELETE RESTRICT,   -- NULL: sisteme giriş yapmayan misafir
    first_name TEXT NOT NULL CHECK (length(trim(first_name)) > 0),
    last_name  TEXT NOT NULL CHECK (length(trim(last_name)) > 0),
    phone      TEXT,
    email      TEXT,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE TABLE employees (
    id         BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    user_id    BIGINT NOT NULL UNIQUE REFERENCES users(id) ON DELETE RESTRICT,
    first_name TEXT NOT NULL CHECK (length(trim(first_name)) > 0),
    last_name  TEXT NOT NULL CHECK (length(trim(last_name)) > 0),
    phone      TEXT,
    hire_date  DATE NOT NULL DEFAULT CURRENT_DATE,
    is_active  BOOLEAN NOT NULL DEFAULT TRUE
);

-- ---------------------------------------------------------------------
-- Odalar
-- ---------------------------------------------------------------------
CREATE TABLE room_types (
    id                BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name              TEXT NOT NULL UNIQUE,
    description       TEXT,
    base_nightly_rate NUMERIC(12,2) NOT NULL CHECK (base_nightly_rate > 0),
    default_capacity  INT NOT NULL CHECK (default_capacity > 0),
    is_active         BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE rooms (
    id                  BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    room_number         TEXT NOT NULL UNIQUE,
    room_type_id        BIGINT NOT NULL REFERENCES room_types(id) ON DELETE RESTRICT,
    floor               INT NOT NULL CHECK (floor >= 0),
    capacity            INT NOT NULL CHECK (capacity > 0),
    custom_nightly_rate NUMERIC(12,2) CHECK (custom_nightly_rate IS NULL OR custom_nightly_rate > 0),
    -- Fiziksel durum. 'Reserved' bilinçli olarak YOK: müsaitlik rezervasyonlardan hesaplanır.
    status              TEXT NOT NULL DEFAULT 'Available'
                        CHECK (status IN ('Available', 'Occupied', 'Cleaning', 'Maintenance')),
    is_active           BOOLEAN NOT NULL DEFAULT TRUE
);

-- ---------------------------------------------------------------------
-- Rezervasyonlar
-- ---------------------------------------------------------------------
CREATE TABLE reservations (
    id                    BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    guest_id              BIGINT NOT NULL REFERENCES guests(id) ON DELETE RESTRICT,
    room_id               BIGINT NOT NULL REFERENCES rooms(id) ON DELETE RESTRICT,
    check_in_date         DATE NOT NULL,
    check_out_date        DATE NOT NULL,
    guest_count           INT NOT NULL CHECK (guest_count > 0),
    night_count           INT NOT NULL,
    nightly_rate_snapshot NUMERIC(12,2) NOT NULL CHECK (nightly_rate_snapshot > 0),
    total_amount          NUMERIC(12,2) NOT NULL,
    status                TEXT NOT NULL
                          CHECK (status IN ('Pending', 'Confirmed', 'CheckedIn', 'CheckedOut',
                                            'Cancelled', 'Rejected', 'NoShow')),
    created_at            TIMESTAMPTZ NOT NULL DEFAULT now(),
    created_by            BIGINT NOT NULL REFERENCES users(id) ON DELETE RESTRICT,
    CONSTRAINT ck_reservation_dates  CHECK (check_out_date > check_in_date),
    CONSTRAINT ck_reservation_nights CHECK (night_count = check_out_date - check_in_date),
    CONSTRAINT ck_reservation_total  CHECK (total_amount = night_count * nightly_rate_snapshot),
    -- Aynı oda için Confirmed/CheckedIn rezervasyonların tarih aralıkları çakışamaz.
    -- '[)' yarı açık aralık: çıkış günü başka misafir giriş yapabilir.
    -- Pending kayıtlar bu kısıtın dışındadır, tarih kilitlemez.
    CONSTRAINT ex_reservation_overlap EXCLUDE USING gist (
        room_id WITH =,
        daterange(check_in_date, check_out_date, '[)') WITH &&
    ) WHERE (status IN ('Confirmed', 'CheckedIn'))
);

CREATE INDEX ix_reservations_guest  ON reservations(guest_id);
CREATE INDEX ix_reservations_status ON reservations(status);
CREATE INDEX ix_reservations_dates  ON reservations(check_in_date, check_out_date);

-- ---------------------------------------------------------------------
-- Folio, hizmetler, ödemeler
-- ---------------------------------------------------------------------
CREATE TABLE folios (
    id             BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    reservation_id BIGINT NOT NULL UNIQUE REFERENCES reservations(id) ON DELETE RESTRICT,
    status         TEXT NOT NULL DEFAULT 'Open' CHECK (status IN ('Open', 'Closed')),
    opened_at      TIMESTAMPTZ NOT NULL DEFAULT now(),
    closed_at      TIMESTAMPTZ,
    CONSTRAINT ck_folio_closed CHECK ((status = 'Closed') = (closed_at IS NOT NULL))
);

CREATE TABLE services (
    id          BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name        TEXT NOT NULL UNIQUE,
    description TEXT,
    unit_price  NUMERIC(12,2) NOT NULL CHECK (unit_price >= 0),
    is_active   BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE folio_charges (
    id                  BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    folio_id            BIGINT NOT NULL REFERENCES folios(id) ON DELETE RESTRICT,
    service_id          BIGINT REFERENCES services(id) ON DELETE RESTRICT,
    charge_type         TEXT NOT NULL CHECK (charge_type IN ('Accommodation', 'Service')),
    description         TEXT NOT NULL,
    quantity            INT NOT NULL CHECK (quantity > 0),
    unit_price_snapshot NUMERIC(12,2) NOT NULL CHECK (unit_price_snapshot >= 0),
    total_amount        NUMERIC(12,2) NOT NULL,
    created_at          TIMESTAMPTZ NOT NULL DEFAULT now(),
    created_by          BIGINT NOT NULL REFERENCES users(id) ON DELETE RESTRICT,
    CONSTRAINT ck_charge_total CHECK (total_amount = quantity * unit_price_snapshot),
    CONSTRAINT ck_charge_service CHECK (
        (charge_type = 'Accommodation' AND service_id IS NULL) OR
        (charge_type = 'Service' AND service_id IS NOT NULL))
);

-- Bir folio'ya yalnızca bir konaklama (oda) ücreti yazılabilir: çift check-in koruması.
CREATE UNIQUE INDEX ux_folio_single_accommodation
    ON folio_charges(folio_id) WHERE charge_type = 'Accommodation';
CREATE INDEX ix_folio_charges_folio ON folio_charges(folio_id);

CREATE TABLE payments (
    id              BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    folio_id        BIGINT NOT NULL REFERENCES folios(id) ON DELETE RESTRICT,
    amount          NUMERIC(12,2) NOT NULL CHECK (amount > 0),
    method          TEXT NOT NULL CHECK (method IN ('Cash', 'SimulatedCard')),
    status          TEXT NOT NULL CHECK (status IN ('Successful', 'Failed')),
    idempotency_key UUID NOT NULL UNIQUE,
    created_at      TIMESTAMPTZ NOT NULL DEFAULT now(),
    processed_by    BIGINT NOT NULL REFERENCES users(id) ON DELETE RESTRICT,
    CONSTRAINT ck_cash_always_successful CHECK (method <> 'Cash' OR status = 'Successful')
);

CREATE INDEX ix_payments_folio ON payments(folio_id);

-- ---------------------------------------------------------------------
-- Ayarlar
-- ---------------------------------------------------------------------
CREATE TABLE app_settings (
    setting_key   TEXT PRIMARY KEY,
    setting_value TEXT NOT NULL,
    updated_at    TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_by    BIGINT REFERENCES users(id) ON DELETE RESTRICT
);

-- ---------------------------------------------------------------------
-- P1: Housekeeping ve audit log
-- ---------------------------------------------------------------------
CREATE TABLE housekeeping_tasks (
    id                   BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    room_id              BIGINT NOT NULL REFERENCES rooms(id) ON DELETE RESTRICT,
    reservation_id       BIGINT REFERENCES reservations(id) ON DELETE RESTRICT,
    assigned_employee_id BIGINT REFERENCES employees(id) ON DELETE RESTRICT,
    status               TEXT NOT NULL DEFAULT 'Dirty'
                         CHECK (status IN ('Dirty', 'Cleaning', 'Clean', 'Inspected')),
    note                 TEXT,
    created_at           TIMESTAMPTZ NOT NULL DEFAULT now(),
    completed_at         TIMESTAMPTZ
);

-- Bir odanın aynı anda yalnızca bir açık temizlik görevi olabilir.
CREATE UNIQUE INDEX ux_housekeeping_open_task
    ON housekeeping_tasks(room_id) WHERE status <> 'Inspected';

-- ---------------------------------------------------------------------
-- Hizmet talepleri: misafir konaklama sırasında hizmet ister, personel teslim edince
-- folio'ya ücret yazılır. Fiyat talep anında snapshot olarak saklanır.
-- ---------------------------------------------------------------------
CREATE TABLE service_orders (
    id                  BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    folio_id            BIGINT NOT NULL REFERENCES folios(id) ON DELETE RESTRICT,
    service_id          BIGINT NOT NULL REFERENCES services(id) ON DELETE RESTRICT,
    quantity            INT NOT NULL CHECK (quantity > 0 AND quantity <= 100),
    unit_price_snapshot NUMERIC(12,2) NOT NULL CHECK (unit_price_snapshot >= 0),
    note                TEXT,
    status              TEXT NOT NULL DEFAULT 'Requested'
                        CHECK (status IN ('Requested', 'Delivered', 'Cancelled')),
    requested_by        BIGINT NOT NULL REFERENCES users(id) ON DELETE RESTRICT,
    created_at          TIMESTAMPTZ NOT NULL DEFAULT now(),
    handled_at          TIMESTAMPTZ,
    handled_by          BIGINT REFERENCES users(id) ON DELETE RESTRICT,
    folio_charge_id     BIGINT UNIQUE REFERENCES folio_charges(id) ON DELETE RESTRICT,
    CONSTRAINT ck_order_delivered_charge CHECK ((status = 'Delivered') = (folio_charge_id IS NOT NULL)),
    CONSTRAINT ck_order_handled CHECK ((status = 'Requested') = (handled_at IS NULL))
);

CREATE INDEX ix_service_orders_open ON service_orders(created_at) WHERE status = 'Requested';
CREATE INDEX ix_service_orders_folio ON service_orders(folio_id);

CREATE TABLE audit_logs (
    id          BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    user_id     BIGINT REFERENCES users(id) ON DELETE RESTRICT,
    action      TEXT NOT NULL,
    entity_type TEXT NOT NULL,
    entity_id   BIGINT,
    description TEXT,
    created_at  TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE INDEX ix_audit_logs_created ON audit_logs(created_at DESC);

COMMIT;
