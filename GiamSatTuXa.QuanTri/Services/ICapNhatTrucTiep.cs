namespace GiamSatTuXa.QuanTri.Services;

/// <summary>
/// Màn hình Quản trị có thể tự làm mới khi Server vừa ghi xong dữ liệu mới.
/// Sự kiện được phát từ luồng nền nên cửa sổ chính luôn gọi lại trên UI thread.
/// </summary>
public interface ICapNhatTrucTiep
{
    /// <summary>Làm mới nội dung màn hình bằng dữ liệu mới nhất. Chạy trên UI thread.</summary>
    void KhiCoDuLieuMoi();
}
