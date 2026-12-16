using System.Reflection;
using GiamSatTuXa.DungChung.DichVu;
using GiamSatTuXa.DungChung.DuLieu;
using GiamSatTuXa.DungChung.GiaoThuc;
using GiamSatTuXa.DungChung.Kho;
using GiamSatTuXa.DungChung.MoHinh;
using Microsoft.Data.Sqlite;

namespace GiamSatTuXa.Tests;

/// <summary>Bộ test không phụ thuộc gói NuGet bổ sung: chạy bằng dotnet run --project GiamSatTuXa.Tests.</summary>
internal static class Program
{
    private static int _thatBai;

    private static int Main()
    {
        string thuMuc = Path.Combine(Path.GetTempPath(), $"nmp-tests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(thuMuc);
        var db = new SqliteDatabase(Path.Combine(thuMuc, "test.db"));

        try
        {
            Chay("Schema + WAL + tài khoản mặc định", () => KiemTraSchema(db));
            Chay("Ghép nối: chờ → duyệt → thu hồi", () => KiemTraGhepNoi(db));
            Chay("Ingestion: chuẩn hoá + cảnh báo ngưỡng", () => KiemTraIngestion(db));
            var kho = KhoDuLieu.Mo(Path.Combine(thuMuc, "review.db"));
            Chay("Không lưu chỉ số bị tắt", () => KiemThuKho.ChiSo(kho));
            Chay("Không ghi thông số phần cứng bị tắt vào hồ sơ máy", () => KiemThuKho.PhanCung(kho));
            Chay("Phiên xem yêu cầu Admin và vé đúng thiết bị", () => KiemThuKho.QuyenXem(kho));
            Chay("Khóa đăng nhập tạm thời thu hồi cả phiên xem đang mở", () => KiemThuKho.KhoaTam(kho));
            Chay("Tìm cảnh báo theo mã và đọc lịch sử", () => KiemThuKho.TraCuu(kho));
            Chay("Xóa thiết bị dọn cả cảnh báo và lịch sử", () => KiemThuKho.XoaThietBi(kho));
            Chay("Chuyển đổi bảng cảnh báo cũ", () => KiemThuKho.NangCap(thuMuc));
            Chay("Xóa thiết bị và cảnh báo sử dụng chỉ mục", () => KiemThuKho.ChiMuc(kho));
            Chay("Ghép nối bỏ khoảng trắng trong mã máy", () => KiemThuKho.MaMay(kho));
            Chay("Ghép nối dùng lại yêu cầu chờ khi đồng hồ lùi", () => KiemThuKho.YeuCauDangCho(kho));
            Chay("Lỗi ghi yêu cầu ghép nối phải được báo lại", () => KiemThuKho.LoiGhepNoi(kho));
            Chay("Bộ lọc hiểu % và _ là ký tự thường", () => KiemThuKho.BoLoc(kho));
            Chay("Quyền riêng tư: tách số liệu thống kê khỏi keylog", KiemTraQuyenRiengTu);
            Chay("Keylog: chuẩn hoá, lưu và truy vấn nội dung", () => KiemTraKeylog(db));
            Chay("Hoạt động: gộp cửa sổ lặp, giữ mốc mới nhất theo máy", () => KiemTraHoatDong(db));
            Chay("Nhật ký hệ thống: lọc theo từ khoá, nhóm và tài khoản", () => KiemTraNhatKy(db));
            Chay("Giao thức: khung độ dài big-endian", KiemTraGiaoThuc);
            Chay("Máy chủ: đổi IP khi đang chạy và giữ địa chỉ cũ khi cổng bận", () =>
                KiemThuManHinh.KiemTraDoiDiaChiAsync().GetAwaiter().GetResult());
            Chay("Màn hình: bỏ ảnh cũ khi Offline hoặc phiên kết thúc", KiemThuManHinh.KiemTraAnhCu);
            Chay("Màn hình: nhận hình trước dữ liệu đầu tiên sau ghép nối", KiemThuManHinh.KiemTraChoDuLieuDau);
            Chay("Màn hình: phiên đang chia sẻ không bị ẩn bởi lịch sử", KiemThuManHinh.KiemTraLichSuDai);
            Chay("Màn hình: chỉ dọn lịch sử phiên đã kết thúc", KiemThuManHinh.KiemTraHanLuuPhien);
            Chay("Màn hình: Server khởi động trùng không được đóng phiên", () =>
                KiemThuManHinh.KiemTraMayChuThuHaiAsync().GetAwaiter().GetResult());
            Chay("Màn hình: ngắt riêng kênh dữ liệu rồi chia sẻ lại", () =>
                KiemThuManHinh.KiemTraMatRiengDuLieuAsync().GetAwaiter().GetResult());
            Chay("H.264: tách khung qua pipe và đồng bộ người xem chậm", () =>
                KiemThuManHinh.KiemTraH264Async().GetAwaiter().GetResult());
            Chay("Mất kết nối: đóng thường, đóng đột ngột và kết nối lại", () =>
                KiemThuManHinh.KiemTraNgatKetNoiAsync().GetAwaiter().GetResult());
            Chay("Mật khẩu: PBKDF2 có salt", KiemTraBamMatKhau);
            Chay("Ngoại vi: chỉ giữ thiết bị đang cắm, bỏ ghost đã rút", KiemThuNgoaiVi.ChonNgoaiVien);
            Chay("Collector thật: không báo tay Xbox/USB đã rút", KiemThuNgoaiVi.CollectorKhongBaoThietBiDaRut);
            Chay("Review6: tìm keylog escape % _ !", () => KiemThuReview6.KeylogEscape(kho));
            Chay("Review6: phiên hai máy trùng id không ghi đè", () => KiemThuReview6.PhienKhongGhiDe(kho));
            Chay("Review6: MaYeuCau chỉ cấp token cho máy sở hữu", () => KiemThuReview6.GhepNoiDungMaYeuCau(kho));
            Chay("Review6: keylog chưa duyệt không gửi", KiemThuReview6.KeylogChuaDuyetKhongGui);
            Chay("Adaptive FPS: hạ khi CPU cao đủ lâu", KiemThuAdaptiveFps.HaKhiCpuCao);
            Chay("Adaptive FPS: hạ khi RAM cao đủ lâu", KiemThuAdaptiveFps.HaKhiRamCao);
            Chay("Adaptive FPS: hạ khi gửi khung chậm", KiemThuAdaptiveFps.HaKhiGuiCham);
            Chay("Adaptive FPS: mẫu tốt xen ngang reset bộ đếm", KiemThuAdaptiveFps.KhongHaKhiXenKe);
            Chay("Adaptive FPS: nâng lại 60 FPS khi tốt 15 giây", KiemThuAdaptiveFps.NangLaiKhiTotDuLau);
            Chay("Adaptive FPS: DatLai đặt lại chế độ", KiemThuAdaptiveFps.DatLaiXoaBoDem);
        }
        finally
        {
            try
            {
                Directory.Delete(thuMuc, recursive: true);
            }
            catch (IOException)
            {
            }
        }

        Console.WriteLine();
        if (_thatBai == 0)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Tất cả kiểm tra đều đạt.");
            Console.ResetColor();
            return 0;
        }

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Có {_thatBai} kiểm tra thất bại.");
        Console.ResetColor();
        return 1;
    }

    private static void Chay(string ten, Action kiemTra)
    {
        try
        {
            kiemTra();
            Console.WriteLine($"[PASS] {ten}");
        }
        catch (Exception loi)
        {
            _thatBai++;
            Console.WriteLine($"[FAIL] {ten}: {loi.Message}");
        }
    }

    private static void KiemTraSchema(SqliteDatabase db)
    {
        KhoiTaoCsdl.KhoiTao(db);
        using SqliteConnection ketNoi = db.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "PRAGMA journal_mode;";
        That(Convert.ToString(lenh.ExecuteScalar()) == "wal", "SQLite phải bật WAL.");

        lenh.CommandText = "SELECT COUNT(*) FROM accounts;";
        That(Convert.ToInt32(lenh.ExecuteScalar()) >= 2, "Phải có tài khoản admin/operator mặc định.");

        lenh.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table';";
        That(Convert.ToInt32(lenh.ExecuteScalar()) >= 20, "Script schema phải tạo đủ bảng.");

        lenh.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'activity_samples';";
        That(Convert.ToInt32(lenh.ExecuteScalar()) == 1, "Schema phải có bảng activity_samples.");
    }

    private static void KiemTraGhepNoi(SqliteDatabase db)
    {
        var thietBi = new KhoThietBi(db);
        var ghepNoi = new KhoDuLieuGiamSat(db);
        PairingRequestRecord yeuCau = ghepNoi.CreatePending(
            "SIM-TEST-001", "PC-TEST-001", "127.0.0.1", "Windows 11", "10.0", "tester");

        That(yeuCau.State == PairingState.Pending, "Yêu cầu mới phải ở trạng thái chờ duyệt.");
        PairingRequestRecord? trung = ghepNoi.CreatePending(
            "SIM-TEST-001", "PC-TEST-001", "127.0.0.1", "Windows 11", "10.0", "tester");
        That(trung!.Id == yeuCau.Id, "Không được tạo trùng yêu cầu chờ cho cùng một máy.");

        string maThietBi = Guid.NewGuid().ToString("N");
        string token = Guid.NewGuid().ToString("N");
        string maThucTe = thietBi.EnsureApprovedDevice(
            yeuCau.MachineCode, yeuCau.MachineName, maThietBi, token,
            yeuCau.IpAddress, yeuCau.OsName, yeuCau.OsVersion, yeuCau.WindowsUser);
        ghepNoi.Approve(yeuCau.Id, maThucTe, token, "admin", DateTime.Now);

        That(thietBi.FindDeviceCodeByToken(token) == maThucTe, "Token đã duyệt phải trả đúng mã thiết bị.");
        That(ghepNoi.FindByToken(token)?.State == PairingState.Approved, "Yêu cầu phải chuyển sang Approved.");

        thietBi.RevokeDevice(maThucTe);
        That(thietBi.FindDeviceCodeByToken(token) is null, "Sau thu hồi, token không còn hợp lệ.");
    }

    private static void KiemTraIngestion(SqliteDatabase db)
    {
        var thietBi = new KhoThietBi(db);
        var duLieu = new KhoDuLieuGiamSat(db);
        var dichVu = new TelemetryIngestionService(thietBi, duLieu, duLieu, duLieu);
        SystemConfiguration cauHinh = SystemConfiguration.Default() with
        {
            CpuThreshold = 50,
            RamThreshold = 50,
            DiskThreshold = 50
        };

        var telemetry = new TelemetryData
        {
            MachineCode = "SIM-TEST-002",
            MachineName = "PC-TEST-002",
            CpuPercent = 250,
            RamPercent = -20,
            DiskPercent = 200,
            IpAddress = "not-an-ip",
            UptimeSeconds = -5,
            Hardware = new HardwareInfo
            {
                CpuName = "CPU kiểm tra",
                CpuCores = 8,
                CpuThreads = 16,
                CpuSpeedGhz = 3.2,
                RamTotalGb = 16,
                GpuName = "GPU kiểm tra",
                Resolution = "1920 x 1080",
                MonitorCount = 2,
                NetworkAdapter = "NIC kiểm tra",
                Disks = new List<DiskInfo> { new("C:", 100, 80) },
                Peripherals = new List<string> { "Bàn phím kiểm tra" }
            }
        };

        IngestionResult ketQua = dichVu.XuLy("MT-TEST-002", telemetry, cauHinh, "192.168.1.20");
        That(ketQua.Accepted, "Gói telemetry hợp lệ phải được chấp nhận.");
        That(telemetry.CpuPercent == 100 && telemetry.RamPercent == 0, "Phần trăm phải bị kẹp về [0,100].");
        That(telemetry.IpAddress == "192.168.1.20", "IP sai định dạng phải lấy IP kết nối.");
        That(telemetry.UptimeSeconds == 0, "Uptime âm phải bị chuẩn hoá.");

        IReadOnlyList<ResourceSample> mau = duLieu.GetRecentGlobal(1);
        That(mau.Count == 1 && mau[0].DeviceCode == "MT-TEST-002", "Phải ghi được mẫu tài nguyên.");
        That(ketQua.AlertsCreated >= 1, "Vượt ngưỡng phải tạo ít nhất một cảnh báo.");
        That(((IAlertRepository)duLieu).GetAll().Count >= 1, "Cảnh báo phải được lưu vào SQLite.");

        DeviceDetail? chiTiet = thietBi.GetDevice("MT-TEST-002");
        That(chiTiet is not null, "Phải đọc lại được thiết bị vừa gửi.");
        if (chiTiet is not null)
        {
            That(chiTiet.CpuName == "CPU kiểm tra"
                && chiTiet.CpuCores == 8
                && chiTiet.CpuThreads == 16
                && chiTiet.CpuSpeedGhz == 3.2
                && chiTiet.RamTotalGb == 16
                && chiTiet.GpuName == "GPU kiểm tra"
                && chiTiet.Resolution == "1920 x 1080"
                && chiTiet.MonitorCount == 2
                && chiTiet.NetworkAdapter == "NIC kiểm tra",
                "Thông tin phần cứng phải được lưu đầy đủ vào bảng devices.");
            That(chiTiet.Disks.Count == 1 && chiTiet.Peripherals.Contains("Bàn phím kiểm tra"),
                "Ổ đĩa và thiết bị ngoại vi phải được lưu.");
        }
    }

    private static void KiemTraQuyenRiengTu()
    {
        foreach (Type kieu in new[] { typeof(InputPointSample), typeof(InputSessionSample) })
        {
            bool coNoiDung = kieu.GetProperties().Any(p =>
                p.Name.Contains("Content", StringComparison.OrdinalIgnoreCase) ||
                p.Name.Contains("NoiDung", StringComparison.OrdinalIgnoreCase) ||
                p.Name.Contains("Text", StringComparison.OrdinalIgnoreCase));
            That(!coNoiDung, $"{kieu.Name} không được chứa nội dung gõ phím.");
        }

        That(
            typeof(KeylogEntrySample).GetProperty("Text") is not null,
            "KeylogEntrySample phải có trường Text để lưu nội dung gõ.");

        That(
            typeof(ActivitySample).GetProperties().All(p =>
                !p.Name.Contains("Content", StringComparison.OrdinalIgnoreCase)
                && !p.Name.Contains("Text", StringComparison.OrdinalIgnoreCase)
                && !p.Name.Contains("NoiDung", StringComparison.OrdinalIgnoreCase)),
            "ActivitySample chỉ được chứa tên ứng dụng/cửa sổ, không chứa nội dung gõ.");
    }

    private static void KiemTraKeylog(SqliteDatabase db)
    {
        var thietBi = new KhoThietBi(db);
        var duLieu = new KhoDuLieuGiamSat(db);
        var dichVu = new TelemetryIngestionService(thietBi, duLieu, duLieu, duLieu);

        var telemetry = new TelemetryData
        {
            MachineCode = "SIM-KEY-001",
            MachineName = "PC-KEY-001"
        };
        DateTime moc = DateTime.Now;
        telemetry.Keylogs.Add(new KeylogEntrySample
        {
            CapturedAt = moc.AddSeconds(-10),
            WindowTitle = "Notepad",
            ProcessName = "notepad.exe",
            Text = "hello keylog",
            KeyCount = 12
        });
        telemetry.Keylogs.Add(new KeylogEntrySample
        {
            CapturedAt = moc.AddSeconds(-5),
            WindowTitle = "Google - Chrome",
            ProcessName = "chrome.exe",
            Text = "newer keylog",
            KeyCount = 5
        });

        IngestionResult ketQua = dichVu.XuLy("MT-KEY-001", telemetry, SystemConfiguration.Default());
        That(ketQua.Accepted, "Gói telemetry có keylog phải được chấp nhận.");

        IReadOnlyList<KeylogRecord> ds = duLieu.GetKeylogs(
            null,
            DateTime.Now.AddMinutes(-5),
            DateTime.Now.AddMinutes(5),
            "keylog",
            10);
        That(ds.Count == 2, "Phải truy vấn được đủ hai đoạn keylog.");
        That(ds[0].Text == "newer keylog", "Đoạn gõ mới nhất phải đứng đầu danh sách.");
        That(ds[1].Text == "hello keylog", "Đoạn cũ hơn phải nằm sau.");
        That(ds[0].ProcessName == "chrome.exe", "Keylog phải giữ tên tiến trình.");
        That(ds[1].DeviceName == "PC-KEY-001", "Keylog phải join được tên thiết bị.");

        IReadOnlyList<KeylogDeviceRecord> theoTbm = duLieu.GetKeylogDevices(
            DateTime.Now.AddMinutes(-5),
            DateTime.Now.AddMinutes(5),
            null);
        That(theoTbm.Count == 1, "Danh sách máy có keylog phải gom đúng một thiết bị.");
        That(theoTbm[0].DeviceName == "PC-KEY-001", "Danh sách máy phải giữ tên thiết bị.");
        That(theoTbm[0].SegmentCount == 2, "Danh sách máy phải đếm đúng số đoạn.");
        That(theoTbm[0].KeyCount == 17, "Danh sách máy phải cộng đúng số phím.");

        IReadOnlyList<KeylogDeviceRecord> khongKhop = duLieu.GetKeylogDevices(
            DateTime.Now.AddMinutes(-5),
            DateTime.Now.AddMinutes(5),
            "chuỗi không tồn tại");
        That(khongKhop.Count == 0, "Lọc từ khoá không khớp phải trả về danh sách rỗng.");
    }

    private static void KiemTraHoatDong(SqliteDatabase db)
    {
        var thietBi = new KhoThietBi(db);
        var duLieu = new KhoDuLieuGiamSat(db);
        var dichVu = new TelemetryIngestionService(thietBi, duLieu, duLieu, duLieu);

        var telemetry = new TelemetryData
        {
            MachineCode = "SIM-ACT-001",
            MachineName = "PC-ACT-001",
            WindowsUser = "an.nguyen"
        };
        telemetry.Activities.Add(new ActivitySample
        {
            ObservedAt = DateTime.Now.AddMinutes(-3),
            ProcessName = "chrome.exe",
            WindowTitle = "YouTube - Google Chrome",
            IdleSeconds = 0
        });
        telemetry.Activities.Add(new ActivitySample
        {
            ObservedAt = DateTime.Now.AddMinutes(-2),
            ProcessName = "chrome.exe",
            WindowTitle = "YouTube - Google Chrome",
            IdleSeconds = 5
        });
        telemetry.Activities.Add(new ActivitySample
        {
            ObservedAt = DateTime.Now.AddMinutes(-1),
            ProcessName = "WINWORD.EXE",
            WindowTitle = "Báo cáo tuần 49 - Word",
            IdleSeconds = 0
        });
        telemetry.Activities.Add(new ActivitySample
        {
            ObservedAt = DateTime.Now,
            ProcessName = "   ",
            WindowTitle = "   ",
            IdleSeconds = 0
        });

        IngestionResult ketQua = dichVu.XuLy("MT-ACT-001", telemetry, SystemConfiguration.Default());
        That(ketQua.Accepted, "Gói telemetry có hoạt động phải được chấp nhận.");

        DateTime tu = DateTime.Now.AddMinutes(-10);
        DateTime den = DateTime.Now.AddMinutes(10);
        IReadOnlyList<ActivityRecord> lichSu = duLieu.GetActivityHistory("MT-ACT-001", tu, den, 50);
        That(lichSu.Count == 2, "Cửa sổ lặp phải được gộp; cửa sổ khác tạo mốc mới.");
        That(lichSu[0].ProcessName == "WINWORD.EXE", "Lịch sử phải sắp xếp mốc mới nhất lên đầu.");
        That(lichSu.All(t => t.DeviceName == "PC-ACT-001"), "Hoạt động phải join được tên thiết bị.");
        That(lichSu.All(t => t.WindowsUser == "an.nguyen"), "Hoạt động phải giữ tài khoản Windows.");
        That(lichSu.Any(t => t.WindowTitle.Contains("YouTube", StringComparison.Ordinal)
            && t.ProcessName == "chrome.exe"), "Hoạt động phải giữ ứng dụng và tiêu đề cửa sổ.");

        IReadOnlyList<ActivityRecord> moiNhat = duLieu.GetLatestActivities(DateTime.Now.AddMinutes(-10), den, 50);
        ActivityRecord cuaMay = moiNhat.Single(t => t.DeviceCode == "MT-ACT-001");
        That(cuaMay.ProcessName == "WINWORD.EXE" && cuaMay.IdleSeconds == 0,
            "Mốc gần nhất của máy phải là cửa sổ mới nhất kèm thời gian không thao tác.");

        IReadOnlyList<ActivityRecord> mayKhac = duLieu.GetActivityHistory("MT-KHONG-CO", tu, den, 50);
        That(mayKhac.Count == 0, "Máy không có hoạt động phải trả về danh sách rỗng.");

        ((IActivityRepository)duLieu).CleanupActivities(DateTime.Now.AddDays(1));
        That(duLieu.GetActivityHistory("MT-ACT-001", tu, den, 50).Count == 0,
            "Dọn dẹp theo mốc thời gian phải xoá được mẫu hoạt động.");
    }

    private static void KiemTraNhatKy(SqliteDatabase db)
    {
        var kho = new KhoNhatKy(db);
        kho.Insert(
            "Information",
            "Kiểm thử",
            "Mở màn hình \"Nhật ký hệ thống\"",
            "tester-01",
            "Admin",
            "PC-LOG-01",
            "ThaoTacQuanTri",
            "Thành công",
            true);
        kho.Insert(
            "Warning",
            "Kiểm thử",
            "Cảnh báo ngưỡng CPU",
            "tester-02",
            "Operator",
            "PC-LOG-02",
            "CanhBaoServer",
            "Thất bại",
            false);

        IReadOnlyList<AuditLogRecord> theoTuKhoa = kho.Query(
            DateTime.Now.AddMinutes(-5),
            DateTime.Now.AddMinutes(5),
            null,
            null,
            "Nhật ký",
            50);
        That(theoTuKhoa.Count == 1, "Lọc từ khoá phải trả về đúng bản ghi khớp.");
        That(theoTuKhoa[0].Actor == "tester-01", "Bản ghi lọc phải đúng tài khoản.");

        IReadOnlyList<AuditLogRecord> theoNhom = kho.Query(
            DateTime.MinValue,
            DateTime.MaxValue,
            "CanhBaoServer",
            "tester-02",
            "CPU",
            50);
        That(
            theoNhom.Count == 1 && theoNhom[0].Category == "CanhBaoServer",
            "Lọc theo nhóm + tài khoản + từ khoá phải trả về đúng bản ghi.");

        IReadOnlyList<AuditLogRecord> tatCa = kho.GetAll(50);
        That(tatCa.Count >= 2, "GetAll phải đọc được nhật ký vừa ghi.");
        kho.Insert("Information", "Kiểm thử", "Tiến độ 50%", "nv_01", null, "PC!_01", "Khac", "OK", false);
        foreach (string tuKhoa in new[] { "%", "_", "!_" })
        {
            var loc = kho.Query(DateTime.MinValue, DateTime.MaxValue, null, null, tuKhoa);
            That(loc.Count == 1 && loc[0].Actor == "nv_01", $"Nhật ký khớp sai với '{tuKhoa}'.");
        }
    }

    private static void KiemTraGiaoThuc()
    {
        using var boDem = new MemoryStream();
        var goi = new ThongDiep { Loai = LoaiThongDiep.ThongSo, ThanhCong = true, ThongBao = "ok" };
        XuLyGoiTinTcp.GuiJsonAsync(boDem, goi).GetAwaiter().GetResult();
        byte[] mang = boDem.ToArray();
        int doDai = System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(mang.AsSpan(0, 4));
        That(doDai > 0 && doDai == mang.Length - 4, "4 byte đầu phải chứa đúng độ dài payload big-endian.");

        boDem.Position = 0;
        ThongDiep? doc = XuLyGoiTinTcp.NhanJsonAsync<ThongDiep>(boDem).GetAwaiter().GetResult();
        That(doc?.Loai == LoaiThongDiep.ThongSo && doc.ThanhCong, "JSON phải đọc lại đúng sau khi đóng gói.");

        using var anh = new MemoryStream();
        byte[] jpeg = new byte[] { 0xFF, 0xD8, 0xFF, 0xD9 };
        XuLyGoiTinTcp.GuiKhungNhiPhanAsync(anh, jpeg).GetAwaiter().GetResult();
        anh.Position = 0;
        byte[]? docAnh = XuLyGoiTinTcp
            .NhanKhungNhiPhanAsync(anh, XuLyGoiTinTcp.KichThuocToiDaAnh)
            .GetAwaiter()
            .GetResult();
        That(docAnh is not null && docAnh.SequenceEqual(jpeg), "Khung JPEG phải đọc lại đúng.");
    }

    private static void KiemTraBamMatKhau()
    {
        (byte[] hash, byte[] salt, int iterations) = BamMatKhau.Tao("Admin@123");
        That(BamMatKhau.KiemTra("Admin@123", hash, salt, iterations), "Mật khẩu đúng phải xác thực thành công.");
        That(!BamMatKhau.KiemTra("wrong", hash, salt, iterations), "Mật khẩu sai phải bị từ chối.");

        (_, byte[] saltKhac, _) = BamMatKhau.Tao("Admin@123");
        That(!salt.SequenceEqual(saltKhac), "Mỗi tài khoản phải có salt riêng.");
    }

    private static void That(bool dieuKien, string thongBao)
    {
        if (!dieuKien)
        {
            throw new InvalidOperationException(thongBao);
        }
    }
}
