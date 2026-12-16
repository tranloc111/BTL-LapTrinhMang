using System.Text.RegularExpressions;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.QuanTri.Services;

/// <summary>
/// Nhật ký dùng chung cho mọi thao tác quản trị. Nhóm "Thao tác quản trị viên"
/// luôn được ghi vào CSDL và không có API nào tắt được.
/// </summary>
public interface IDichVuNhatKy
{
    bool NhatKyQuanTriLuonBat { get; }

    IReadOnlyList<BanGhiNhatKy> LayTatCa();

    IReadOnlyList<BanGhiNhatKy> LayTheoLoc(
        DateTime tu,
        DateTime den,
        NhomNhatKy? nhom,
        string? taiKhoan,
        string? tuKhoa);

    void Ghi(
        string nguon,
        string noiDung,
        string nguoiThucHien,
        MucNhatKy muc = MucNhatKy.ThongTin,
        VaiTro? vaiTro = null,
        string? thietBiLienQuan = null,
        NhomNhatKy? nhom = null,
        string ketQua = "Thành công");

    void GhiSuKien(
        string nguon,
        string noiDung,
        string nguoiThucHien,
        VaiTro vaiTro,
        NhomNhatKy nhom,
        string ketQua = "Thành công",
        string? thietBiLienQuan = null,
        MucNhatKy muc = MucNhatKy.ThongTin);

    void GhiThaoTacQuanTri(
        string noiDung,
        PhienNguoiDung nguoiThucHien,
        string? thietBiLienQuan = null,
        string ketQua = "Thành công");
}

/// <summary>Đọc/ghi nhật ký qua IAuditLogRepository dùng chung (Không SQL trong UI).</summary>
public sealed class DichVuNhatKy : IDichVuNhatKy
{
    private int _soLuongToiDa = 2000;

    public bool NhatKyQuanTriLuonBat => true;

    public int SoLuongToiDa
    {
        get => _soLuongToiDa;
        set => _soLuongToiDa = Math.Max(200, value);
    }

    public IReadOnlyList<BanGhiNhatKy> LayTatCa()
    {
        IReadOnlyList<AuditLogRecord> banGhi = KhoDichVuDungChung.Kho.NhatKy.GetAll(_soLuongToiDa);
        return banGhi.Select(Chuyen).ToList();
    }

    public IReadOnlyList<BanGhiNhatKy> LayTheoLoc(
        DateTime tu,
        DateTime den,
        NhomNhatKy? nhom,
        string? taiKhoan,
        string? tuKhoa)
    {
        IReadOnlyList<AuditLogRecord> banGhi = KhoDichVuDungChung.Kho.NhatKy.Query(
            tu,
            den,
            nhom?.ToString(),
            taiKhoan,
            tuKhoa,
            _soLuongToiDa);

        return banGhi.Select(Chuyen).ToList();
    }

    public void Ghi(
        string nguon,
        string noiDung,
        string nguoiThucHien,
        MucNhatKy muc = MucNhatKy.ThongTin,
        VaiTro? vaiTro = null,
        string? thietBiLienQuan = null,
        NhomNhatKy? nhom = null,
        string ketQua = "Thành công") =>
        ThemVaoKho(nguon, noiDung, nguoiThucHien, muc, vaiTro, thietBiLienQuan, nhom, ketQua, batBuoc: false);

    public void GhiSuKien(
        string nguon,
        string noiDung,
        string nguoiThucHien,
        VaiTro vaiTro,
        NhomNhatKy nhom,
        string ketQua = "Thành công",
        string? thietBiLienQuan = null,
        MucNhatKy muc = MucNhatKy.ThongTin) =>
        ThemVaoKho(nguon, noiDung, nguoiThucHien, muc, vaiTro, thietBiLienQuan, nhom, ketQua, batBuoc: true);

    public void GhiThaoTacQuanTri(
        string noiDung,
        PhienNguoiDung nguoiThucHien,
        string? thietBiLienQuan = null,
        string ketQua = "Thành công") =>
        ThemVaoKho(
            "Dashboard",
            noiDung,
            nguoiThucHien.TenDangNhap,
            MucNhatKy.ThongTin,
            nguoiThucHien.VaiTro,
            thietBiLienQuan,
            NhomNhatKy.ThaoTacQuanTri,
            ketQua,
            batBuoc: true);

    private static void ThemVaoKho(
        string nguon,
        string noiDung,
        string nguoiThucHien,
        MucNhatKy muc,
        VaiTro? vaiTro,
        string? thietBiLienQuan,
        NhomNhatKy? nhom,
        string ketQua,
        bool batBuoc)
    {
        if (string.IsNullOrWhiteSpace(noiDung))
        {
            return;
        }

        try
        {
            KhoDichVuDungChung.Kho.NhatKy.Insert(
                muc switch
                {
                    MucNhatKy.CanhBao => "Warning",
                    MucNhatKy.Loi => "Error",
                    _ => "Information"
                },
                string.IsNullOrWhiteSpace(nguon) ? "Dashboard" : nguon,
                noiDung,
                string.IsNullOrWhiteSpace(nguoiThucHien) ? "system" : nguoiThucHien,
                vaiTro?.ToString(),
                thietBiLienQuan ?? "—",
                (nhom ?? NhomNhatKy.Khac).ToString(),
                string.IsNullOrWhiteSpace(ketQua) ? "Thành công" : ketQua,
                batBuoc);
        }
        catch (Microsoft.Data.Sqlite.SqliteException)
        {
            // Không để lỗi tạm của CSDL làm dừng thao tác quản trị trên UI.
        }
    }

    private static BanGhiNhatKy Chuyen(AuditLogRecord banGhi) => new(
        banGhi.At,
        banGhi.Level switch
        {
            "Warning" => MucNhatKy.CanhBao,
            "Error" => MucNhatKy.Loi,
            _ => MucNhatKy.ThongTin
        },
        banGhi.Source,
        banGhi.Content,
        banGhi.Actor,
        Enum.TryParse(banGhi.Role, true, out VaiTro vaiTro) ? vaiTro : null,
        banGhi.DeviceCode,
        Enum.TryParse(banGhi.Category, true, out NhomNhatKy nhom) ? nhom : NhomNhatKy.Khac,
        banGhi.Result,
        banGhi.Mandatory);
}
