namespace GiamSatTuXa.DungChung.MoHinh;

/// <summary>Tên loại thông điệp trên cổng dữ liệu.</summary>
public static class LoaiThongDiep
{
    public const string GhepNoi = "ghep-noi";
    public const string GhepNoiTrangThai = "ghep-noi-trang-thai";
    public const string ThongSo = "thong-so";
    public const string PhanHoi = "phan-hoi";
    public const string LenhDieuKhien = "lenh-dieu-khien";
    public const string ManHinh = "man-hinh";

    /// <summary>Bắt tay của Quản trị khi mở phiên xem màn hình (cổng xem).</summary>
    public const string XemManHinh = "xem-man-hinh";

    /// <summary>Bắt tay của Quản trị đăng ký nhận sự kiện dữ liệu trực tiếp (cổng xem).</summary>
    public const string TheoDoiDuLieu = "theo-doi-du-lieu";

    /// <summary>Server đẩy sự kiện "vừa ghi xong telemetry" cho các phiên theo dõi trực tiếp.</summary>
    public const string CapNhatDuLieu = "cap-nhat-du-lieu";
}

/// <summary>Thông tin nhận dạng Client gửi khi xin ghép nối.</summary>
public sealed class ThongTinDangKy
{
    public string MachineCode { get; set; } = string.Empty;

    public string MachineName { get; set; } = string.Empty;

    public string IpAddress { get; set; } = string.Empty;

    public string OsName { get; set; } = "Windows";

    public string OsVersion { get; set; } = string.Empty;

    public string OsArch { get; set; } = "x64 (64-bit)";

    public string WindowsUser { get; set; } = string.Empty;
}

/// <summary>
/// Phong bì JSON dùng chung cho cả hai cổng. Cổng dữ liệu gửi phong bì này;
/// cổng màn hình dùng nó cho gói bắt tay đầu tiên rồi gửi các khung JPEG.
/// </summary>
public sealed class ThongDiep
{
    public string Loai { get; set; } = string.Empty;

    public string? MaYeuCau { get; set; }

    public string? Token { get; set; }

    public string? DeviceCode { get; set; }

    public bool ThanhCong { get; set; }

    public string ThongBao { get; set; } = string.Empty;

    public string? TrangThai { get; set; }

    /// <summary>Chu kỳ gửi do Server áp xuống; 0 = Client giữ nguyên cấu hình hiện tại.</summary>
    public int ChuKyGuiGiay { get; set; }

    public double NguongCpu { get; set; } = 90;

    public double NguongRam { get; set; } = 92;

    public double NguongDisk { get; set; } = 95;

    public ThongTinDangKy? DangKy { get; set; }

    public TelemetryData? ThongSo { get; set; }

    public LenhDieuKhienTin? Lenh { get; set; }

    public string? DoPhanGiai { get; set; }

    public string? NguoiDung { get; set; }

    /// <summary>h264-annexb hoặc jpeg; bỏ trống để tương thích Client JPEG cũ.</summary>
    public string? CodecManHinh { get; set; }

    public int ChieuRongKhung { get; set; }

    public int ChieuCaoKhung { get; set; }

    public int KhungHinhGiay { get; set; }
}
