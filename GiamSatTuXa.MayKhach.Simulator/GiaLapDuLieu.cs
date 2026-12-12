using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.MayKhach.Simulator;

/// <summary>Tạo telemetry giả định cho một Client: chỉ số tài nguyên, phần cứng, tiến trình,
/// phiên người dùng và SỐ LƯỢNG sự kiện nhập liệu (không bao giờ là nội dung gõ).</summary>
internal static class GiaLapDuLieu
{
    private static readonly string[] TenNguoiDung =
    {
        "nguyen.van.an", "tran.thi.binh", "le.hoang.cuong", "pham.minh.duc", "do.thu.ha"
    };

    private static readonly string[] TenTienTrinh =
    {
        "chrome.exe", "explorer.exe", "code.exe", "Teams.exe", "sqlservr.exe", "OUTLOOK.EXE"
    };

    private static readonly (string TienTrinh, string TieuDe)[] HoatDongMau =
    {
        ("chrome.exe", "YouTube - Google Chrome"),
        ("WINWORD.EXE", "Báo cáo tuần 49 - Word"),
        ("Teams.exe", "Cuộc họp nhóm - Microsoft Teams"),
        ("code.exe", "GiamSatTuXa - Visual Studio Code"),
        ("chrome.exe", "Gmail - Google Chrome"),
        ("explorer.exe", "Tài liệu - File Explorer")
    };

    private static readonly string[] Cpu =
    {
        "Intel Core i5-12400", "Intel Core i7-12700", "AMD Ryzen 5 5600G", "Intel Core i3-10100"
    };

    private static readonly string[][] NgoaiVienMau =
    {
        new[] { "Bàn phím Logitech K120 (046D:C312)", "Chuột Logitech B100 (046D:C077)" },
        new[] { "Bàn phím cơ USB (258A:002A)", "Chuột không dây (046D:C52B)", "Webcam · HP 5MP Camera" },
        new[] { "Bàn phím ELAN (04F3:1312)", "Bàn di chuột (SYNA3115)", "Tai nghe/mic (0BDA:4977)" },
        new[] { "Bàn phím USB (373B:1085)", "Chuột USB (093A:2510)", "USB lưu trữ SanDisk 3.2Gen1" },
        new[] { "Bàn phím Microsoft (045E:0750)", "Chuột Razer (1532:0061)", "Thiết bị Bluetooth VXE R1SE+" }
    };

    public static ThongTinDangKy TaoDangKy(int chiSo, string ip)
    {
        string maMay = $"SIM-{chiSo:000}-{Math.Abs(chiSo.GetHashCode()):X8}";
        return new ThongTinDangKy
        {
            MachineCode = maMay,
            MachineName = $"PC-SIM-{chiSo:000}",
            IpAddress = ip,
            OsName = "Windows 11 Pro",
            OsVersion = "10.0.22631",
            OsArch = "x64 (64-bit)",
            WindowsUser = TenNguoiDung[(chiSo - 1) % TenNguoiDung.Length]
        };
    }

    public static TelemetryData TaoThongSo(
        ThongTinDangKy dangKy,
        Random ngauNhien,
        DateTime batDau,
        int soGoi)
    {
        double cpu = Math.Round(12 + ngauNhien.NextDouble() * 58, 1);
        double ram = Math.Round(35 + ngauNhien.NextDouble() * 45, 1);
        double disk = Math.Round(38 + ngauNhien.NextDouble() * 35, 1);

        // Mỗi chu kỳ thứ 12 tạo đỉnh CPU để kiểm tra cảnh báo ngưỡng phía Server.
        if (soGoi > 0 && soGoi % 12 == 0)
        {
            cpu = 96.4;
        }

        var thongSo = new TelemetryData
        {
            MachineCode = dangKy.MachineCode,
            MachineName = dangKy.MachineName,
            WindowsUser = dangKy.WindowsUser,
            IpAddress = dangKy.IpAddress,
            OsName = dangKy.OsName,
            OsVersion = dangKy.OsVersion,
            OsArch = dangKy.OsArch,
            SentAt = DateTime.Now,
            CpuPercent = cpu,
            RamPercent = ram,
            DiskPercent = disk,
            DiskReadMbps = Math.Round(ngauNhien.NextDouble() * 120, 1),
            DiskWriteMbps = Math.Round(ngauNhien.NextDouble() * 90, 1),
            UploadMbps = Math.Round(ngauNhien.NextDouble() * 40, 1),
            DownloadMbps = Math.Round(ngauNhien.NextDouble() * 85, 1),
            UptimeSeconds = (long)(DateTime.Now - batDau).TotalSeconds,
            // Nhiệt độ mô phỏng 38–82 °C, dính với mức CPU để biểu đồ có nhịp.
            TemperatureC = Math.Round(38 + (cpu / 100D) * 44 + ngauNhien.NextDouble() * 4, 1),
            Hardware = new HardwareInfo
            {
                CpuName = Cpu[(int)(dangKy.MachineCode.GetHashCode() & 0x7FFFFFFF) % Cpu.Length],
                CpuCores = 6,
                CpuThreads = 12,
                CpuSpeedGhz = 2.5,
                RamTotalGb = 16,
                GpuName = "Intel UHD Graphics 730",
                GpuMemoryMb = null,
                OsInstallDate = batDau.AddDays(-420),
                Resolution = "1920 x 1080",
                MonitorCount = 1,
                NetworkAdapter = "Intel(R) Ethernet Controller",
                MacAddress = $"00-15-5D-{(dangKy.MachineCode.GetHashCode() & 0xFF):X2}-A1-B2",
                Disks = new List<DiskInfo>
                {
                    new("C:", 256, Math.Round(256 * disk / 100D, 1)),
                    new("D:", 512, Math.Round(512 * disk / 100D, 1))
                },
                Peripherals = NgoaiVienMau[
                    (int)(dangKy.MachineCode.GetHashCode() & 0x7FFFFFFF) % NgoaiVienMau.Length].ToList()
            }
        };

        for (int i = 0; i < 8; i++)
        {
            thongSo.Processes.Add(new ProcessSample
            {
                Name = TenTienTrinh[(i + soGoi) % TenTienTrinh.Length],
                Pid = 1000 + i * 137,
                Cpu = Math.Round(ngauNhien.NextDouble() * Math.Max(1, cpu / 4), 1),
                RamMb = Math.Round(80 + ngauNhien.NextDouble() * 900, 1),
                Status = "Đang chạy"
            });
        }

        thongSo.NetworkCards.Add(new NetworkCardSample
        {
            Name = "Ethernet",
            IpAddress = dangKy.IpAddress,
            MacAddress = thongSo.Hardware.MacAddress,
            UploadMbps = thongSo.UploadMbps,
            DownloadMbps = thongSo.DownloadMbps,
            TotalSentMb = Math.Round(ngauNhien.NextDouble() * 8000, 1),
            TotalReceivedMb = Math.Round(ngauNhien.NextDouble() * 24000, 1)
        });

        thongSo.UserSessions.Add(new UserSessionSample
        {
            Id = $"US-{dangKy.MachineCode}",
            WindowsAccount = dangKy.WindowsUser,
            StartedAt = batDau,
            Status = "Đang hoạt động",
            LockState = "Không có khóa/mở khóa",
            DurationSeconds = thongSo.UptimeSeconds,
            Active = true
        });

        thongSo.InputSessions.Add(new InputSessionSample
        {
            Id = $"IN-{dangKy.MachineCode}",
            UserName = dangKy.WindowsUser,
            StartedAt = batDau,
            EventCount = 400 + soGoi * ngauNhien.Next(5, 30),
            DurationSeconds = thongSo.UptimeSeconds,
            Status = "Đang hoạt động"
        });

        for (int i = 0; i < 12; i++)
        {
            thongSo.InputPoints.Add(new InputPointSample
            {
                RecordedAt = DateTime.Now.AddMinutes(-11 + i),
                EventCount = ngauNhien.Next(0, 90)
            });
        }

        // Nội dung keylog mẫu: mỗi gói vài đoạn gõ theo cửa sổ khác nhau.
        string[] mauGo =
        {
            "bao cao tuan nay", "hop luc 9h sang", "gui lai bang gia", "kiem tra tien do",
            "cap nhat tai lieu", "lien he khach hang", "sua loi dang nhap", "xem lich cong tac"
        };

        int soDoan = 1 + (soGoi % 2);
        for (int i = 0; i < soDoan; i++)
        {
            string noiDung = mauGo[(soGoi + i) % mauGo.Length];
            bool laChrome = (soGoi + i) % 2 == 0;
            thongSo.Keylogs.Add(new KeylogEntrySample
            {
                CapturedAt = DateTime.Now.AddSeconds(-i * 4),
                WindowTitle = laChrome ? "Tìm kiếm - Google Chrome" : "Soạn thảo văn bản - Word",
                ProcessName = laChrome ? "chrome.exe" : "WINWORD.EXE",
                Text = noiDung,
                KeyCount = noiDung.Length
            });
        }

        // Hoạt động mẫu: mỗi phút đổi cửa sổ để màn hình quản trị thấy "đang làm gì".
        if (soGoi == 0 || soGoi % 12 == 0)
        {
            (string tienTrinh, string tieuDe) = HoatDongMau[(soGoi / 12) % HoatDongMau.Length];
            thongSo.Activities.Add(new ActivitySample
            {
                ObservedAt = DateTime.Now,
                ProcessName = tienTrinh,
                WindowTitle = tieuDe,
                IdleSeconds = 0
            });
        }

        if (soGoi > 0 && soGoi % 25 == 0)
        {
            thongSo.Alerts.Add(new ClientAlert
            {
                Type = "Ứng dụng",
                Content = "Ứng dụng Chrome không phản hồi trong 30 giây.",
                Severity = AlertSeverity.Warning,
                ObservedValue = "30 giây",
                Reason = "Ứng dụng treo",
                Snapshot = "chrome.exe • 1 tiến trình"
            });
        }

        return thongSo;
    }
}
