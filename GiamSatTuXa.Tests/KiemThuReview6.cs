using System.Reflection;
using GiamSatTuXa.DungChung.DichVu;
using GiamSatTuXa.DungChung.DuLieu;
using GiamSatTuXa.DungChung.Kho;
using GiamSatTuXa.DungChung.MoHinh;
using GiamSatTuXa.MayChu.NhatKy;
using GiamSatTuXa.MayChu.Pairing;
using GiamSatTuXa.MayKhach.Collectors;

namespace GiamSatTuXa.Tests;

/// <summary>
/// Regression cho đợt rà soát PR #6: escape LIKE keylog, khóa phiên theo thiết bị,
/// gán MaYeuCau đúng máy sở hữu và cổng ghi keylog trước khi duyệt.
/// </summary>
internal static class KiemThuReview6
{
    private static void That(bool dung, string thongBao)
    {
        if (!dung) throw new InvalidOperationException(thongBao);
    }

    private static string TaoMay(KhoDuLieu kho, string ma) =>
        kho.ThietBi.EnsureApprovedDevice(ma, $"Máy {ma}", ma, Guid.NewGuid().ToString("N"),
            "127.0.0.1", "Windows", "10", "test");

    /// <summary>% và _ trong từ khóa/te thiết bị phải là ký tự thường, không phải wildcard.</summary>
    public static void KeylogEscape(KhoDuLieu kho)
    {
        TaoMay(kho, "KEYLOG-ESC");

        DateTime moc = DateTime.Now;
        kho.GiamSat.InsertKeylogs("KEYLOG-ESC", new[]
        {
            new KeylogEntrySample { CapturedAt = moc.AddSeconds(-30), WindowTitle = "A_B%!C", ProcessName = "app.exe", Text = "gia_tri 50% x!y", KeyCount = 3 },
            new KeylogEntrySample { CapturedAt = moc.AddSeconds(-20), WindowTitle = "AXB", ProcessName = "app.exe", Text = "giaXtri 500 xxy", KeyCount = 3 },
        });

        DateTime tu = moc.AddMinutes(-10), den = moc.AddMinutes(10);

        // "_" trong từ khóa không được khớp "giaXtri".
        IReadOnlyList<KeylogRecord> ds = kho.GiamSat.GetKeylogs(null, tu, den, "gia_tri", 10);
        That(ds.Count == 1 && ds[0].Text.Contains("gia_tri", StringComparison.Ordinal),
            "Tìm 'gia_tri' phải khớp đúng 1 đoạn có dấu gạch dưới thật.");

        // "%" trong từ khóa không được khớp "500".
        ds = kho.GiamSat.GetKeylogs(null, tu, den, "50%", 10);
        That(ds.Count == 1 && ds[0].Text.Contains("50%", StringComparison.Ordinal),
            "Tìm '50%' phải khớp đúng 1 đoạn có dấu % thật.");

        // "!" (ký tự escape) không được nuốt ký tự kế tiếp.
        ds = kho.GiamSat.GetKeylogs(null, tu, den, "x!y", 10);
        That(ds.Count == 1 && ds[0].Text.Contains("x!y", StringComparison.Ordinal),
            "Tìm 'x!y' phải khớp đúng đoạn chứa 'x!y'.");

        // "!" đơn lẻ cũng là ký tự thường (escape thành "!!").
        ds = kho.GiamSat.GetKeylogs(null, tu, den, "!", 10);
        That(ds.Count == 1, "Tìm '!' phải khớp đúng 1 đoạn có dấu chấm than thật.");

        // Bộ lọc thiết bị theo tên hiển thị chứa "_" cũng phải escape.
        ds = kho.GiamSat.GetKeylogs("KEYLOG_ESC", tu, den, null, 10);
        That(ds.Count == 0, "Tên thiết bị 'KEYLOG_ESC' không được wildcard '_' khớp 'KEYLOG-ESC'.");
        ds = kho.GiamSat.GetKeylogs("KEYLOG-ESC", tu, den, null, 10);
        That(ds.Count == 2, "Tìm theo mã thiết bị đúng phải trả cả hai đoạn.");

        // Danh sách máy theo từ khóa cũng dùng escape.
        IReadOnlyList<KeylogDeviceRecord> may = kho.GiamSat.GetKeylogDevices(tu, den, "gia_tri");
        That(may.Count == 1 && may[0].DeviceCode == "KEYLOG-ESC",
            "GetKeylogDevices với từ khóa chứa '_' phải escape đúng.");
    }

    /// <summary>Hai máy trùng id phiên (US-LOCAL-...) không được ghi đè lẫn nhau.</summary>
    public static void PhienKhongGhiDe(KhoDuLieu kho)
    {
        TaoMay(kho, "SES-A");
        TaoMay(kho, "SES-B");

        UserSessionSample Phien(string trangThai) => new()
        {
            Id = "US-LOCAL-PC_LAB",
            WindowsAccount = "user",
            StartedAt = DateTime.Now.AddHours(-1),
            Status = trangThai,
            LockState = "",
            DurationSeconds = 3600,
            Active = true,
        };

        kho.GiamSat.ReplaceUserSessions("SES-A", new[] { Phien("Máy A") });
        kho.GiamSat.ReplaceUserSessions("SES-B", new[] { Phien("Máy B") });

        IReadOnlyList<UserSessionRecord> ds = kho.GiamSat.GetUserSessions();
        That(ds.Count(r => r.Id == "US-LOCAL-PC_LAB") == 2,
            "Cùng id phiên trên hai máy phải tồn tại thành hai dòng riêng.");
        That(ds.Any(r => r.DeviceCode == "SES-A" && r.StatusText == "Máy A"),
            "Phiên của máy A phải giữ nguyên trạng thái của máy A.");
        That(ds.Any(r => r.DeviceCode == "SES-B" && r.StatusText == "Máy B"),
            "Phiên của máy B phải giữ nguyên trạng thái của máy B.");

        // Cùng máy gửi lại cùng id vẫn cập nhật tại chỗ (không nhân dòng).
        kho.GiamSat.ReplaceUserSessions("SES-A", new[] { Phien("Máy A - cập nhật") });
        ds = kho.GiamSat.GetUserSessions();
        That(ds.Count(r => r.Id == "US-LOCAL-PC_LAB") == 2
            && ds.Any(r => r.DeviceCode == "SES-A" && r.StatusText == "Máy A - cập nhật"),
            "Cùng máy gửi lại cùng id phiên phải cập nhật đúng dòng của máy đó.");
    }

    /// <summary>Server không cấp token cho máy khác dù biết đúng MaYeuCau của máy đã duyệt.</summary>
    public static void GhepNoiDungMaYeuCau(KhoDuLieu kho)
    {
        string thuMuc = Path.Combine(Path.GetTempPath(), $"nmp-review6-{Guid.NewGuid():N}");
        Directory.CreateDirectory(thuMuc);
        try
        {
            var dichVu = new DichVuGhepNoi(kho.GiamSat, kho.ThietBi, kho.CauHinh,
            new GhiNhatKyMayChu(thuMuc, kho.NhatKy));

            // Máy nạn nhân: tạo yêu cầu, được Admin duyệt.
            PairingRequestRecord yeuCau = kho.GiamSat.CreatePending(
                "NAP-NHAN-001", "PC_NAN_LIN", "127.0.0.1", "Windows 11", "10.0", "nan");
            string token = Guid.NewGuid().ToString("N");
            string maThietBi = kho.ThietBi.EnsureApprovedDevice(
                yeuCau.MachineCode, yeuCau.MachineName, "DEV-NAN-001", token,
                yeuCau.IpAddress, yeuCau.OsName, yeuCau.OsVersion, yeuCau.WindowsUser);
            kho.GiamSat.Approve(yeuCau.Id, maThietBi, token, "admin", DateTime.Now);

            // Máy tấn công: biết đúng MaYeuCau nhưng MachineCode khác.
            var goiTanCong = new ThongDiep
            {
                Loai = LoaiThongDiep.GhepNoi,
                MaYeuCau = yeuCau.Id,
                DangKy = new ThongTinDangKy
                {
                    MachineCode = "KE-TAN-CONG-001",
                    MachineName = "PC_TAN_LIN",
                    IpAddress = "127.0.0.1",
                    OsName = "Windows",
                    WindowsUser = "tan",
                },
            };
            ThongDiep phanHoiTanCong = dichVu.XuLy(goiTanCong, "127.0.0.1");
            That(phanHoiTanCong.TrangThai != "approved" && string.IsNullOrEmpty(phanHoiTanCong.Token),
                "Server không được cấp token cho máy khác dù biết đúng MaYeuCau.");

            // Chính chủ: cùng MaYeuCau + đúng MachineCode phải vẫn lấy được token.
            var goiChinhChu = new ThongDiep
            {
                Loai = LoaiThongDiep.GhepNoi,
                MaYeuCau = yeuCau.Id,
                DangKy = new ThongTinDangKy
                {
                    MachineCode = yeuCau.MachineCode,
                    MachineName = yeuCau.MachineName,
                    IpAddress = "127.0.0.1",
                    OsName = "Windows",
                    WindowsUser = "nan",
                },
            };
            ThongDiep phanHoiChinhChu = dichVu.XuLy(goiChinhChu, "127.0.0.1");
            That(phanHoiChinhChu.TrangThai == "approved" && phanHoiChinhChu.Token == token,
                "Máy chính chủ phải lấy được token bằng MaYeuCau của mình.");
        }
        finally
        {
            try { Directory.Delete(thuMuc, recursive: true); }
            catch (IOException) { }
        }
    }

    /// <summary>
    /// Trước duyệt: CollectAsync không xả dữ liệu; sau duyệt mới ghi và gửi.
    /// CapNhatTelemetry là delegate nhận Action<TelemetryData> nên test áp action
    /// lên một TelemetryData thật, đúng hợp đồng với CollectorRunner/aggregator.
    /// </summary>
    public static void KeylogChuaDuyetKhongGui()
    {
        var collector = new KeylogCollector();
        try
        {
            var duLieu = new TelemetryData();
            CapNhatTelemetry capNhat = action => action(duLieu);

            // Gieo sẵn một đoạn đang chờ gửi vào hàng đợi nội bộ (đúng trạng thái
            // trước bản vá: hook đã tích lũy keylog khi client còn chờ duyệt).
            List<KeylogEntrySample> hangCho = LayTruong<List<KeylogEntrySample>>(collector, "_choGui");
            hangCho.Add(new KeylogEntrySample
            {
                CapturedAt = DateTime.Now, WindowTitle = "W", ProcessName = "p.exe",
                Text = "chua-duyet", KeyCount = 1,
            });

            // Mặc định _choPhepGhi = false (trạng thái chưa duyệt).
            collector.CollectAsync(capNhat).GetAwaiter().GetResult();
            That(duLieu.Keylogs.Count == 0,
                "Khi chưa được duyệt, CollectAsync không được đẩy keylog vào telemetry.");

            // Sau duyệt: DatChoPhepGhi(true) mới bắt đầu ghi và xả dữ liệu.
            collector.DatChoPhepGhi(true);
            hangCho.Add(new KeylogEntrySample
            {
                CapturedAt = DateTime.Now, WindowTitle = "W", ProcessName = "p.exe",
                Text = "sau-duyet", KeyCount = 1,
            });
            collector.CollectAsync(capNhat).GetAwaiter().GetResult();
            That(duLieu.Keylogs.Count == 1 && duLieu.Keylogs[0].Text == "sau-duyet",
                "Sau khi duyệt, keylog phải được ghi và gửi bình thường.");

            // Bị thu hồi: DatChoPhepGhi(false) phải xóa sạch đoạn đang chờ gửi,
            // và CollectAsync kế tiếp không xả thêm dữ liệu nào.
            hangCho.Add(new KeylogEntrySample
            {
                CapturedAt = DateTime.Now, WindowTitle = "W", ProcessName = "p.exe",
                Text = "se-bi-xoa", KeyCount = 1,
            });
            collector.DatChoPhepGhi(false);
            collector.CollectAsync(capNhat).GetAwaiter().GetResult();
            That(duLieu.Keylogs.Count == 1,
                "Sau khi thu hồi quyền, đoạn đang chờ phải bị xóa và không được gửi.");
        }
        finally
        {
            collector.Dispose();
        }
    }

    /// <summary>Đọc trường private của collector (null là lỗi giao tiếp test).</summary>
    private static T LayTruong<T>(object doiTuong, string tenTruong)
    {
        FieldInfo? truong = doiTuong.GetType().GetField(tenTruong, BindingFlags.NonPublic | BindingFlags.Instance);
        That(truong is not null, $"Không tìm thấy trường '{tenTruong}' trong {doiTuong.GetType().Name}.");
        object? giaTri = truong!.GetValue(doiTuong);
        That(giaTri is T, $"Trường '{tenTruong}' không phải kiểu {typeof(T).Name}.");
        return (T)giaTri!;
    }
}
