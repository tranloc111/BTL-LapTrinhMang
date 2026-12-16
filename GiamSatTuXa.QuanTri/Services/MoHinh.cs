namespace GiamSatTuXa.QuanTri.Services;

public enum VaiTro
{
    Admin,
    Operator
}

public enum TrangThaiThietBi
{
    Online,
    Offline,
    CanhBao
}

public enum MucDoCanhBao
{
    ThongTin,
    CanhBao,
    NghiemTrong
}

public sealed class PhienNguoiDung
{
    public required string TenDangNhap { get; init; }

    public required string TenHienThi { get; init; }

    public required VaiTro VaiTro { get; init; }

    public DateTime ThoiDiemDangNhap { get; init; } = DateTime.Now;

    /// <summary>Được đặt khi tài khoản còn dùng mật khẩu tạm và phải đổi ở lần đăng nhập đầu.</summary>
    public bool BatBuocDoiMatKhau { get; init; }
}

public sealed record ThietBi(
    string Ma,
    string Ten,
    string DiaChiIp,
    string HeDieuHanh,
    TrangThaiThietBi TrangThai,
    double Cpu,
    double Ram,
    double Disk,
    double Mang);

public sealed record CanhBao(
    string Ma,
    string MaThietBi,
    string NoiDung,
    MucDoCanhBao MucDo,
    DateTime ThoiGian,
    bool DaXuLy,
    string Nguon = "Client",
    string Loai = "Khác",
    string GiaTriGhiNhan = "—",
    string LyDo = "",
    string ThongSoTaiThoiDiem = "",
    IReadOnlyList<string>? LichSuLienQuan = null,
    string TrangThaiXuLy = "Chưa xử lý",
    DateTime? ThoiDiemXuLy = null,
    string? NguoiXuLy = null);

public sealed record ChiSoTaiNguyen(DateTime ThoiGian, double Cpu, double Ram, double Disk, double Mang);

public sealed record DiemOnlineOffline(DateTime ThoiGian, int Online, int Offline);

public sealed record ThongKeTongQuan(int TongThietBi, int Online, int Offline, int CoCanhBao, int PhienGiamSat);

public sealed record BangDuLieu(IReadOnlyList<string> Cot, IReadOnlyList<string[]> Dong)
{
    public static readonly BangDuLieu Rong = new(Array.Empty<string>(), Array.Empty<string[]>());
}

public static class MoTa
{
    public static string TenVaiTro(VaiTro vaiTro) =>
        vaiTro == VaiTro.Admin ? "Quản trị viên" : "Điều hành viên";

    public static string TenTrangThai(TrangThaiThietBi trangThai) => trangThai switch
    {
        TrangThaiThietBi.Online => "Online",
        TrangThaiThietBi.Offline => "Offline",
        _ => "Cảnh báo"
    };

    public static string TenMucDo(MucDoCanhBao mucDo) => mucDo switch
    {
        MucDoCanhBao.ThongTin => "Thông tin",
        MucDoCanhBao.CanhBao => "Cảnh báo",
        _ => "Nghiêm trọng"
    };

    public static string TenTrangThaiGhepNoi(TrangThaiGhepNoi trangThai) => trangThai switch
    {
        TrangThaiGhepNoi.ChoDuyet => "Chờ duyệt",
        TrangThaiGhepNoi.DaDuyet => "Đã ghép nối",
        TrangThaiGhepNoi.TuChoi => "Đã từ chối",
        _ => "Đã thu hồi"
    };

    public static string TenTrangThaiPhien(TrangThaiPhienManHinh trangThai) => trangThai switch
    {
        TrangThaiPhienManHinh.DangChiaSe => "Đang chia sẻ",
        _ => "Đã kết thúc"
    };

    public static string TenMucNhatKy(MucNhatKy muc) => muc switch
    {
        MucNhatKy.ThongTin => "INFO",
        MucNhatKy.CanhBao => "WARN",
        _ => "ERROR"
    };

    public static string TenNhomNhatKy(NhomNhatKy nhom) => nhom switch
    {
        NhomNhatKy.DangNhapDangXuat => "Đăng nhập / đăng xuất",
        NhomNhatKy.KetNoiClient => "Kết nối / ngắt kết nối Client",
        NhomNhatKy.GhepNoiThietBi => "Ghép nối thiết bị",
        NhomNhatKy.ThayDoiCauHinh => "Thay đổi cấu hình",
        NhomNhatKy.ThaoTacQuanTri => "Thao tác quản trị viên",
        NhomNhatKy.CanhBaoServer => "Cảnh báo Server",
        NhomNhatKy.PhienChiaSeManHinh => "Phiên chia sẻ màn hình",
        NhomNhatKy.ThongKeNhapLieu => "Thống kê hoạt động nhập liệu",
        _ => "Khác"
    };

    public static string TenTrangThaiTaiKhoan(TrangThaiTaiKhoan trangThai) => trangThai switch
    {
        TrangThaiTaiKhoan.DangHoatDong => "Đang hoạt động",
        TrangThaiTaiKhoan.TamKhoa => "Tạm khoá",
        _ => "Ngừng hoạt động"
    };
}

public enum TrangThaiGhepNoi
{
    ChoDuyet,
    DaDuyet,
    TuChoi,
    DaThuHoi
}

public enum MucNhatKy
{
    ThongTin,
    CanhBao,
    Loi
}

/// <summary>Kết quả chuẩn cho các thao tác ghi dữ liệu của tầng Service.</summary>
public sealed record KetQuaThaoTac(bool ThanhCong, string ThongDiep)
{
    public static KetQuaThaoTac Dat(string thongDiep) => new(true, thongDiep);

    public static KetQuaThaoTac That(string thongDiep) => new(false, thongDiep);
}

public sealed record NhomThietBi(string Ma, string Ten);

public sealed record LichSuGuiDuLieu(
    DateTime ThoiGian,
    bool ThanhCong,
    double Cpu,
    double Ram,
    string NoiDung);

public sealed record ThongTinODia(string Ten, double TongGB, double DaDungGB)
{
    public double TrongGB => Math.Max(0, TongGB - DaDungGB);
}

/// <summary>
/// Hồ sơ đầy đủ của một máy trạm: nhận dạng, phần cứng, kết nối và lịch sử.
/// </summary>
public sealed record ThietBiChiTiet(
    string Ma,
    string TenHienThi,
    string TenMay,
    string NguoiDungWindows,
    string DiaChiIp,
    string HeDieuHanh,
    TrangThaiThietBi TrangThai,
    bool DuocPhepKetNoi,
    string? MaNhom,
    DateTime ThoiGianGuiCuoi,
    string TenCpu,
    int SoNhan,
    int SoLuong,
    double TocDoGhz,
    double TongRamGB,
    double RamDangDungGB,
    IReadOnlyList<ThongTinODia> DanhSachODia,
    string TenGpu,
    double? BoNhoGpuMB,
    string PhienBanWindows,
    string KienTrucHeDieuHanh,
    DateTime? NgayCaiDat,
    string DoPhanGiai,
    int SoLuongManHinh,
    string TenCardMang,
    IReadOnlyList<string> ThietBiNgoaiVien,
    IReadOnlyList<LichSuGuiDuLieu> LichSuGui,
    IReadOnlyList<CanhBao> LichSuCanhBao)
{
    public double RamTrongGB => Math.Max(0, TongRamGB - RamDangDungGB);
}

public sealed record YeuCauGhepNoi(
    string Ma,
    string TenMay,
    string DiaChiIp,
    DateTime ThoiGian,
    TrangThaiGhepNoi TrangThai,
    string? MaThietBi);

public sealed record ThongTinMayChu(string DiaChiIp, int Cong, bool DangChay, string PhienBan, int CongManHinh);

/// <summary>Một mẫu tài nguyên đầy đủ của một máy trạm tại một thời điểm.</summary>
public sealed record MauTaiNguyen(
    DateTime ThoiGian,
    string MaThietBi,
    double Cpu,
    double Ram,
    double Disk,
    double DocDiaMBs,
    double GhiDiaMBs,
    double UploadMbps,
    double DownloadMbps,
    TimeSpan Uptime,
    double? NhietDo);

public enum TrangThaiPhienManHinh
{
    DangChiaSe,
    DaKetThuc
}

/// <summary>Phiên xem màn hình từ xa (chỉ quan sát, không điều khiển).</summary>
public sealed record PhienXemManHinh(
    string Ma,
    string MaThietBi,
    string TenThietBi,
    string TenNguoiDung,
    string DoPhanGiai,
    DateTime ThoiDiemBatDau,
    DateTime? ThoiDiemKetThuc,
    TrangThaiPhienManHinh TrangThai,
    string NguoiXem);

public sealed record ThongTinTienTrinh(
    string Ten,
    int Pid,
    double Cpu,
    double RamMB,
    string TrangThai);

public sealed record ThongTinCardMang(
    string Ten,
    string DiaChiIp,
    string DiaChiMac,
    double UploadMbps,
    double DownloadMbps,
    double TongGuiMB,
    double TongNhanMB);

/// <summary>Phiên sử dụng máy trạm; chỉ phản ánh trạng thái sử dụng, không chứa nội dung cá nhân.</summary>
public sealed record PhienHoatDongNguoiDung(
    string Ma,
    string TaiKhoanWindows,
    string TenThietBi,
    DateTime ThoiDiemDangNhap,
    DateTime? ThoiDiemDangXuat,
    string TrangThai,
    string KhoaMoMay,
    TimeSpan ThoiLuong,
    bool DangHoatDong);

/// <summary>Mốc hoạt động gần nhất của một máy: ứng dụng và cửa sổ người dùng đang dùng.</summary>
public sealed record HoatDongNguoiDung(
    long Ma,
    string MaThietBi,
    string TenThietBi,
    string TaiKhoanWindows,
    DateTime ThoiDiem,
    string TienTrinh,
    string TieuDeCuaSo,
    int IdleSeconds);

/// <summary>Thống kê số lượng sự kiện bàn phím/chuột; nội dung gõ được lưu riêng ở bảng keylog.</summary>
public sealed record PhienNhapLieu(
    string Ma,
    string TenThietBi,
    string TenNguoiDung,
    DateTime ThoiDiemBatDau,
    DateTime? ThoiDiemKetThuc,
    int SoSuKien,
    TimeSpan ThoiLuong,
    string TrangThai);

public sealed record DiemNhapLieu(DateTime ThoiGian, int SoSuKien, int SoThietBiHoatDong);

/// <summary>Một đoạn nội dung gõ phím (keylog) kèm cửa sổ/ứng dụng đang nhận phím.</summary>
public sealed record NhatKyPhim(
    long Ma,
    string TenThietBi,
    string TenNguoiDung,
    DateTime ThoiDiem,
    string TieuDeCuaSo,
    string UngDung,
    string NoiDung,
    int SoPhim);

/// <summary>Tổng hợp nội dung gõ phím theo máy để hiển thị danh sách chọn thiết bị.</summary>
public sealed record NhatKyPhimTheoThietBi(
    string MaThietBi,
    string TenThietBi,
    string TenNguoiDung,
    int SoDoan,
    int SoPhim,
    DateTime LanCuoi);

/// <summary>Nhóm nghiệp vụ của nhật ký hệ thống, dùng cho bộ lọc ở màn hình Nhật ký.</summary>
public enum NhomNhatKy
{
    DangNhapDangXuat,
    KetNoiClient,
    GhepNoiThietBi,
    ThayDoiCauHinh,
    ThaoTacQuanTri,
    CanhBaoServer,
    PhienChiaSeManHinh,
    ThongKeNhapLieu,
    Khac
}

/// <summary>
/// Một bản ghi nhật ký. Các trường bổ sung đều có giá trị mặc định để tương thích
/// với những lời gọi cũ chỉ truyền 5 tham số đầu.
/// </summary>
public sealed record BanGhiNhatKy(
    DateTime ThoiGian,
    MucNhatKy Muc,
    string Nguon,
    string NoiDung,
    string NguoiThucHien,
    VaiTro? VaiTro = null,
    string ThietBiLienQuan = "—",
    NhomNhatKy Nhom = NhomNhatKy.Khac,
    string KetQua = "Thành công",
    bool BatBuoc = false);
