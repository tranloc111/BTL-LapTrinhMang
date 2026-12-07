using Microsoft.Win32;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.MayKhach.Collectors;

/// <summary>Phần cứng, hệ điều hành, màn hình, ổ đĩa và ngoại vi. Chu kỳ 60 giây.</summary>
public sealed class HardwareInfoCollector : ITelemetryCollector
{
    public string Ten => "Phần cứng";

    public TimeSpan ChuKy => TimeSpan.FromSeconds(60);

    public Task CollectAsync(CapNhatTelemetry capNhat, CancellationToken huyBo = default)
    {
        HardwareInfo phanCung = new()
        {
            CpuName = DocCpu(),
            CpuCores = Environment.ProcessorCount,
            CpuThreads = Environment.ProcessorCount,
            CpuSpeedGhz = DocTocDoCpu(),
            RamTotalGb = DocRamGB(),
            GpuName = DocGpu(),
            OsInstallDate = DocNgayCaiDat(),
            Resolution = DocDoPhanGiai(),
            MonitorCount = System.Windows.Forms.Screen.AllScreens.Length,
            NetworkAdapter = DocCardMang(),
            MacAddress = DocMac(),
            Disks = DocDia(),
            Peripherals = DocNgoaiVien()
        };

        capNhat(data =>
        {
            data.MachineName = Environment.MachineName;
            data.WindowsUser = Environment.UserName;
            data.OsName = DocTenHeDieuHanh();
            data.OsVersion = Environment.OSVersion.Version.ToString();
            data.OsArch = Environment.Is64BitOperatingSystem ? "x64 (64-bit)" : "x86 (32-bit)";
            data.Hardware = phanCung;
        });

        return Task.CompletedTask;
    }

    private static string DocCpu()
    {
        try
        {
            using RegistryKey? khoa = Registry.LocalMachine.OpenSubKey(
                @"HARDWARE\DESCRIPTION\System\CentralProcessor\0");
            return ChuanHoa(khoa?.GetValue("ProcessorNameString"), "CPU");
        }
        catch (Exception)
        {
            return "CPU";
        }
    }

    private static double DocTocDoCpu()
    {
        try
        {
            using RegistryKey? khoa = Registry.LocalMachine.OpenSubKey(
                @"HARDWARE\DESCRIPTION\System\CentralProcessor\0");
            return Convert.ToDouble(khoa?.GetValue("~MHz") ?? 0) / 1000D;
        }
        catch (Exception)
        {
            return 0;
        }
    }

    private static double DocRamGB()
    {
        try
        {
            return new Microsoft.VisualBasic.Devices.ComputerInfo().TotalPhysicalMemory / (1024D * 1024D * 1024D);
        }
        catch (Exception)
        {
            return 0;
        }
    }

    private static string DocGpu()
    {
        try
        {
            using RegistryKey? lop = Registry.LocalMachine.OpenSubKey(
                @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}");
            if (lop is null)
            {
                return "—";
            }

            foreach (string ten in lop.GetSubKeyNames().Where(t => char.IsDigit(t[0])).Take(4))
            {
                using RegistryKey? con = lop.OpenSubKey(ten);
                string? tenGpu = con?.GetValue("DriverDesc") as string;
                if (!string.IsNullOrWhiteSpace(tenGpu))
                {
                    return tenGpu.Trim();
                }
            }
        }
        catch (Exception)
        {
        }

        return "—";
    }

    private static DateTime? DocNgayCaiDat()
    {
        try
        {
            using RegistryKey? khoa = Registry.LocalMachine.OpenSubKey(
                @"SOFTWARE\Microsoft\Windows NT\CurrentVersion");
            double ticks = Convert.ToDouble(khoa?.GetValue("InstallDate") ?? 0);
            return ticks > 0 ? new DateTime(1601, 1, 1).AddSeconds(ticks) : null;
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static string DocTenHeDieuHanh()
    {
        try
        {
            using RegistryKey? khoa = Registry.LocalMachine.OpenSubKey(
                @"SOFTWARE\Microsoft\Windows NT\CurrentVersion");
            return ChuanHoa(khoa?.GetValue("ProductName"), "Windows");
        }
        catch (Exception)
        {
            return "Windows";
        }
    }

    private static string DocDoPhanGiai()
    {
        try
        {
            var manHinh = System.Windows.Forms.Screen.PrimaryScreen;
            return manHinh is null ? "—" : $"{manHinh.Bounds.Width} x {manHinh.Bounds.Height}";
        }
        catch (Exception)
        {
            return "—";
        }
    }

    private static string DocCardMang()
    {
        try
        {
            return System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces()
                .FirstOrDefault(t => t.OperationalStatus == System.Net.NetworkInformation.OperationalStatus.Up)?.Name
                ?? "—";
        }
        catch (Exception)
        {
            return "—";
        }
    }

    private static string DocMac()
    {
        try
        {
            string? mac = System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces()
                .Where(t => t.OperationalStatus == System.Net.NetworkInformation.OperationalStatus.Up &&
                            t.GetPhysicalAddress().GetAddressBytes().Length > 0)
                .Select(t => t.GetPhysicalAddress().ToString())
                .FirstOrDefault(t => t.Length == 12);

            return mac is null
                ? string.Empty
                : string.Join("-", Enumerable.Range(0, 6).Select(i => mac.Substring(i * 2, 2)));
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }

    private static List<DiskInfo> DocDia()
    {
        try
        {
            return DriveInfo.GetDrives()
                .Where(d => d.IsReady && d.DriveType == DriveType.Fixed)
                .Select(d => new DiskInfo(
                    d.Name,
                    Math.Round(d.TotalSize / (1024D * 1024D * 1024D), 1),
                    Math.Round((d.TotalSize - d.AvailableFreeSpace) / (1024D * 1024D * 1024D), 1)))
                .Take(12)
                .ToList();
        }
        catch (Exception)
        {
            return new List<DiskInfo>();
        }
    }

    private static readonly Dictionary<string, string> NhaSanXuatVid = new(StringComparer.OrdinalIgnoreCase)
    {
        ["046D"] = "Logitech",
        ["045E"] = "Microsoft",
        ["1B1C"] = "Corsair",
        ["1532"] = "Razer",
        ["0B05"] = "ASUS",
        ["04F3"] = "ELAN",
        ["093A"] = "PixArt",
        ["0781"] = "SanDisk",
        ["0BDA"] = "Realtek",
        ["0E8D"] = "MediaTek",
        ["05E3"] = "Genesys",
        ["13D3"] = "IMC Networks",
        ["04F2"] = "Chicony",
        ["0A5C"] = "Broadcom",
        ["0A12"] = "Cambridge Silicon Radio",
        ["1B21"] = "ASMedia",
        ["0E0F"] = "VMware",
        ["0471"] = "Philips",
        ["0409"] = "NEC",
        ["2040"] = "Hauppauge",
        ["258A"] = "Meetion"
    };

    /// <summary>Mô tả chung do Windows sinh ra: không nói rõ loại/mẫu thiết bị.</summary>
    private static readonly string[] MoTaChung =
    {
        "USB Input Device", "USB Composite Device", "USB Root Hub",
        "Generic USB Hub", "Generic SuperSpeed USB Hub", "USB Mass Storage Device",
        "HID Keyboard Device", "HID-compliant mouse",
        "HID-compliant consumer control device", "HID-compliant system controller",
        "HID-compliant vendor-defined device", "HID-compliant game controller",
        "WinUsb Device", "Unknown USB Device", "Disk drive",
        "USB Audio Device", "MIDI function", "Generic PnP Monitor",
        "HID-compliant touch pad", "HID-compliant wireless radio controls",
        "I2C HID Device", "Microsoft Streaming Service Proxy",
        "Microsoft Streaming Clock Proxy", "Bluetooth LE Device"
    };

    private static List<string> DocNgoaiVien()
    {
        var ds = new List<string>();
        try
        {
            ThemUsbStor(ds);
            ThemHid(ds);
            ThemUsb(ds);
            ThemBluetooth(ds);
            ThemMtp(ds);
        }
        catch (Exception)
        {
        }

        return ds;
    }

    private static void ThemHid(List<string> ds)
    {
        using RegistryKey? lop = Registry.LocalMachine.OpenSubKey(
            @"SYSTEM\CurrentControlSet\Enum\HID");
        if (lop is null)
        {
            return;
        }

        foreach (string nhom in lop.GetSubKeyNames())
        {
            if (ds.Count >= 12)
            {
                return;
            }

            using RegistryKey? khoaNhom = lop.OpenSubKey(nhom);
            if (khoaNhom is null)
            {
                continue;
            }

            foreach (string tenInst in khoaNhom.GetSubKeyNames().Take(3))
            {
                using RegistryKey? inst = khoaNhom.OpenSubKey(tenInst);
                if (inst is null)
                {
                    continue;
                }

                string moTa = ChuanHoaMoTa(inst.GetValue("DeviceDesc"));
                string tenHienThi = ChuanHoaMoTa(inst.GetValue("FriendlyName"));
                if (tenHienThi.Length > 0 && !LaMoTaChung(tenHienThi))
                {
                    moTa = tenHienThi;
                }

                string? loai = LoaiNgoaiVien(moTa)
                    ?? LoaiDichVu(inst.GetValue("Service") as string);
                if (loai is null)
                {
                    continue;
                }

                // Giao diện "chuột/bàn phím" ẩn của bàn di chuột tích hợp (không có VID):
                // chỉ giữ lớp "Bàn di chuột" để khỏi gộp nhầm với chuột/bàn phím thật.
                bool laAnCuaBanChuot = LayMaVidPid(nhom).Length == 0
                    && (loai is "Chuột" or "Bàn phím")
                    && LaMoTaChung(moTa);
                if (!laAnCuaBanChuot)
                {
                    Them(ds, TaoTenNgoaiVien(loai, nhom, moTa), loai);
                }
            }
        }
    }

    private static void ThemUsb(List<string> ds)
    {
        using RegistryKey? lop = Registry.LocalMachine.OpenSubKey(
            @"SYSTEM\CurrentControlSet\Enum\USB");
        if (lop is null)
        {
            return;
        }

        foreach (string nhom in lop.GetSubKeyNames())
        {
            if (ds.Count >= 12)
            {
                return;
            }

            using RegistryKey? khoaNhom = lop.OpenSubKey(nhom);
            if (khoaNhom is null)
            {
                continue;
            }

            foreach (string tenInst in khoaNhom.GetSubKeyNames().Take(2))
            {
                using RegistryKey? inst = khoaNhom.OpenSubKey(tenInst);
                if (inst is null)
                {
                    continue;
                }

                string tenHienThi = ChuanHoaMoTa(inst.GetValue("FriendlyName"));
                string moTa = LaMoTaChung(tenHienThi)
                    ? ChuanHoaMoTa(inst.GetValue("DeviceDesc"))
                    : tenHienThi;

                string? loai = LoaiNgoaiVien(moTa);
                if (loai is null)
                {
                    continue;
                }

                if (string.Equals(loai, "Bluetooth adapter", StringComparison.OrdinalIgnoreCase)
                    || nhom.StartsWith("ROOT\\", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                // Thiết bị Android/VMware không phải ngoại vi của máy trạm.
                string ma = LayMaVidPid(nhom);
                if (ma.StartsWith("18D1", StringComparison.OrdinalIgnoreCase)
                    || ma.StartsWith("0E0F", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                Them(ds, TaoTenNgoaiVien(loai, nhom, moTa), loai);
            }
        }
    }

    private static void ThemUsbStor(List<string> ds)
    {
        using RegistryKey? lop = Registry.LocalMachine.OpenSubKey(
            @"SYSTEM\CurrentControlSet\Enum\USBSTOR");
        if (lop is null)
        {
            return;
        }

        foreach (string nhom in lop.GetSubKeyNames().Take(8))
        {
            string ven = GiaTriNhom(nhom, "Ven_");
            string prod = GiaTriNhom(nhom, "Prod_");

            // Ổ ảo/giả (VendorCo) không có tên hãng thật, bỏ để khỏi báo sai.
            if (ven.Equals("VendorCo", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            string ten = string.Join(
                " ",
                new[] { ven, prod }
                    .Where(t => t.Length > 0 && t != "_")
                    .Select(t => t.Replace('_', ' ').Trim()))
                .Trim();

            if (ten.Length > 0)
            {
                Them(ds, $"USB lưu trữ {ten}", "USB lưu trữ");
            }
        }
    }

    private static void ThemBluetooth(List<string> ds)
    {
        using RegistryKey? lop = Registry.LocalMachine.OpenSubKey(
            @"SYSTEM\CurrentControlSet\Enum\BTHLE");
        if (lop is null)
        {
            return;
        }

        foreach (string nhom in lop.GetSubKeyNames().Take(8))
        {
            using RegistryKey? khoaNhom = lop.OpenSubKey(nhom);
            if (khoaNhom is null)
            {
                continue;
            }

            foreach (string tenInst in khoaNhom.GetSubKeyNames().Take(2))
            {
                using RegistryKey? inst = khoaNhom.OpenSubKey(tenInst);
                string ten = ChuanHoaMoTa(inst?.GetValue("FriendlyName"));
                if (ten.Length > 0)
                {
                    Them(ds, $"Thiết bị Bluetooth {ten}", "Thiết bị Bluetooth");
                }
            }
        }
    }

    private static void ThemMtp(List<string> ds)
    {
        using RegistryKey? lop = Registry.LocalMachine.OpenSubKey(
            @"SYSTEM\CurrentControlSet\Enum\SWD\WPDBUSENUM");
        if (lop is null)
        {
            return;
        }

        foreach (string nhom in lop.GetSubKeyNames().Take(8))
        {
            using RegistryKey? khoaNhom = lop.OpenSubKey(nhom);
            if (khoaNhom is null)
            {
                continue;
            }

            foreach (string tenInst in khoaNhom.GetSubKeyNames().Take(2))
            {
                using RegistryKey? inst = khoaNhom.OpenSubKey(tenInst);
                string ten = ChuanHoaMoTa(inst?.GetValue("FriendlyName"));
                if (ten.Length > 0 && !LaMoTaChung(ten))
                {
                    Them(ds, $"Thiết bị MTP {ten}", "Thiết bị MTP");
                }
            }
        }
    }

    private static void Them(List<string> ds, string ten, string loai)
    {
        if (ten.Length == 0
            || ds.Count >= 12
            || ds.Any(t => string.Equals(t, ten, StringComparison.OrdinalIgnoreCase)))
        {
            return;
        }

        // Mỗi loại tối đa 2 mẫu (trừ USB lưu trữ vì mỗi ổ đã có trong thẻ ổ đĩa).
        int daCo = ds.Count(t => t.StartsWith(loai, StringComparison.OrdinalIgnoreCase));
        int gioiHan = loai == "USB lưu trữ" ? 1 : 2;
        if (daCo >= gioiHan)
        {
            return;
        }

        ds.Add(ten);
    }

    private static string TaoTenNgoaiVien(string loai, string nhom, string moTa)
    {
        if (!LaMoTaChung(moTa) && !string.Equals(moTa, loai, StringComparison.OrdinalIgnoreCase))
        {
            return $"{loai} · {moTa}";
        }

        string ma = LayMaVidPid(nhom);
        string? nha = LayNhaSanXuat(ma);
        if (ma.Length > 0)
        {
            return nha is null
                ? $"{loai} ({ma})"
                : $"{loai} {nha} ({ma})";
        }

        return loai;
    }

    private static string LayMaVidPid(string nhom)
    {
        int viTriVid = nhom.IndexOf("VID_", StringComparison.OrdinalIgnoreCase);
        if (viTriVid < 0)
        {
            return string.Empty;
        }

        int viTriPid = nhom.IndexOf("PID_", viTriVid, StringComparison.OrdinalIgnoreCase);
        if (viTriPid < 0)
        {
            return string.Empty;
        }

        string vid = nhom[(viTriVid + 4)..].Split('&')[0];
        int ketThuc = nhom.IndexOf('&', viTriPid + 4);
        string pid = ketThuc > viTriPid
            ? nhom[(viTriPid + 4)..ketThuc]
            : nhom[(viTriPid + 4)..];
        return $"{vid}:{pid}".ToUpperInvariant();
    }

    private static string? LayNhaSanXuat(string maVidPid)
    {
        int viTri = maVidPid.IndexOf(':');
        return viTri > 0 && NhaSanXuatVid.TryGetValue(maVidPid[..viTri], out string? ten)
            ? ten
            : null;
    }

    private static string GiaTriNhom(string nhom, string tienTo)
    {
        foreach (string phan in nhom.Split('&'))
        {
            if (phan.StartsWith(tienTo, StringComparison.OrdinalIgnoreCase))
            {
                return phan[tienTo.Length..];
            }
        }

        return string.Empty;
    }

    private static string? LoaiNgoaiVien(string moTa)
    {
        if (moTa.Length == 0)
        {
            return null;
        }

        if (moTa.Contains("keyboard", StringComparison.OrdinalIgnoreCase)
            || moTa.Contains("bàn phím", StringComparison.OrdinalIgnoreCase))
        {
            return "Bàn phím";
        }

        if (moTa.Contains("touch pad", StringComparison.OrdinalIgnoreCase)
            || moTa.Contains("touchpad", StringComparison.OrdinalIgnoreCase)
            || moTa.Contains("trackpad", StringComparison.OrdinalIgnoreCase))
        {
            return "Bàn di chuột";
        }

        if (moTa.Contains("mouse", StringComparison.OrdinalIgnoreCase)
            || moTa.Contains("chuột", StringComparison.OrdinalIgnoreCase)
            || moTa.Contains("pointing device", StringComparison.OrdinalIgnoreCase))
        {
            return "Chuột";
        }

        if (moTa.Contains("game controller", StringComparison.OrdinalIgnoreCase)
            || moTa.Contains("joystick", StringComparison.OrdinalIgnoreCase)
            || moTa.Contains("xinput", StringComparison.OrdinalIgnoreCase))
        {
            return "Tay chơi game";
        }

        if (moTa.Contains("camera", StringComparison.OrdinalIgnoreCase)
            || moTa.Contains("webcam", StringComparison.OrdinalIgnoreCase)
            || moTa.Contains("imaging", StringComparison.OrdinalIgnoreCase))
        {
            return "Webcam";
        }

        if (moTa.Contains("headset", StringComparison.OrdinalIgnoreCase)
            || moTa.Contains("earphone", StringComparison.OrdinalIgnoreCase)
            || moTa.Contains("headphone", StringComparison.OrdinalIgnoreCase)
            || moTa.Contains("microphone", StringComparison.OrdinalIgnoreCase)
            || moTa.Contains("audio device", StringComparison.OrdinalIgnoreCase))
        {
            return "Tai nghe/mic";
        }

        if (moTa.Contains("mass storage", StringComparison.OrdinalIgnoreCase)
            || moTa.Contains("disk drive", StringComparison.OrdinalIgnoreCase)
            || moTa.Contains("flash", StringComparison.OrdinalIgnoreCase))
        {
            return "USB lưu trữ";
        }

        if (moTa.Contains("printer", StringComparison.OrdinalIgnoreCase))
        {
            return "Máy in";
        }

        if (moTa.Contains("scanner", StringComparison.OrdinalIgnoreCase))
        {
            return "Máy quét";
        }

        if (moTa.Contains("ethernet", StringComparison.OrdinalIgnoreCase)
            || moTa.Contains("gbe", StringComparison.OrdinalIgnoreCase)
            || moTa.Contains("network adapter", StringComparison.OrdinalIgnoreCase))
        {
            return "Card mạng USB";
        }

        if (moTa.Contains("bluetooth", StringComparison.OrdinalIgnoreCase)
            && !moTa.Contains("adapter", StringComparison.OrdinalIgnoreCase))
        {
            return "Thiết bị Bluetooth";
        }

        return null;
    }

    private static string? LoaiDichVu(string? dichVu)
    {
        if (string.IsNullOrWhiteSpace(dichVu))
        {
            return null;
        }

        return dichVu.Equals("kbdhid", StringComparison.OrdinalIgnoreCase)
            ? "Bàn phím"
            : dichVu.Equals("mouhid", StringComparison.OrdinalIgnoreCase)
                ? "Chuột"
                : null;
    }

    private static bool LaMoTaChung(string? moTa)
    {
        if (string.IsNullOrWhiteSpace(moTa))
        {
            return true;
        }

        return MoTaChung.Any(t => string.Equals(t, moTa, StringComparison.OrdinalIgnoreCase));
    }

    private static string ChuanHoaMoTa(object? giaTri)
    {
        string chuoi = Convert.ToString(giaTri)?.Trim() ?? string.Empty;
        int viTri = chuoi.LastIndexOf(';');
        chuoi = viTri >= 0 ? chuoi[(viTri + 1)..] : chuoi;
        return chuoi.Trim();
    }

    private static string ChuanHoa(object? giaTri, string macDinh)
    {
        string chuoi = Convert.ToString(giaTri)?.Trim() ?? string.Empty;
        int viTri = chuoi.LastIndexOf(';');
        return viTri >= 0 ? chuoi[(viTri + 1)..] : (chuoi.Length > 0 ? chuoi : macDinh);
    }
}
