namespace GiamSatTuXa.QuanTri.Services;

/// <summary>Trạng thái vòng đời của một tài khoản quản trị.</summary>
public enum TrangThaiTaiKhoan
{
    DangHoatDong,
    TamKhoa,
    NgungHoatDong
}

/// <summary>
/// Tài khoản đăng nhập hệ thống. Mật khẩu không nằm trong model để tránh lộ khi bind lên lưới;
/// việc kiểm tra mật khẩu do IDichVuNguoiDung đảm nhiệm.
/// </summary>
public sealed record TaiKhoanNguoiDung(
    string TenDangNhap,
    string HoTen,
    VaiTro VaiTro,
    DateTime NgayTao,
    DateTime? DangNhapGanNhat,
    TrangThaiTaiKhoan TrangThai,
    bool BatBuocDoiMatKhau)
{
    public bool DangHoatDong => TrangThai == TrangThaiTaiKhoan.DangHoatDong;
}

/// <summary>Nhóm cấu hình máy chủ (kết nối và trạng thái dịch vụ).</summary>
public sealed record CauHinhMayChu(string DiaChiIp, int Cong, bool DangChay);

/// <summary>Nhóm cấu hình thu thập dữ liệu và lưu trữ.</summary>
public sealed record CauHinhThuThap(
    int ChuKyGuiGiay,
    int ChuKyDashboardGiay,
    bool ThuCpu,
    bool ThuRam,
    bool ThuDisk,
    bool ThuMang,
    int SoNgayLuuTru);

/// <summary>Ngưỡng cảnh báo và thời gian xác định thiết bị Offline.</summary>
public sealed record CauHinhCanhBao(
    double NguongCpu,
    double NguongRam,
    double NguongDisk,
    int PhutXacDinhOffline);

/// <summary>Nhóm cấu hình bảo mật và kiểm soát truy cập.</summary>
public sealed record CauHinhBaoMat(
    bool BatBuocXacThuc,
    bool PhanQuyenTheoVaiTro,
    bool GhiNhatKyTruyCap,
    int SoLanSaiToiDa,
    int PhutKhoa);

/// <summary>Nhóm cấu hình quyền riêng tư và chính sách thông báo thu hồi.</summary>
public sealed record CauHinhQuyenRiengTu(
    int NgayLuuTaiNguyen,
    int NgayLuuNhatKy,
    int NgayLuuNhapLieu,
    int NgayLuuPhienManHinh,
    bool ThongBaoKhiThuHoi,
    string KenhThongBao);

/// <summary>Ảnh chụp toàn bộ cấu hình hệ thống tại một thời điểm.</summary>
public sealed record CauHinhHeThong(
    CauHinhMayChu MayChu,
    CauHinhThuThap ThuThap,
    CauHinhCanhBao CanhBao,
    CauHinhBaoMat BaoMat,
    CauHinhQuyenRiengTu QuyenRiengTu,
    DateTime CapNhatLuc,
    string NguoiCapNhat)
{
    public static CauHinhHeThong MacDinh() => new(
        new CauHinhMayChu("10.20.1.5", 8443, true),
        new CauHinhThuThap(30, 5, true, true, true, true, 90),
        new CauHinhCanhBao(90, 92, 95, 3),
        new CauHinhBaoMat(true, true, true, 5, 1),
        new CauHinhQuyenRiengTu(90, 365, 30, 30, true, "Thông báo trong ứng dụng + email quản trị"),
        DateTime.Now,
        "system");
}
