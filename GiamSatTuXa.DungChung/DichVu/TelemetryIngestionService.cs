using GiamSatTuXa.DungChung.Kho;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.DungChung.DichVu;

public sealed record IngestionResult(bool Accepted, string Message, int AlertsCreated);

/// <summary>
/// Chuẩn hoá, kiểm tra và ghi dữ liệu telemetry. Chỉ Server sử dụng lớp này để ghi;
/// Controller không có đường ghi telemetry.
/// </summary>
public sealed class TelemetryIngestionService
{
    private const int SoCanhBaoToiDaMoiGoi = 20;
    private const int SoTienTrinhToiDa = 120;
    private const int SoCardMangToiDa = 20;
    private const int SoPhienToiDa = 100;
    private const int SoDiemNhapToiDa = 120;
    private const int SoKeylogToiDa = 50;
    private const int DoDaiKeylogToiDa = 2000;
    private const int SoHoatDongToiDa = 30;

    private readonly IDeviceRepository _thietBi;
    private readonly ITelemetryRepository _thongSo;
    private readonly IAlertRepository _canhBao;
    private readonly IActivityRepository _hoatDong;

    public TelemetryIngestionService(
        IDeviceRepository thietBi,
        ITelemetryRepository thongSo,
        IAlertRepository canhBao,
        IActivityRepository hoatDong)
    {
        _thietBi = thietBi;
        _thongSo = thongSo;
        _canhBao = canhBao;
        _hoatDong = hoatDong;
    }

    public IngestionResult XuLy(
        string deviceCode,
        TelemetryData duLieu,
        SystemConfiguration cauHinh,
        string diaChiTuXa = "")
    {
        if (string.IsNullOrWhiteSpace(deviceCode))
        {
            return new IngestionResult(false, "Thiếu mã thiết bị.", 0);
        }

        if (duLieu is null)
        {
            return new IngestionResult(false, "Gói tin thông số rỗng.", 0);
        }

        ChuanHoa(duLieu, deviceCode, diaChiTuXa);
        LocChiSo(duLieu, cauHinh);

        int soCanhBao = 0;
        _thietBi.UpsertFromTelemetry(duLieu, markOnline: true);
        _thongSo.Insert(deviceCode, duLieu);

        if (duLieu.Processes.Count > 0)
        {
            _hoatDong.ReplaceProcesses(deviceCode, duLieu.SentAt, duLieu.Processes);
        }

        if (duLieu.NetworkCards.Count > 0 || !cauHinh.CollectNetwork)
        {
            _hoatDong.ReplaceNetworkCards(deviceCode, duLieu.SentAt, duLieu.NetworkCards);
        }

        if (duLieu.UserSessions.Count > 0)
        {
            _hoatDong.ReplaceUserSessions(deviceCode, duLieu.UserSessions);
        }

        if (duLieu.InputSessions.Count > 0)
        {
            _hoatDong.ReplaceInputSessions(deviceCode, duLieu.InputSessions);
        }

        if (duLieu.InputPoints.Count > 0)
        {
            _hoatDong.InsertInputPoints(deviceCode, duLieu.InputPoints);
        }

        if (duLieu.Keylogs.Count > 0)
        {
            _hoatDong.InsertKeylogs(deviceCode, duLieu.Keylogs);
        }

        if (duLieu.Activities.Count > 0)
        {
            _hoatDong.InsertActivities(deviceCode, duLieu.WindowsUser, duLieu.Activities);
        }

        foreach (ClientAlert canhBaoClient in duLieu.Alerts)
        {
            if (string.IsNullOrWhiteSpace(canhBaoClient.Content))
            {
                continue;
            }

            if (_canhBao.HasRecent(deviceCode, canhBaoClient.Type, 5))
            {
                continue;
            }

            _canhBao.Insert(
                deviceCode,
                canhBaoClient.Content,
                canhBaoClient.Severity,
                "Client",
                canhBaoClient.Type,
                canhBaoClient.ObservedValue,
                canhBaoClient.Reason,
                canhBaoClient.Snapshot,
                duLieu.SentAt,
                new[] { $"Client báo lúc {duLieu.SentAt:HH:mm:ss dd/MM/yyyy}." });
            soCanhBao++;
        }

        soCanhBao += TaoCanhBaoNguong(deviceCode, duLieu, cauHinh);
        return new IngestionResult(true, "Đã ghi dữ liệu telemetry.", soCanhBao);
    }

    public int TaoCanhBaoOffline(IEnumerable<string> maThietBi, DateTime at)
    {
        int soLuong = 0;
        foreach (string ma in maThietBi)
        {
            if (_canhBao.HasRecent(ma, "Offline", 10))
            {
                continue;
            }

            _canhBao.Insert(
                ma,
                "Thiết bị mất kết nối với máy chủ.",
                AlertSeverity.Critical,
                "Server",
                "Offline",
                "Không nhận được heartbeat",
                $"Quá thời gian xác định Offline",
                string.Empty,
                at,
                new[] { $"Server xác định Offline lúc {at:HH:mm:ss dd/MM/yyyy}." });
            soLuong++;
        }

        return soLuong;
    }

    private int TaoCanhBaoNguong(string deviceCode, TelemetryData duLieu, SystemConfiguration cauHinh)
    {
        int soLuong = 0;

        if (cauHinh.CollectCpu && duLieu.CpuPercent >= cauHinh.CpuThreshold)
        {
            soLuong += TaoMotCanhBaoNguong(
                deviceCode,
                "CPU",
                duLieu.CpuPercent,
                cauHinh.CpuThreshold,
                "CPU",
                duLieu.SentAt);
        }

        if (cauHinh.CollectRam && duLieu.RamPercent >= cauHinh.RamThreshold)
        {
            soLuong += TaoMotCanhBaoNguong(
                deviceCode,
                "RAM",
                duLieu.RamPercent,
                cauHinh.RamThreshold,
                "RAM",
                duLieu.SentAt);
        }

        if (cauHinh.CollectDisk && duLieu.DiskPercent >= cauHinh.DiskThreshold)
        {
            soLuong += TaoMotCanhBaoNguong(
                deviceCode,
                "Ổ đĩa",
                duLieu.DiskPercent,
                cauHinh.DiskThreshold,
                "Ổ đĩa",
                duLieu.SentAt);
        }

        return soLuong;
    }

    private int TaoMotCanhBaoNguong(
        string deviceCode,
        string tenChiSo,
        double giaTri,
        double nguong,
        string loai,
        DateTime at)
    {
        if (_canhBao.HasRecent(deviceCode, loai, 10))
        {
            return 0;
        }

        AlertSeverity mucDo = giaTri >= Math.Max(nguong, 95) ? AlertSeverity.Critical : AlertSeverity.Warning;
        _canhBao.Insert(
            deviceCode,
            $"{tenChiSo} vượt ngưỡng cấu hình ({nguong:0.#}%).",
            mucDo,
            "Server",
            loai,
            $"{giaTri:0.#}%",
            $"Ngưỡng cảnh báo {tenChiSo}: {nguong:0.#}%",
            $"{tenChiSo}: {giaTri:0.#}%",
            at,
            new[]
            {
                $"Thiết bị gửi chỉ số {tenChiSo} = {giaTri:0.#}% lúc {at:HH:mm:ss dd/MM/yyyy}.",
                $"Server so sánh với ngưỡng {nguong:0.#}% và tạo cảnh báo."
            });
        return 1;
    }

    // Lọc sau chuẩn hóa vì DiskPercent có thể được tính lại từ danh sách ổ đĩa.
    private static void LocChiSo(TelemetryData duLieu, SystemConfiguration cauHinh)
    {
        HardwareInfo phanCung = duLieu.Hardware!;
        if (!cauHinh.CollectCpu)
        {
            duLieu.CpuPercent = 0;
            duLieu.TemperatureC = null;
            phanCung.CpuName = string.Empty;
            phanCung.CpuCores = phanCung.CpuThreads = 0;
            phanCung.CpuSpeedGhz = 0;
            foreach (var tienTrinh in duLieu.Processes) tienTrinh.Cpu = 0;
        }
        if (!cauHinh.CollectRam)
        {
            duLieu.RamPercent = 0;
            phanCung.RamTotalGb = 0;
            foreach (var tienTrinh in duLieu.Processes) tienTrinh.RamMb = 0;
        }
        if (!cauHinh.CollectDisk)
        {
            duLieu.DiskPercent = duLieu.DiskReadMbps = duLieu.DiskWriteMbps = 0;
            phanCung.Disks.Clear();
        }
        if (!cauHinh.CollectNetwork)
        {
            duLieu.UploadMbps = duLieu.DownloadMbps = 0;
            phanCung.NetworkAdapter = phanCung.MacAddress = string.Empty;
            duLieu.NetworkCards.Clear();
        }
        duLieu.Alerts.RemoveAll(a => a.Type.ToUpperInvariant() switch
        {
            "CPU" => !cauHinh.CollectCpu,
            "RAM" => !cauHinh.CollectRam,
            "Ổ ĐĨA" or "DISK" => !cauHinh.CollectDisk,
            "MẠNG" or "NETWORK" => !cauHinh.CollectNetwork,
            _ => false
        });
    }

    private static void ChuanHoa(TelemetryData duLieu, string deviceCode, string diaChiTuXa)
    {
        duLieu.DeviceCode = deviceCode;
        duLieu.MachineCode = Chuoi(duLieu.MachineCode, deviceCode);
        duLieu.MachineName = Chuoi(duLieu.MachineName, deviceCode);
        duLieu.WindowsUser = Chuoi(duLieu.WindowsUser, "—");
        duLieu.IpAddress = DiaChiIp(duLieu.IpAddress, diaChiTuXa);
        duLieu.OsName = Chuoi(duLieu.OsName, "Windows");
        duLieu.OsVersion = Chuoi(duLieu.OsVersion, "—");
        duLieu.OsArch = Chuoi(duLieu.OsArch, "x64 (64-bit)");
        duLieu.SentAt = ThoiGian(duLieu.SentAt);
        duLieu.CpuPercent = PhanTram(duLieu.CpuPercent);
        duLieu.RamPercent = PhanTram(duLieu.RamPercent);
        duLieu.DiskPercent = PhanTram(duLieu.DiskPercent);
        duLieu.DiskReadMbps = KhongAm(duLieu.DiskReadMbps);
        duLieu.DiskWriteMbps = KhongAm(duLieu.DiskWriteMbps);
        duLieu.UploadMbps = KhongAm(duLieu.UploadMbps);
        duLieu.DownloadMbps = KhongAm(duLieu.DownloadMbps);
        duLieu.UptimeSeconds = Math.Max(0, duLieu.UptimeSeconds);
        duLieu.TemperatureC = NhietDoHopLe(duLieu.TemperatureC);

        duLieu.Hardware ??= new HardwareInfo();
        HardwareInfo phanCung = duLieu.Hardware;
        phanCung.CpuName = Chuoi(phanCung.CpuName);
        phanCung.CpuCores = Math.Max(0, phanCung.CpuCores);
        phanCung.CpuThreads = Math.Max(0, phanCung.CpuThreads);
        phanCung.CpuSpeedGhz = KhongAm(phanCung.CpuSpeedGhz);
        phanCung.RamTotalGb = KhongAm(phanCung.RamTotalGb);
        phanCung.GpuName = Chuoi(phanCung.GpuName);
        phanCung.Resolution = Chuoi(phanCung.Resolution);
        phanCung.MonitorCount = Math.Max(0, phanCung.MonitorCount);
        phanCung.NetworkAdapter = Chuoi(phanCung.NetworkAdapter);
        phanCung.MacAddress = Chuoi(phanCung.MacAddress);
        phanCung.Peripherals = phanCung.Peripherals
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Select(t => t.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(50)
            .ToList();
        phanCung.Disks = phanCung.Disks
            .Where(o => o is not null && !string.IsNullOrWhiteSpace(o.Name))
            .Select(o => new DiskInfo(o.Name.Trim(), KhongAm(o.TotalGb), Math.Max(0, o.UsedGb)))
            .Take(20)
            .ToList();

        if (duLieu.DiskPercent <= 0 && phanCung.Disks.Count > 0)
        {
            double tong = phanCung.Disks.Sum(o => o.TotalGb);
            double daDung = phanCung.Disks.Sum(o => o.UsedGb);
            if (tong > 0)
            {
                duLieu.DiskPercent = PhanTram(daDung / tong * 100D);
            }
        }

        duLieu.Processes = duLieu.Processes
            .Where(t => t is not null)
            .Select(t => new ProcessSample
            {
                Name = Chuoi(t.Name, "—"),
                Pid = Math.Max(0, t.Pid),
                Cpu = PhanTram(t.Cpu),
                RamMb = KhongAm(t.RamMb),
                Status = Chuoi(t.Status, "Đang chạy")
            })
            .Take(SoTienTrinhToiDa)
            .ToList();

        duLieu.NetworkCards = duLieu.NetworkCards
            .Where(t => t is not null)
            .Select(t => new NetworkCardSample
            {
                Name = Chuoi(t.Name, "—"),
                IpAddress = Chuoi(t.IpAddress),
                MacAddress = Chuoi(t.MacAddress),
                UploadMbps = KhongAm(t.UploadMbps),
                DownloadMbps = KhongAm(t.DownloadMbps),
                TotalSentMb = KhongAm(t.TotalSentMb),
                TotalReceivedMb = KhongAm(t.TotalReceivedMb)
            })
            .Take(SoCardMangToiDa)
            .ToList();

        duLieu.UserSessions = duLieu.UserSessions
            .Where(t => t is not null)
            .Select(t => new UserSessionSample
            {
                Id = Chuoi(t.Id, Guid.NewGuid().ToString("N")),
                WindowsAccount = Chuoi(t.WindowsAccount, "—"),
                StartedAt = ThoiGian(t.StartedAt),
                EndedAt = t.EndedAt is null ? null : ThoiGian(t.EndedAt.Value),
                Status = Chuoi(t.Status, "Đang hoạt động"),
                LockState = Chuoi(t.LockState, "Không có khóa/mở khóa"),
                DurationSeconds = Math.Max(0, t.DurationSeconds),
                Active = t.Active
            })
            .Take(SoPhienToiDa)
            .ToList();

        duLieu.InputSessions = duLieu.InputSessions
            .Where(t => t is not null)
            .Select(t => new InputSessionSample
            {
                Id = Chuoi(t.Id, Guid.NewGuid().ToString("N")),
                UserName = Chuoi(t.UserName, "—"),
                StartedAt = ThoiGian(t.StartedAt),
                EndedAt = t.EndedAt is null ? null : ThoiGian(t.EndedAt.Value),
                EventCount = Math.Max(0, t.EventCount),
                DurationSeconds = Math.Max(0, t.DurationSeconds),
                Status = Chuoi(t.Status, "Đang hoạt động")
            })
            .Take(SoPhienToiDa)
            .ToList();

        duLieu.InputPoints = duLieu.InputPoints
            .Where(t => t is not null)
            .Select(t => new InputPointSample
            {
                RecordedAt = ThoiGian(t.RecordedAt),
                EventCount = Math.Max(0, t.EventCount)
            })
            .Take(SoDiemNhapToiDa)
            .ToList();

        duLieu.Keylogs = duLieu.Keylogs
            .Where(t => t is not null && !string.IsNullOrWhiteSpace(t.Text))
            .Select(t => new KeylogEntrySample
            {
                CapturedAt = ThoiGian(t.CapturedAt),
                WindowTitle = Cat(Chuoi(t.WindowTitle, "—"), 256),
                ProcessName = Cat(Chuoi(t.ProcessName), 128),
                Text = Cat(LamSachNoiDung(t.Text), DoDaiKeylogToiDa),
                KeyCount = Math.Max(0, t.KeyCount)
            })
            .Take(SoKeylogToiDa)
            .ToList();

        duLieu.Activities = duLieu.Activities
            .Where(t => t is not null
                && (!string.IsNullOrWhiteSpace(t.WindowTitle) || !string.IsNullOrWhiteSpace(t.ProcessName)))
            .Select(t => new ActivitySample
            {
                ObservedAt = ThoiGian(t.ObservedAt),
                ProcessName = Cat(Chuoi(t.ProcessName), 128),
                WindowTitle = Cat(Chuoi(t.WindowTitle), 256),
                IdleSeconds = Math.Max(0, t.IdleSeconds)
            })
            .Take(SoHoatDongToiDa)
            .ToList();

        duLieu.Alerts = duLieu.Alerts
            .Where(t => t is not null)
            .Select(t => new ClientAlert
            {
                Type = Chuoi(t.Type, "Khác"),
                Content = t.Content?.Trim() ?? string.Empty,
                Severity = t.Severity,
                ObservedValue = Chuoi(t.ObservedValue, "—"),
                Reason = t.Reason?.Trim() ?? string.Empty,
                Snapshot = t.Snapshot?.Trim() ?? string.Empty
            })
            .Where(t => t.Content.Length > 0)
            .Take(SoCanhBaoToiDaMoiGoi)
            .ToList();
    }

    private static string Chuoi(string? giaTri, string macDinh = "") =>
        string.IsNullOrWhiteSpace(giaTri) ? macDinh : giaTri.Trim();

    private static string Cat(string giaTri, int doDaiToiDa) =>
        giaTri.Length <= doDaiToiDa ? giaTri : giaTri[..doDaiToiDa];

    /// <summary>Giữ ký tự in được và xuống dòng/tab; loại ký tự điều khiển còn lại.</summary>
    private static string LamSachNoiDung(string giaTri)
    {
        var boDem = new System.Text.StringBuilder(giaTri.Length);
        foreach (char kyTu in giaTri)
        {
            if (kyTu is '\r' or '\n' or '\t' || !char.IsControl(kyTu))
            {
                boDem.Append(kyTu);
            }
        }

        return boDem.ToString().Trim();
    }

    private static double PhanTram(double giaTri) =>
        double.IsFinite(giaTri) ? Math.Round(Math.Clamp(giaTri, 0, 100), 1) : 0;

    private static double KhongAm(double giaTri) =>
        double.IsFinite(giaTri) ? Math.Round(Math.Max(0, giaTri), 2) : 0;

    /// <summary>Nhiệt độ chỉ hợp lệ trong khoảng máy tính thực tế; ngoài ra coi như không có cảm biến.</summary>
    private static double? NhietDoHopLe(double? giaTri) =>
        giaTri is { } nhietDo && double.IsFinite(nhietDo) && nhietDo >= -40 && nhietDo <= 150
            ? Math.Round(nhietDo, 1)
            : null;

    private static DateTime ThoiGian(DateTime giaTri)
    {
        DateTime now = DateTime.Now;
        if (giaTri == default || giaTri > now.AddMinutes(5))
        {
            return now;
        }

        if (giaTri < now.AddDays(-30))
        {
            return now;
        }

        return giaTri;
    }

    private static string DiaChiIp(string? diaChi, string duPhong)
    {
        if (System.Net.IPAddress.TryParse(diaChi, out System.Net.IPAddress? ip))
        {
            return ip.ToString();
        }

        return System.Net.IPAddress.TryParse(duPhong, out System.Net.IPAddress? ipDuPhong)
            ? ipDuPhong.ToString()
            : string.Empty;
    }
}
