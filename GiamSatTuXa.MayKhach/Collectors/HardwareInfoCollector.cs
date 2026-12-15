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
        // Chỉ liệt kê thiết bị HIỆN DIỆN qua SetupAPI (DIGCF_PRESENT).
        // Cách cũ quét registry Enum\HID|USB|USBSTOR|BTHLE nên báo cả thiết bị
        // đã rút (ghost) như tay Xbox, USB SanDisk, chuột cũ...
        try
        {
            var ungVien = new List<(string Ten, string InstanceId, string Service)>();
            foreach (Guid lop in new[]
            {
                new Guid("{4D36E96B-E325-11CE-BFC1-08002BE10318}"), // Keyboard
                new Guid("{4D36E96F-E325-11CE-BFC1-08002BE10318}"), // Mouse
                new Guid("{745A17A0-74D3-11D0-B6FE-00A0C90F57DA}"), // HIDClass
                new Guid("{36FC9E60-C465-11CF-8056-444553540000}"), // USB
                new Guid("{F1C49D6B-E4A7-4B45-B84C-2B5E2F83B5A5}"), // USBDevice
                new Guid("{4D36E967-E325-11CE-BFC1-08002BE10318}"), // DiskDrive
                new Guid("{E0CBF06C-CD8B-4647-BB8A-263B43F0F974}"), // Bluetooth
                new Guid("{62F9C741-B88A-46F4-9C00-C16F09CDD5D4}"), // Camera
                new Guid("{4D36E9CE-E325-11CE-BFC1-08002BE10318}"), // Media
                new Guid("{4D36E972-E325-11CE-BFC1-08002BE10318}"), // Net (card mạng USB)
            })
            {
                DocThietBiLop(ungVien, lop);
            }

            return ChonNgoaiVien(ungVien);
        }
        catch (Exception)
        {
            return new List<string>();
        }
    }

    private static void DocThietBiLop(List<(string Ten, string InstanceId, string Service)> ds, Guid lop)
    {
        IntPtr danhSach = SetupDiGetClassDevs(ref lop, null, IntPtr.Zero, DIGCF_PRESENT);
        if (danhSach == INVALID_HANDLE_VALUE)
        {
            return;
        }

        try
        {
            var duLieu = new SP_DEVINFO_DATA();
            uint i = 0;
            while (true)
            {
                // SetupDiEnumDeviceInfo ghi đè toàn bộ struct: phải đặt lại cbSize mỗi vòng.
                duLieu.cbSize = (uint)System.Runtime.InteropServices.Marshal.SizeOf<SP_DEVINFO_DATA>();
                if (!SetupDiEnumDeviceInfo(danhSach, i++, ref duLieu))
                {
                    break;
                }

                string ten = DocThuocTinh(danhSach, ref duLieu, SPDRP_FRIENDLYNAME, SPDRP_DEVICEDESC);
                string instanceId = DocChuoiThuocTinh((IntPtr h, ref SP_DEVINFO_DATA d, System.Text.StringBuilder b, int n, ref int r) => SetupDiGetDeviceInstanceId(h, ref d, b, n, ref r), danhSach, ref duLieu);
                string service = DocChuoiThuocTinh((IntPtr h, ref SP_DEVINFO_DATA d, System.Text.StringBuilder b, int n, ref int r) => SetupDiGetDeviceRegistryProperty(h, ref d, SPDRP_SERVICE, 0, b, n, ref r), danhSach, ref duLieu);
                // Bluetooth LE (chuột VXE...): InstanceId không chứa VID, lấy từ HardwareId.
                if (!instanceId.Contains("VID_", StringComparison.OrdinalIgnoreCase))
                {
                    string hw = DocChuoiThuocTinh((IntPtr h, ref SP_DEVINFO_DATA d, System.Text.StringBuilder b, int n, ref int r) => SetupDiGetDeviceRegistryProperty(h, ref d, SPDRP_HARDWAREID, 0, b, n, ref r), danhSach, ref duLieu);
                    int viTri = hw.IndexOf("VID_", StringComparison.OrdinalIgnoreCase);
                    if (viTri >= 0 && LayMaVidPid(hw[viTri..]).Length > 0)
                    {
                        instanceId += "&" + hw[viTri..].Split('\0')[0];
                    }
                }

                if (ten.Length > 0 && instanceId.Length > 0)
                {
                    ds.Add((ten, instanceId, service));
                }

                if (ds.Count >= 200)
                {
                    return;
                }
            }
        }
        finally
        {
            SetupDiDestroyDeviceInfoList(danhSach);
        }
    }

    private static string DocThuocTinh(IntPtr danhSach, ref SP_DEVINFO_DATA duLieu, uint thuocTinh, uint duPhong)
    {
        string ten = DocChuoiThuocTinh((IntPtr h, ref SP_DEVINFO_DATA d, System.Text.StringBuilder b, int n, ref int r) => SetupDiGetDeviceRegistryProperty(h, ref d, thuocTinh, 0, b, n, ref r), danhSach, ref duLieu);
        return ten.Length > 0 ? ten : DocChuoiThuocTinh((IntPtr h, ref SP_DEVINFO_DATA d, System.Text.StringBuilder b, int n, ref int r) => SetupDiGetDeviceRegistryProperty(h, ref d, duPhong, 0, b, n, ref r), danhSach, ref duLieu);
    }

    private delegate bool HamDocThuocTinh(IntPtr handle, ref SP_DEVINFO_DATA duLieu, System.Text.StringBuilder boDem, int kichThuoc, ref int kichThuocCanThiet);

    private static string DocChuoiThuocTinh(HamDocThuocTinh ham, IntPtr danhSach, ref SP_DEVINFO_DATA duLieu)
    {
        var boDem = new System.Text.StringBuilder(512);
        int canThiet = 0;
        if (ham(danhSach, ref duLieu, boDem, boDem.Capacity * 2, ref canThiet))
        {
            return boDem.ToString().Trim();
        }

        return string.Empty;
    }

    private const uint DIGCF_PRESENT = 0x00000002;
    private const uint DIGCF_PROFILE = 0x00000010;
    private const uint SPDRP_DEVICEDESC = 0x00000000;
    private const uint SPDRP_HARDWAREID = 0x00000001;
    private const uint SPDRP_SERVICE = 0x00000004;
    private const uint SPDRP_FRIENDLYNAME = 0x0000000C;
    private static readonly IntPtr INVALID_HANDLE_VALUE = new(-1);

    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
    private struct SP_DEVINFO_DATA
    {
        public uint cbSize;
        public Guid ClassGuid;
        public uint DevInst;
        public IntPtr Reserved;
    }

    [System.Runtime.InteropServices.DllImport("setupapi.dll", CharSet = System.Runtime.InteropServices.CharSet.Auto)]
    private static extern IntPtr SetupDiGetClassDevs(ref Guid classGuid, string? enumerator, IntPtr hwndParent, uint flags);

    [System.Runtime.InteropServices.DllImport("setupapi.dll", CharSet = System.Runtime.InteropServices.CharSet.Auto)]
    private static extern bool SetupDiEnumDeviceInfo(IntPtr deviceInfoSet, uint memberIndex, ref SP_DEVINFO_DATA deviceInfoData);

    [System.Runtime.InteropServices.DllImport("setupapi.dll", CharSet = System.Runtime.InteropServices.CharSet.Auto)]
    private static extern bool SetupDiDestroyDeviceInfoList(IntPtr deviceInfoSet);

    [System.Runtime.InteropServices.DllImport("setupapi.dll", CharSet = System.Runtime.InteropServices.CharSet.Auto, EntryPoint = "SetupDiGetDeviceInstanceId")]
    private static extern bool SetupDiGetDeviceInstanceId(IntPtr deviceInfoSet, ref SP_DEVINFO_DATA deviceInfoData, System.Text.StringBuilder deviceInstanceId, int deviceInstanceIdSize, ref int requiredSize);

    [System.Runtime.InteropServices.DllImport("setupapi.dll", CharSet = System.Runtime.InteropServices.CharSet.Auto)]
    private static extern bool SetupDiGetDeviceRegistryProperty(IntPtr deviceInfoSet, ref SP_DEVINFO_DATA deviceInfoData, uint property, uint propertyType, System.Text.StringBuilder propertyBuffer, int propertyBufferSize, ref int requiredSize);


    /// <summary>Định dạng tên hiển thị: giữ mô tả riêng, mô tả chung thì gắn VID:PID + hãng.</summary>
    internal static string TaoTenHienThi(string loai, string maVidPid, string moTa)
    {
        if (!LaMoTaChung(moTa) && !string.Equals(moTa, loai, StringComparison.OrdinalIgnoreCase))
        {
            return $"{loai} · {moTa}";
        }

        string? nha = LayNhaSanXuat(maVidPid);
        if (maVidPid.Length > 0)
        {
            return nha is null ? $"{loai} ({maVidPid})" : $"{loai} {nha} ({maVidPid})";
        }

        return loai;
    }

    /// <summary>
    /// Chọn ngoại vi từ danh sách thiết bị HIỆN DIỆN (đang cắm). Ghost device
    /// (đã từng cắm, còn lưu trong registry) không bao giờ vào danh sách này.
    /// </summary>
    internal static List<string> ChonNgoaiVien(
        IEnumerable<(string Ten, string InstanceId, string Service)> thietBiHienDien)
    {
        var ds = new List<string>();
        foreach (var (ten, instanceId, service) in thietBiHienDien)
        {
            string moTa = ChuanHoaMoTa(ten);
            string ma = LayMaVidPid(instanceId);
            if (ma.StartsWith("18D1", StringComparison.OrdinalIgnoreCase)
                || ma.StartsWith("0E0F", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            string? loai = LoaiNgoaiVien(moTa) ?? LoaiDichVu(service);
            if (loai is null && instanceId.StartsWith("BTHLE\\", StringComparison.OrdinalIgnoreCase))
            {
                loai = "Thiết bị Bluetooth";
            }
            if (loai is null)
            {
                continue;
            }

            // Ngăn xếp Bluetooth của Microsoft (enumerator, PAN...) và thiết bị ảo
            // ROOT không phải ngoại vi dùng thật.
            if (string.Equals(loai, "Bluetooth adapter", StringComparison.OrdinalIgnoreCase)
                || instanceId.StartsWith("ROOT\\", StringComparison.OrdinalIgnoreCase)
                || instanceId.StartsWith("BTH\\MS_", StringComparison.OrdinalIgnoreCase)
                || instanceId.StartsWith("BTHLEDEVICE\\", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            bool laAnCuaBanChuot = ma.Length == 0
                && (loai is "Chuột" or "Bàn phím")
                && LaMoTaChung(moTa);
            if (!laAnCuaBanChuot)
            {
                string tenHienThi = loai == "Thiết bị Bluetooth" ? $"Thiết bị Bluetooth {moTa}" : TaoTenHienThi(loai, ma, moTa);
                Them(ds, tenHienThi, loai);
            }
        }

        return ds;
    }

    private static void Them(List<string> ds, string ten, string loai)
    {
        if (ten.Length == 0
            || ds.Count >= 12
            || ds.Any(t => string.Equals(t, ten, StringComparison.OrdinalIgnoreCase)))
        {
            return;
        }

        // Tên Bluetooth chung chung (GATT) bị thay bằng tên thiết bị thật khi gặp.
        if (loai == "Thiết bị Bluetooth" && !ten.Contains("GATT", StringComparison.OrdinalIgnoreCase))
        {
            int viTriGatt = ds.FindIndex(t => t.StartsWith(loai, StringComparison.OrdinalIgnoreCase)
                && t.Contains("GATT", StringComparison.OrdinalIgnoreCase));
            if (viTriGatt >= 0)
            {
                ds[viTriGatt] = ten;
                return;
            }
        }

        // Mỗi loại tối đa 2 mẫu (trừ USB lưu trữ vì mỗi ổ đã có trong thẻ ổ đĩa).
        int daCo = ds.Count(t => t.StartsWith(loai, StringComparison.OrdinalIgnoreCase));
        int gioiHan = loai == "USB lưu trữ" ? 1 : 2;
        if (daCo >= gioiHan)
        {
            // Thiết bị Bluetooth có tên riêng (vd "VXE R1SE+") đáng giá hơn tên
            // chung chung của lớp HID ("Bluetooth Low Energy GATT...") đã thêm trước.
            if (loai == "Thiết bị Bluetooth")
            {
                int viTri = ds.FindIndex(t => t.StartsWith(loai, StringComparison.OrdinalIgnoreCase)
                    && t.Contains("GATT", StringComparison.OrdinalIgnoreCase));
                if (viTri >= 0)
                {
                    ds[viTri] = ten;
                }
            }
            return;
        }

        ds.Add(ten);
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
