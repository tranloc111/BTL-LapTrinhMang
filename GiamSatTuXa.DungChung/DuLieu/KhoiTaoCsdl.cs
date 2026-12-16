using System.Reflection;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.DungChung.DuLieu;

/// <summary>
/// Tạo schema SQLite từ file .sql nhúng trong assembly và gieo dữ liệu khởi điểm.
/// Hàm này idempotent: chạy nhiều lần không làm mất dữ liệu đang có.
/// </summary>
public static class KhoiTaoCsdl
{
    private const string TenTaiNguyenSchema = "csdl.sql";

    public static void KhoiTao(SqliteDatabase database)
    {
        database.KhoiTaoWal();
        string schema = DocSchema();
        using (Microsoft.Data.Sqlite.SqliteConnection ketNoi = database.MoKetNoi())
        {
            using var lenh = ketNoi.CreateCommand();
            lenh.CommandText = schema;
            lenh.ExecuteNonQuery();
        }

        ChayMigration(database, schema);
        GieoDuLieu(database);
    }

    /// <summary>
    /// Thêm cột mới vào bảng đã tồn tại. CREATE TABLE IF NOT EXISTS không đụng tới
    /// bảng cũ nên schema mới phải được áp riêng, có kiểm tra để chạy nhiều lần an toàn.
    /// </summary>
    private static void ChayMigration(SqliteDatabase database, string schema)
    {
        (string Bang, string Cot, string Kieu)[] canThem =
        {
            ("resource_samples", "temperature_c", "REAL"),
            ("server_status", "address", "TEXT")
        };

        using Microsoft.Data.Sqlite.SqliteConnection ketNoi = database.MoKetNoi();
        // Server và Quản trị có thể cùng khởi động trên một CSDL cũ.
        using var giaoDich = ketNoi.BeginTransaction();
        foreach ((string bang, string cot, string kieu) in canThem)
        {
            bool daCo = false;
            using (var kiemTra = ketNoi.CreateCommand())
            {
                kiemTra.Transaction = giaoDich;
                kiemTra.CommandText = $"PRAGMA table_info({bang});";
                using Microsoft.Data.Sqlite.SqliteDataReader doc = kiemTra.ExecuteReader();
                while (doc.Read())
                {
                    if (string.Equals(SqliteData.Chuoi(doc["name"]), cot, StringComparison.OrdinalIgnoreCase))
                    {
                        daCo = true;
                        break;
                    }
                }
            }

            if (daCo)
            {
                continue;
            }

            using var lenh = ketNoi.CreateCommand();
            lenh.Transaction = giaoDich;
            lenh.CommandText = $"ALTER TABLE {bang} ADD COLUMN {cot} {kieu} NULL;";
            lenh.ExecuteNonQuery();
        }
        using var canhBao = ketNoi.CreateCommand();
        canhBao.Transaction = giaoDich;
        canhBao.CommandText = """
            SELECT 1 FROM pragma_foreign_key_list('alerts')
            WHERE "from" = 'device_code' AND "table" = 'devices' AND on_delete = 'CASCADE';
            """;
        if (canhBao.ExecuteScalar() is null)
        {
            // Đổi tên cả hai bảng để SQLite giữ liên kết lịch sử trong kho lưu trữ.
            // Chuyển các cảnh báo còn thiết bị sang bảng mới có khóa ngoại.
            int dau = schema.IndexOf("-- BEGIN ALERT SCHEMA", StringComparison.Ordinal);
            int cuoi = schema.IndexOf("-- END ALERT SCHEMA", StringComparison.Ordinal);
            if (dau < 0 || cuoi <= dau) throw new InvalidOperationException("Thiếu định nghĩa bảng cảnh báo.");
            canhBao.CommandText = $"""
                ALTER TABLE alerts RENAME TO archived_alerts;
                ALTER TABLE alert_timeline RENAME TO archived_alert_timeline;
                DROP INDEX IF EXISTS ix_alert_time;
                DROP INDEX IF EXISTS ix_alert_device;
                DROP INDEX IF EXISTS ix_timeline_alert;
                CREATE INDEX ix_archived_timeline ON archived_alert_timeline(alert_code);
                {schema[dau..cuoi]}
                INSERT INTO alerts SELECT a.* FROM archived_alerts a JOIN devices d ON d.code = a.device_code;
                INSERT INTO alert_timeline SELECT t.* FROM archived_alert_timeline t JOIN alerts a ON a.alert_code = t.alert_code;
                DELETE FROM archived_alerts WHERE alert_code IN (SELECT alert_code FROM alerts);
                """;
            canhBao.ExecuteNonQuery();
        }
        giaoDich.Commit();
    }

    public static void GieoDuLieu(SqliteDatabase database)
    {
        var taiKhoan = new Kho.KhoTaiKhoan(database);
        if (taiKhoan.GetAll().Count == 0)
        {
            try
            {
                TaiKhoanMacDinh(database, "admin", "Quản trị hệ thống", AccountRole.Admin, "Admin@123");
                TaiKhoanMacDinh(database, "operator", "Nhân viên giám sát", AccountRole.Operator, "Operator@123");
            }
            catch (Microsoft.Data.Sqlite.SqliteException)
            {
                // Tiến trình khác đang gieo tài khoản cùng lúc: giữ nguyên bản ghi đã có.
            }
        }

        var cauHinh = new Kho.KhoCauHinh(database);
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("GIAMSATTUXA_DB"))
            && cauHinh.Get().UpdatedBy == "system")
        {
            // Chỉ ghi mặc định lần đầu; các lần sau giữ nguyên cấu hình người dùng đã lưu.
            using var ketNoi = database.MoKetNoi();
            using var kiemTra = ketNoi.CreateCommand();
            kiemTra.CommandText = "SELECT COUNT(*) FROM system_config;";
            if (Convert.ToInt32(kiemTra.ExecuteScalar()) == 0)
            {
                cauHinh.Save(SystemConfiguration.Default(), "system");
            }
        }

        var thietBi = new Kho.KhoThietBi(database);
        if (thietBi.GetGroups().Count == 0)
        {
            DateTime at = DateTime.Now;
            string[] nhom =
            {
                "VP", "Văn phòng",
                "KT", "Kế toán",
                "KTMT", "Kỹ thuật – Máy tính",
                "KD", "Kinh doanh",
                "NS", "Nhân sự",
                "LAB", "Phòng Lab"
            };

            for (int i = 0; i < nhom.Length; i += 2)
            {
                try
                {
                    thietBi.AddGroup(nhom[i], nhom[i + 1]);
                }
                catch (Microsoft.Data.Sqlite.SqliteException)
                {
                    // Nhóm đã tồn tại do chạy song song: bỏ qua.
                }
            }
        }
    }

    private static void TaiKhoanMacDinh(
        SqliteDatabase database,
        string tenDangNhap,
        string hoTen,
        AccountRole vaiTro,
        string matKhau)
    {
        (byte[] hash, byte[] salt, int iterations) = BamMatKhau.Tao(matKhau);
        new Kho.KhoTaiKhoan(database).Insert(
            tenDangNhap,
            hoTen,
            vaiTro,
            hash,
            salt,
            iterations,
            DateTime.Now,
            mustChangePassword: true);
    }

    private static string DocSchema()
    {
        Assembly assembly = typeof(KhoiTaoCsdl).Assembly;
        string? ten = assembly
            .GetManifestResourceNames()
            .FirstOrDefault(n => n.EndsWith(TenTaiNguyenSchema, StringComparison.OrdinalIgnoreCase));

        if (ten is null)
        {
            throw new InvalidOperationException(
                "Không tìm thấy tài nguyên schema nhúng csdl.sql trong GiamSatTuXa.DungChung.");
        }

        using Stream luong = assembly.GetManifestResourceStream(ten)
            ?? throw new InvalidOperationException($"Không mở được tài nguyên {ten}.");
        using var doc = new StreamReader(luong);
        return doc.ReadToEnd();
    }
}
