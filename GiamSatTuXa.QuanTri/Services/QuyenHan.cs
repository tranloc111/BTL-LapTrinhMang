namespace GiamSatTuXa.QuanTri.Services;

/// <summary>
/// Tập trung toàn bộ quy tắc phân quyền để UI chỉ hỏi quyền, không tự suy diễn.
/// </summary>
public static class QuyenHan
{
    public static bool XemGiamSat(VaiTro vaiTro) => vaiTro == VaiTro.Admin;

    public static bool XuLyCanhBao(VaiTro vaiTro) => true;

    public static bool XuatBaoCao(VaiTro vaiTro) => true;

    public static bool QuanLyThietBi(VaiTro vaiTro) => vaiTro == VaiTro.Admin;

    public static bool DuyetGhepNoi(VaiTro vaiTro) => vaiTro == VaiTro.Admin;

    public static bool QuanLyNguoiDung(VaiTro vaiTro) => vaiTro == VaiTro.Admin;

    public static bool CaiDatHeThong(VaiTro vaiTro) => vaiTro == VaiTro.Admin;
}
