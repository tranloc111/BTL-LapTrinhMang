PRAGMA journal_mode = WAL;
PRAGMA foreign_keys = ON;
PRAGMA busy_timeout = 5000;

CREATE TABLE IF NOT EXISTS schema_meta (
    key   TEXT PRIMARY KEY,
    value TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS device_groups (
    code       TEXT PRIMARY KEY,
    name       TEXT NOT NULL COLLATE NOCASE UNIQUE,
    created_at TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS devices (
    code             TEXT PRIMARY KEY,
    machine_code     TEXT NOT NULL UNIQUE,
    display_name     TEXT NOT NULL,
    machine_name     TEXT NOT NULL,
    windows_user     TEXT NOT NULL DEFAULT '',
    ip_address       TEXT NOT NULL DEFAULT '',
    mac_address      TEXT NOT NULL DEFAULT '',
    os_name          TEXT NOT NULL DEFAULT '',
    os_version       TEXT NOT NULL DEFAULT '',
    os_arch          TEXT NOT NULL DEFAULT '',
    status           TEXT NOT NULL DEFAULT 'Offline',
    allowed          INTEGER NOT NULL DEFAULT 1,
    group_code       TEXT NULL REFERENCES device_groups(code) ON DELETE SET NULL,
    pairing_token    TEXT NOT NULL UNIQUE,
    first_seen       TEXT NOT NULL,
    last_seen        TEXT NOT NULL,
    uptime_seconds   INTEGER NOT NULL DEFAULT 0,
    cpu_name         TEXT NOT NULL DEFAULT '',
    cpu_cores        INTEGER NOT NULL DEFAULT 0,
    cpu_threads      INTEGER NOT NULL DEFAULT 0,
    cpu_speed_ghz    REAL NOT NULL DEFAULT 0,
    ram_total_gb     REAL NOT NULL DEFAULT 0,
    gpu_name         TEXT NOT NULL DEFAULT '',
    gpu_memory_mb    REAL NULL,
    os_install_date  TEXT NULL,
    resolution       TEXT NOT NULL DEFAULT '',
    monitor_count    INTEGER NOT NULL DEFAULT 0,
    network_adapter  TEXT NOT NULL DEFAULT ''
);

CREATE TABLE IF NOT EXISTS device_disks (
    device_code TEXT NOT NULL REFERENCES devices(code) ON DELETE CASCADE,
    name        TEXT NOT NULL,
    total_gb    REAL NOT NULL DEFAULT 0,
    used_gb     REAL NOT NULL DEFAULT 0,
    PRIMARY KEY (device_code, name)
);

CREATE TABLE IF NOT EXISTS device_peripherals (
    device_code TEXT NOT NULL REFERENCES devices(code) ON DELETE CASCADE,
    name        TEXT NOT NULL,
    PRIMARY KEY (device_code, name)
);

CREATE TABLE IF NOT EXISTS pairing_requests (
    id            TEXT PRIMARY KEY,
    machine_code  TEXT NOT NULL,
    machine_name  TEXT NOT NULL,
    ip_address    TEXT NOT NULL DEFAULT '',
    os_name       TEXT NOT NULL DEFAULT '',
    os_version    TEXT NOT NULL DEFAULT '',
    windows_user  TEXT NOT NULL DEFAULT '',
    requested_at  TEXT NOT NULL,
    status        TEXT NOT NULL,
    device_code   TEXT NULL,
    pairing_token TEXT NULL,
    processed_at  TEXT NULL,
    processed_by  TEXT NULL
);

CREATE UNIQUE INDEX IF NOT EXISTS ux_pairing_pending_machine
    ON pairing_requests(machine_code) WHERE status = 'Pending';

CREATE INDEX IF NOT EXISTS ix_pairing_status ON pairing_requests(status, requested_at DESC);

CREATE TABLE IF NOT EXISTS resource_samples (
    id             INTEGER PRIMARY KEY AUTOINCREMENT,
    device_code    TEXT NOT NULL REFERENCES devices(code) ON DELETE CASCADE,
    recorded_at    TEXT NOT NULL,
    cpu            REAL NOT NULL,
    ram            REAL NOT NULL,
    disk           REAL NOT NULL,
    disk_read_mbps REAL NOT NULL DEFAULT 0,
    disk_write_mbps REAL NOT NULL DEFAULT 0,
    upload_mbps    REAL NOT NULL DEFAULT 0,
    download_mbps  REAL NOT NULL DEFAULT 0,
    uptime_seconds INTEGER NOT NULL DEFAULT 0,
    temperature_c  REAL NULL
);

CREATE INDEX IF NOT EXISTS ix_resource_device_time ON resource_samples(device_code, recorded_at DESC);
CREATE INDEX IF NOT EXISTS ix_resource_time ON resource_samples(recorded_at DESC);

CREATE TABLE IF NOT EXISTS system_status_samples (
    id          INTEGER PRIMARY KEY AUTOINCREMENT,
    recorded_at TEXT NOT NULL,
    online      INTEGER NOT NULL,
    offline     INTEGER NOT NULL,
    warning     INTEGER NOT NULL
);

CREATE INDEX IF NOT EXISTS ix_status_time ON system_status_samples(recorded_at DESC);

-- BEGIN ALERT SCHEMA
CREATE TABLE IF NOT EXISTS alerts (
    id             INTEGER PRIMARY KEY AUTOINCREMENT,
    alert_code     TEXT NOT NULL UNIQUE,
    device_code    TEXT NOT NULL REFERENCES devices(code) ON DELETE CASCADE,
    content        TEXT NOT NULL,
    severity       TEXT NOT NULL,
    created_at     TEXT NOT NULL,
    is_processed   INTEGER NOT NULL DEFAULT 0,
    source         TEXT NOT NULL DEFAULT 'Client',
    type           TEXT NOT NULL DEFAULT 'Khác',
    observed_value TEXT NOT NULL DEFAULT '—',
    reason         TEXT NOT NULL DEFAULT '',
    snapshot       TEXT NOT NULL DEFAULT '',
    status         TEXT NOT NULL DEFAULT 'Chưa xử lý',
    processed_at   TEXT NULL,
    processed_by   TEXT NULL
);

CREATE INDEX IF NOT EXISTS ix_alert_time ON alerts(created_at DESC);
CREATE INDEX IF NOT EXISTS ix_alert_device ON alerts(device_code, created_at DESC);

CREATE TABLE IF NOT EXISTS alert_timeline (
    id         INTEGER PRIMARY KEY AUTOINCREMENT,
    alert_code TEXT NOT NULL REFERENCES alerts(alert_code) ON DELETE CASCADE,
    at         TEXT NOT NULL,
    content    TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS ix_timeline_alert ON alert_timeline(alert_code, at);
-- END ALERT SCHEMA

CREATE TABLE IF NOT EXISTS process_snapshots (
    id          INTEGER PRIMARY KEY AUTOINCREMENT,
    device_code TEXT NOT NULL REFERENCES devices(code) ON DELETE CASCADE,
    captured_at TEXT NOT NULL,
    name        TEXT NOT NULL,
    pid         INTEGER NOT NULL,
    cpu         REAL NOT NULL,
    ram_mb      REAL NOT NULL,
    status      TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS ix_process_device_time ON process_snapshots(device_code, captured_at DESC);

CREATE TABLE IF NOT EXISTS network_cards (
    id             INTEGER PRIMARY KEY AUTOINCREMENT,
    device_code    TEXT NOT NULL REFERENCES devices(code) ON DELETE CASCADE,
    captured_at    TEXT NOT NULL,
    name           TEXT NOT NULL,
    ip_address     TEXT NOT NULL,
    mac_address    TEXT NOT NULL,
    upload_mbps    REAL NOT NULL,
    download_mbps  REAL NOT NULL,
    total_sent_mb  REAL NOT NULL,
    total_recv_mb  REAL NOT NULL
);

CREATE INDEX IF NOT EXISTS ix_network_device_time ON network_cards(device_code, captured_at DESC);

CREATE TABLE IF NOT EXISTS user_sessions (
    id             TEXT,
    device_code    TEXT NOT NULL REFERENCES devices(code) ON DELETE CASCADE,
    windows_account TEXT NOT NULL,
    started_at     TEXT NOT NULL,
    ended_at       TEXT NULL,
    status         TEXT NOT NULL,
    lock_state     TEXT NOT NULL DEFAULT '',
    duration_seconds INTEGER NOT NULL DEFAULT 0,
    active         INTEGER NOT NULL DEFAULT 0,
    PRIMARY KEY (device_code, id)
);

CREATE INDEX IF NOT EXISTS ix_user_session_time ON user_sessions(started_at DESC);
CREATE INDEX IF NOT EXISTS ix_user_session_device ON user_sessions(device_code);
-- DB cũ có PK đơn trên id: index duy nhất này là đích của ON CONFLICT(device_code, id).
CREATE UNIQUE INDEX IF NOT EXISTS ux_user_sessions_device_id ON user_sessions(device_code, id);

CREATE TABLE IF NOT EXISTS input_sessions (
    id               TEXT PRIMARY KEY,
    device_code      TEXT NOT NULL REFERENCES devices(code) ON DELETE CASCADE,
    user_name        TEXT NOT NULL,
    started_at       TEXT NOT NULL,
    ended_at         TEXT NULL,
    event_count      INTEGER NOT NULL DEFAULT 0,
    duration_seconds INTEGER NOT NULL DEFAULT 0,
    status           TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS ix_input_session_time ON input_sessions(started_at DESC);
CREATE INDEX IF NOT EXISTS ix_input_session_device ON input_sessions(device_code);

CREATE TABLE IF NOT EXISTS input_points (
    id          INTEGER PRIMARY KEY AUTOINCREMENT,
    device_code TEXT NOT NULL REFERENCES devices(code) ON DELETE CASCADE,
    recorded_at TEXT NOT NULL,
    event_count INTEGER NOT NULL
);

CREATE INDEX IF NOT EXISTS ix_input_point_time ON input_points(recorded_at DESC);
CREATE INDEX IF NOT EXISTS ix_input_point_device ON input_points(device_code);

CREATE TABLE IF NOT EXISTS keylog_entries (
    id           INTEGER PRIMARY KEY AUTOINCREMENT,
    device_code  TEXT NOT NULL REFERENCES devices(code) ON DELETE CASCADE,
    captured_at  TEXT NOT NULL,
    window_title TEXT NOT NULL DEFAULT '',
    process_name TEXT NOT NULL DEFAULT '',
    text         TEXT NOT NULL,
    key_count    INTEGER NOT NULL DEFAULT 0
);

CREATE INDEX IF NOT EXISTS ix_keylog_device_time ON keylog_entries(device_code, captured_at DESC);
CREATE INDEX IF NOT EXISTS ix_keylog_time ON keylog_entries(captured_at DESC);

CREATE TABLE IF NOT EXISTS activity_samples (
    id           INTEGER PRIMARY KEY AUTOINCREMENT,
    device_code  TEXT NOT NULL REFERENCES devices(code) ON DELETE CASCADE,
    windows_user TEXT NOT NULL DEFAULT '',
    observed_at  TEXT NOT NULL,
    process_name TEXT NOT NULL DEFAULT '',
    window_title TEXT NOT NULL DEFAULT '',
    idle_seconds INTEGER NOT NULL DEFAULT 0
);

CREATE INDEX IF NOT EXISTS ix_activity_device_time ON activity_samples(device_code, observed_at DESC);
CREATE INDEX IF NOT EXISTS ix_activity_time ON activity_samples(observed_at DESC);

CREATE TABLE IF NOT EXISTS screen_sessions (
    id          TEXT PRIMARY KEY,
    device_code TEXT NOT NULL REFERENCES devices(code) ON DELETE CASCADE,
    user_name   TEXT NOT NULL,
    resolution  TEXT NOT NULL,
    started_at  TEXT NOT NULL,
    ended_at    TEXT NULL,
    status      TEXT NOT NULL,
    viewer      TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS ix_screen_session_time ON screen_sessions(started_at DESC);
CREATE INDEX IF NOT EXISTS ix_screen_session_device ON screen_sessions(device_code);
CREATE INDEX IF NOT EXISTS ix_screen_session_status_time ON screen_sessions(status, started_at DESC);

CREATE TABLE IF NOT EXISTS screen_frames (
    id          INTEGER PRIMARY KEY AUTOINCREMENT,
    device_code TEXT NOT NULL REFERENCES devices(code) ON DELETE CASCADE,
    captured_at TEXT NOT NULL,
    jpeg        BLOB NOT NULL
);

CREATE INDEX IF NOT EXISTS ix_screen_frame_device ON screen_frames(device_code, id DESC);

CREATE TABLE IF NOT EXISTS audit_logs (
    id          INTEGER PRIMARY KEY AUTOINCREMENT,
    at          TEXT NOT NULL,
    level       TEXT NOT NULL,
    source      TEXT NOT NULL,
    content     TEXT NOT NULL,
    actor       TEXT NOT NULL,
    role        TEXT NULL,
    device_code TEXT NOT NULL DEFAULT '—',
    category    TEXT NOT NULL,
    result      TEXT NOT NULL DEFAULT 'Thành công',
    mandatory   INTEGER NOT NULL DEFAULT 0
);

CREATE INDEX IF NOT EXISTS ix_audit_time ON audit_logs(at DESC);
CREATE INDEX IF NOT EXISTS ix_audit_category ON audit_logs(category, at DESC);

CREATE TABLE IF NOT EXISTS accounts (
    username         TEXT PRIMARY KEY COLLATE NOCASE,
    full_name        TEXT NOT NULL,
    role             TEXT NOT NULL,
    password_hash    BLOB NOT NULL,
    password_salt    BLOB NOT NULL,
    iterations       INTEGER NOT NULL,
    created_at       TEXT NOT NULL,
    last_login       TEXT NULL,
    status           TEXT NOT NULL,
    must_change      INTEGER NOT NULL DEFAULT 0
);

CREATE TABLE IF NOT EXISTS viewer_sessions (
    id          TEXT PRIMARY KEY,
    username    TEXT NOT NULL REFERENCES accounts(username) ON DELETE CASCADE,
    expires_at  INTEGER NOT NULL
);
CREATE INDEX IF NOT EXISTS ix_viewer_account ON viewer_sessions(username);

CREATE TABLE IF NOT EXISTS viewer_tickets (
    digest      BLOB PRIMARY KEY,
    session_id  TEXT NOT NULL REFERENCES viewer_sessions(id) ON DELETE CASCADE,
    kind        TEXT NOT NULL,
    device_code TEXT NOT NULL,
    expires_at  INTEGER NOT NULL
);
CREATE INDEX IF NOT EXISTS ix_viewer_session ON viewer_tickets(session_id);

CREATE TRIGGER IF NOT EXISTS revoke_viewer_sessions
AFTER UPDATE OF role, status, password_hash, must_change ON accounts
WHEN OLD.role <> NEW.role OR OLD.status <> NEW.status OR OLD.password_hash <> NEW.password_hash
     OR OLD.must_change <> NEW.must_change
BEGIN
    DELETE FROM viewer_sessions WHERE username = OLD.username;
END;

CREATE TABLE IF NOT EXISTS login_attempts (
    username     TEXT PRIMARY KEY COLLATE NOCASE,
    failed_count INTEGER NOT NULL DEFAULT 0,
    locked_until TEXT NULL,
    updated_at   TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS system_config (
    id         INTEGER PRIMARY KEY CHECK (id = 1),
    json       TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    updated_by TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS server_status (
    id          INTEGER PRIMARY KEY CHECK (id = 1),
    address     TEXT NULL,
    started_at  TEXT NOT NULL,
    heartbeat_at TEXT NOT NULL,
    version     TEXT NOT NULL,
    data_port   INTEGER NOT NULL,
    screen_port INTEGER NOT NULL
);

INSERT OR IGNORE INTO schema_meta(key, value) VALUES ('version', '1');
