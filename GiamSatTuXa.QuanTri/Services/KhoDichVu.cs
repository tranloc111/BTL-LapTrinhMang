namespace GiamSatTuXa.QuanTri.Services;

/// <summary>
/// Điểm truy cập dịch vụ duy nhất cho toàn bộ giao diện. Có thể thay bằng DI container sau này
/// vì tất cả đều là interface; mặc định dùng triển khai SQLite dùng chung với Server.
/// </summary>
public static class KhoDichVu
{
    public static IDichVuXacThuc XacThuc { get; set; } = new DichVuXacThuc();

    public static IDichVuNhatKy NhatKy { get; set; } = new DichVuNhatKy();

    public static IDichVuGiamSat GiamSat { get; set; } = new DichVuGiamSatSqlite();

    public static IDichVuNguoiDung NguoiDung { get; set; } = new DichVuNguoiDung();

    public static IDichVuCauHinh CauHinh { get; set; } = new DichVuCauHinh();
}
