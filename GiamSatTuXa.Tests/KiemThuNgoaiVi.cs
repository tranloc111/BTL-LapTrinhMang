using GiamSatTuXa.DungChung.MoHinh;
using GiamSatTuXa.MayKhach.Collectors;

namespace GiamSatTuXa.Tests;

internal static class KiemThuNgoaiVi
{
    private static void That(bool dung, string thongBao)
    {
        if (!dung) throw new InvalidOperationException(thongBao);
    }

    /// <summary>
    /// Regression: danh sách ngoại vi từng chứa thiết bị đã rút (ghost) vì quét
    /// registry Enum — gồm cả tay chơi Xbox (045E:028E) không còn dùng.
    /// Nguồn mới chỉ chứa thiết bị đang cắm (present).
    /// </summary>
    public static void ChonNgoaiVien()
    {
        var hienDien = new List<(string, string, string)>
        {
            // Đang cắm thật trên máy kiểm chứng.
            ("HID Keyboard Device", @"HID\VID_258A&PID_002A&MI_00\9&9F1ADE3&0&0000", "kbdhid"),
            ("HID-compliant mouse", @"HID\VID_258A&PID_002A&MI_01&COL05\9&1D21CA21&0&0004", "mouhid"),
            ("Realtek USB GbE Family Controller", @"USB\VID_0BDA&PID_8153\001000001", ""),
            ("Bluetooth Low Energy GATT compliant HID device", @"HID\{00001812-0000-1000-8000-00805F9B34FB}_DEV_VID&0225A7_PID&FA6C_REV&0300_E82A788BC043&COL02\B&17F0B182&0&0001", ""),
            ("VXE R1SE+", @"BTHLE\DEV_E82A788BC043\9&373951CC&0&E82A788BC043", ""),
            // Ngăn xếp Bluetooth nội bộ của Microsoft: không phải ngoại vi dùng.
            ("Bluetooth Device (Personal Area Network)", @"BTH\MS_BTHPAN\8&24DC6CB6&0&2", ""),
            ("Microsoft Bluetooth Enumerator", @"BTH\MS_BTHBRB\8&24DC6CB6&0&1", ""),
            ("Bluetooth LE Generic Attribute Service", @"BTHLEDEVICE\{0000180F-0000-1000-8000-00805F9B34FB}_DEV_VID&0225A7_PID&FA6C_REV&0300_E82A788BC043\A&1113D3DD&0&0014", ""),
            ("HID-compliant touch pad", @"HID\SYNA3115&COL02\4&19ACB3D3&0&0001", ""),
            // Lớp chuột/bàn phím ẩn của touchpad tích hợp: phải bị loại.
            ("HID-compliant mouse", @"HID\SYNA3115&COL01\4&19ACB3D3&0&0000", "mouhid"),
            ("Standard 101/102-Key or Microsoft Natural PS/2 Keyboard for HP Hotkey Support", @"ACPI\HPQ8002\4&304439DD&0", "i8042prt"),
            // Thiết bị ảo trong máy (không phải ngoại vi thật): phải bị loại.
            ("Feizhi Pointing Device", @"ROOT\FEIZHI_VIRTUAL_MOUSE\0000", ""),
        };

        List<string> ds = HardwareInfoCollector.ChonNgoaiVien(hienDien);

        That(ds.Any(t => t.Contains("Meetion")), $"Thiếu bàn phím Meetion đang cắm: {string.Join("; ", ds)}");
        That(ds.Any(t => t.Contains("Realtek")), $"Thiếu card mạng USB Realtek đang cắm: {string.Join("; ", ds)}");
        That(ds.Any(t => t.Contains("VXE R1SE+")), $"Thiếu chuột Bluetooth VXE đang cắm: {string.Join("; ", ds)}");
        That(!ds.Any(t => t.Contains("Personal Area Network") || t.Contains("Microsoft Bluetooth Enumerator") || t.Contains("Generic Attribute Service")), $"Lọt driver Bluetooth nội bộ: {string.Join("; ", ds)}");
        That(!ds.Any(t => t.Contains("GATT compliant HID")), $"Còn tên GATT chung chung thay VXE: {string.Join("; ", ds)}");
        That(ds.Any(t => t.Contains("Bàn di chuột")), $"Thiếu bàn di chuột tích hợp: {string.Join("; ", ds)}");
        That(!ds.Any(t => t.Contains("045E") || t.Contains("Microsoft (045E")), "Còn tay chơi Xbox (ghost) trong danh sách.");
        That(!ds.Any(t => t.Contains("Feizhi")), "Thiết bị ảo ROOT lọt vào danh sách.");
        That(!ds.Any(t => t.StartsWith("Chuột ·", StringComparison.Ordinal) && t.Contains("SYNA3115")),
            "Lớp chuột ẩn của touchpad lọt vào danh sách.");
        That(ds.Count(t => t.StartsWith("Bàn phím")) <= 2, "Quá nhiều bàn phím (kể cả lớp ẩn).");
        That(ds.Count(t => t.StartsWith("Chuột")) <= 2, "Quá nhiều chuột (kể cả lớp ẩn của touchpad).");
    }

    /// <summary>Tích hợp: collector thật trên máy chạy test không được báo thiết bị đã rút.</summary>
    public static void CollectorKhongBaoThietBiDaRut()
    {
        var collector = new HardwareInfoCollector();
        TelemetryData? duLieu = null;
        collector.CollectAsync(d =>
        {
            duLieu = new TelemetryData();
            d(duLieu);
        }).GetAwaiter().GetResult();

        That(duLieu?.Hardware is not null, "Collector không tạo dữ liệu phần cứng.");
        List<string> ds = duLieu!.Hardware!.Peripherals;
        That(!ds.Any(t => t.Contains("045E:028E")), $"Còn tay chơi Xbox đã rút: {string.Join("; ", ds)}");
        That(!ds.Any(t => t.Contains("SanDisk")), $"Còn USB SanDisk đã rút: {string.Join("; ", ds)}");
        That(!ds.Any(t => t.Contains("093A:2510")), $"Còn chuột PixArt đã rút: {string.Join("; ", ds)}");
    }
}
