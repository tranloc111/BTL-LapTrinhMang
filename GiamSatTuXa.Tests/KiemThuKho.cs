using GiamSatTuXa.DungChung.DichVu;
using GiamSatTuXa.DungChung.DuLieu;
using GiamSatTuXa.DungChung.Kho;
using GiamSatTuXa.DungChung.MoHinh;
using Microsoft.Data.Sqlite;

namespace GiamSatTuXa.Tests;

internal static class KiemThuKho
{
    private static void That(bool dung, string thongBao)
    {
        if (!dung) throw new InvalidOperationException(thongBao);
    }

    private static string TaoMay(KhoDuLieu kho, string ma) =>
        kho.ThietBi.EnsureApprovedDevice(ma, ma, ma, Guid.NewGuid().ToString("N"), "127.0.0.1", "Windows", "10", "test");

    private static string CanhBao(KhoDuLieu kho, string ma) =>
        kho.GiamSat.Insert(ma, "Test", AlertSeverity.Critical, "Server", "CPU", "99", "", "", DateTime.Now, ["Tạo"]);

    public static void QuyenXem(KhoDuLieu kho)
    {
        var (hash, salt, lap) = BamMatKhau.Tao("test-only");
        kho.TaiKhoan.Insert("op", "Op", AccountRole.Operator, hash, salt, lap, DateTime.Now, false);
        kho.TaiKhoan.Insert("qt", "Qt", AccountRole.Admin, hash, salt, lap, DateTime.Now, false);
        var xem = kho.PhienXem;
        That(xem.MoPhien("op", "test-only") is null && xem.MoPhien("qt", "sai") is null,
            "Không được cấp quyền xem cho Operator hoặc khi sai mật khẩu.");
        string id = xem.MoPhien("qt", "test-only") ?? throw new Exception("Thiếu phiên Admin");
        var goi = new ThongDiep { Loai = LoaiThongDiep.XemManHinh, DeviceCode = "B",
            Token = xem.CapVe(id, LoaiThongDiep.XemManHinh, "A") };
        That(xem.DungVe(goi) is null, "Vé không được dùng cho thiết bị khác.");
        goi.DeviceCode = "A";
        xem.DongPhien(id);
        That(!xem.ConQuyen(id) && xem.DungVe(goi) is null, "Đăng xuất phải thu hồi vé.");
    }

    public static void KhoaTam(KhoDuLieu kho)
    {
        var (hash, salt, lap) = BamMatKhau.Tao("test-only");
        kho.TaiKhoan.Insert("khoa", "Quản trị", AccountRole.Admin, hash, salt, lap, DateTime.Now, false);
        var xem = kho.PhienXem;
        string id = xem.MoPhien("khoa", "test-only") ?? throw new Exception("Thiếu phiên ban đầu.");
        var goi = new ThongDiep { Loai = LoaiThongDiep.TheoDoiDuLieu, Token = xem.CapVe(id, LoaiThongDiep.TheoDoiDuLieu) };
        kho.TaiKhoan.SaveLoginAttempt("KHOA", 5, DateTime.Now.AddMinutes(1));
        That(!xem.ConQuyen(id) && xem.MoPhien("khoa", "test-only") is null, "Tài khoản bị khóa tạm vẫn được xem.");
        kho.TaiKhoan.SaveLoginAttempt("khoa", 0, null);
        That(xem.DungVe(goi) is null && !xem.ConQuyen(id), "Mở khóa đã khôi phục phiên cũ.");
        That(xem.MoPhien("khoa", "test-only") is not null, "Không thể đăng nhập lại sau khi mở khóa.");
    }

    public static void PhanCung(KhoDuLieu kho)
    {
        var ds = kho.GiamSat;
        var dichVu = new TelemetryIngestionService(kho.ThietBi, ds, ds, ds);
        var tat = SystemConfiguration.Default() with { CollectCpu = false, CollectRam = false, CollectNetwork = false };
        dichVu.XuLy("HW", new TelemetryData
        {
            Hardware = new HardwareInfo
            {
                CpuName = "CPU test", CpuCores = 4, CpuThreads = 8, CpuSpeedGhz = 3.2, RamTotalGb = 16,
                NetworkAdapter = "LAN", MacAddress = "00-00-00-00-00-01", Disks = [new("C:", 250, 100)]
            }
        }, tat);
        var may = kho.ThietBi.GetDevice("HW");
        That(may is { CpuName: "", CpuCores: 0, CpuThreads: 0, CpuSpeedGhz: 0, RamTotalGb: 0,
            NetworkAdapter: "", MacAddress: "" }, "Hồ sơ thiết bị vẫn chứa thông số đã tắt.");
        That(may!.Disks.Single().UsedGb == 100, "Mất số liệu ổ đĩa được phép.");
    }

    public static void ChiSo(KhoDuLieu kho)
    {
        var duLieu = kho.GiamSat;
        var dichVu = new TelemetryIngestionService(kho.ThietBi, duLieu, duLieu, duLieu);
        var cauHinh = SystemConfiguration.Default() with { CollectCpu = false, CollectDisk = false, CollectNetwork = false };
        var goi = new TelemetryData
        {
            MachineCode = "OPT", MachineName = "OPT", CpuPercent = 99, TemperatureC = 70, RamPercent = 43,
            DiskReadMbps = 4, DiskWriteMbps = 5, UploadMbps = 6, DownloadMbps = 7,
            Hardware = new HardwareInfo { Disks = [new("C:", 100, 87)] },
            Processes = [new() { Name = "app", Cpu = 28, RamMb = 300 }],
            NetworkCards = [new() { Name = "LAN", UploadMbps = 6 }],
            Alerts = [new() { Type = "CPU", Content = "CPU 99%" }]
        };
        var ketQua = dichVu.XuLy("OPT", goi, cauHinh);
        var mau = duLieu.GetRecentGlobal(10).Single(m => m.DeviceCode == "OPT");
        That(mau is { Cpu: 0, TemperatureC: null, Ram: 43, Disk: 0, DiskReadMbps: 0, DiskWriteMbps: 0,
            UploadMbps: 0, DownloadMbps: 0 }, "Mẫu còn chỉ số đã tắt hoặc mất chỉ số được phép.");
        That(ketQua.AlertsCreated == 0 && duLieu.GetNetworkCards("OPT").Count == 0 &&
            duLieu.GetProcesses("OPT").Single() is { Cpu: 0, RamMb: 300 } && kho.ThietBi.GetDevice("OPT")!.Disks.Count == 0,
            "Vẫn lưu chỉ số trong cảnh báo, tiến trình hoặc phần cứng.");
        dichVu.XuLy("OPT2", new TelemetryData { MachineCode = "OPT2", RamPercent = 88, CpuPercent = 40 },
            SystemConfiguration.Default() with { CollectRam = false });
        That(duLieu.GetRecentGlobal(10).Single(m => m.DeviceCode == "OPT2") is { Ram: 0, Cpu: 40 }, "RAM chưa tắt.");
    }

    public static void TraCuu(KhoDuLieu kho)
    {
        IAlertRepository ds = kho.GiamSat;
        string ma = CanhBao(kho, TaoMay(kho, "LOOKUP"));
        var cb = ds.Get(ma);
        That(cb?.Code == ma && cb.Timeline.Single().Content == "Tạo" && ds.Get("khong-co") is null,
            "Tra cứu sai mã hoặc thiếu lịch sử.");
    }

    public static void XoaThietBi(KhoDuLieu kho)
    {
        var ma = TaoMay(kho, "DEL");
        string code = CanhBao(kho, ma);
        That(kho.ThietBi.DeleteDevice(ma) && !kho.GiamSat.GetRecent(10).Any(a => a.Code == code), "Còn cảnh báo mồ côi.");
        using var ketNoi = kho.Database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "SELECT COUNT(*) FROM alert_timeline WHERE alert_code = $code";
        lenh.Parameters.AddWithValue("$code", code);
        That((long)lenh.ExecuteScalar()! == 0, "Còn lịch sử mồ côi.");
        try { CanhBao(kho, ma); }
        catch (SqliteException loi) when (loi.SqliteErrorCode == 19) { return; }
        throw new Exception("Cho phép tạo cảnh báo cho thiết bị đã xóa.");
    }

    public static void NangCap(string thuMuc)
    {
        var kho = KhoDuLieu.Mo(Path.Combine(thuMuc, "cu.db"));
        var ma = TaoMay(kho, "CU");
        using (var ketNoi = kho.Database.MoKetNoi())
        using (var lenh = ketNoi.CreateCommand())
        {
            lenh.CommandText = """
                CREATE TABLE cu AS SELECT * FROM alerts;
                DROP TABLE alerts;
                ALTER TABLE cu RENAME TO alerts;
                CREATE UNIQUE INDEX ma_cu ON alerts(alert_code);
                """;
            lenh.ExecuteNonQuery();
        }
        string code = CanhBao(kho, ma);
        string cu = CanhBao(kho, "KHONG-CON");
        KhoiTaoCsdl.KhoiTao(kho.Database);
        KhoiTaoCsdl.KhoiTao(kho.Database);
        var ds = kho.GiamSat.GetRecent(10);
        That(ds.Count == 1 && ds[0].Code == code && ds[0].Timeline.Count == 1, "Thiếu lịch sử hoặc còn cảnh báo mồ côi.");
        That(kho.ThietBi.DeleteDevice(ma) && kho.GiamSat.GetRecent(10).Count == 0, "CSDL cũ chưa áp dụng cascade.");
        using var doc = kho.Database.MoKetNoi();
        using var kiemTra = doc.CreateCommand();
        kiemTra.CommandText = """
            SELECT t.content FROM archived_alerts a JOIN archived_alert_timeline t ON a.alert_code = t.alert_code
            WHERE a.device_code = 'KHONG-CON' AND a.alert_code = $code;
            """;
        kiemTra.Parameters.AddWithValue("$code", cu);
        That(kiemTra.ExecuteScalar() as string == "Tạo", "Phải giữ lịch sử của thiết bị đã xóa trước khi nâng cấp.");
        kho.ThietBi.Cleanup(DateTime.Now.AddDays(-1), DateTime.Now.AddDays(1));
        That(kiemTra.ExecuteScalar() is null, "Cảnh báo lưu trữ phải tuân theo thời hạn giữ dữ liệu.");
    }

    public static void ChiMuc(KhoDuLieu kho)
    {
        using var ketNoi = kho.Database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        foreach (string sql in new[] { "DELETE FROM devices WHERE code = 'X'", "DELETE FROM alerts WHERE alert_code = 'X'" })
        {
            lenh.CommandText = "EXPLAIN QUERY PLAN " + sql;
            using var doc = lenh.ExecuteReader();
            while (doc.Read()) That(!doc.GetString(3).StartsWith("SCAN "), doc.GetString(3));
        }
    }

    public static void MaMay(KhoDuLieu kho)
    {
        string Tao(string ma) => kho.GiamSat.CreatePending(ma, "PC", "", "", "", "").Id;
        That(Tao("code") == Tao(" code "), "Mã có khoảng trắng tạo hai yêu cầu.");
    }

    public static void YeuCauDangCho(KhoDuLieu kho)
    {
        var ds = kho.GiamSat;
        var cu = ds.CreatePending("MAY", "Test", "", "", "", "");
        ds.Reject(cu.Id, "admin", DateTime.Now);
        using var ketNoi = kho.Database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "UPDATE pairing_requests SET requested_at = $luc WHERE id = $id";
        lenh.Parameters.AddWithValue("$luc", SqliteData.Iso(DateTime.Now.AddMinutes(1)));
        lenh.Parameters.AddWithValue("$id", cu.Id);
        lenh.ExecuteNonQuery();
        var moi = ds.CreatePending(" MAY ", "Test", "", "", "", "");
        var lap = ds.CreatePending("MAY", "Test", "", "", "", "");
        That(moi.State == PairingState.Pending && lap.Id == moi.Id, "Không tìm thấy yêu cầu đang chờ.");
    }

    public static void LoiGhepNoi(KhoDuLieu kho)
    {
        using var ketNoi = kho.Database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "CREATE TRIGGER loi_ghi BEFORE INSERT ON pairing_requests BEGIN SELECT RAISE(ABORT, 'test'); END";
        lenh.ExecuteNonQuery();
        try { kho.GiamSat.CreatePending("FAIL", "PC", "", "", "", ""); }
        catch (SqliteException loi) when (loi.SqliteErrorCode == 19) { return; }
        finally { lenh.CommandText = "DROP TRIGGER loi_ghi"; lenh.ExecuteNonQuery(); }
        throw new Exception("Lỗi SQLite đã bị bỏ qua.");
    }

    public static void BoLoc(KhoDuLieu kho)
    {
        DateTime luc = DateTime.Now;
        kho.GiamSat.ReplaceInputSessions(TaoMay(kho, "FILTER"), [new() { Id = "loc1", UserName = "a_b", StartedAt = luc },
            new() { Id = "loc2", UserName = "axb", StartedAt = luc }]);
        var ds = kho.GiamSat.GetInputSessions(null, "_", luc.AddMinutes(-1), luc.AddMinutes(1));
        That(ds.Count == 1 && ds[0].UserName == "a_b", "Dấu gạch dưới phải khớp đúng tên.");
        That(kho.GiamSat.GetInputSessions("%", null, luc.AddMinutes(-1), luc.AddMinutes(1)).Count == 0, "Dấu % khớp sai thiết bị.");
    }
}
