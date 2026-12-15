using GiamSatTuXa.DungChung.DuLieu;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.DungChung.DichVu;

/// <summary>Gói các repository dùng chung để Server và Controller cùng thao tác trên một CSDL.</summary>
public sealed class KhoDuLieu
{
    private KhoDuLieu(SqliteDatabase database)
    {
        Database = database;
        CauHinh = new Kho.KhoCauHinh(database);
        TaiKhoan = new Kho.KhoTaiKhoan(database);
        PhienXem = new Kho.KhoPhienXem(database);
        NhatKy = new Kho.KhoNhatKy(database);
        ThietBi = new Kho.KhoThietBi(database);
        GiamSat = new Kho.KhoDuLieuGiamSat(database);
    }

    public SqliteDatabase Database { get; }

    public Kho.KhoCauHinh CauHinh { get; }

    public Kho.KhoTaiKhoan TaiKhoan { get; }

    public Kho.KhoPhienXem PhienXem { get; }

    public Kho.KhoNhatKy NhatKy { get; }

    public Kho.KhoThietBi ThietBi { get; }

    public Kho.KhoDuLieuGiamSat GiamSat { get; }

    public static KhoDuLieu Mo(string? duongDan = null)
    {
        UngDungOptions tuyChon = CauHinhUngDung.Doc();
        var database = new SqliteDatabase(duongDan ?? tuyChon.DatabasePath);
        KhoiTaoCsdl.KhoiTao(database);
        return new KhoDuLieu(database);
    }
}
