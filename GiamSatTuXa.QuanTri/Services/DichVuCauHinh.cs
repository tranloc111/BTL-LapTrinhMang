using GiamSatTuXa.DungChung.DichVu;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.QuanTri.Services;

/// <summary>Cấu hình hệ thống dùng chung. Mỗi thay đổi phát sự kiện ThayDoi để Dashboard đồng bộ.</summary>
public interface IDichVuCauHinh
{
    CauHinhHeThong HienTai { get; }

    event EventHandler? ThayDoi;

    KetQuaThaoTac Luu(CauHinhHeThong cauHinh, string nguoiThucHien, VaiTro vaiTro);

    KetQuaThaoTac KhoiPhucMacDinh(string nhom, string nguoiThucHien, VaiTro vaiTro);
}

/// <summary>
/// Cấu hình được lưu trong bảng system_config của CSDL dùng chung, vì vậy Server và Controller
/// cùng thấy một bộ ngưỡng/chu kỳ. Không viết SQL trong UI.
/// </summary>
public sealed class DichVuCauHinh : IDichVuCauHinh
{
    public const string NhomMayChu = "may-chu";
    public const string NhomThuThap = "thu-thap";
    public const string NhomCanhBao = "canh-bao";
    public const string NhomBaoMat = "bao-mat";
    public const string NhomQuyenRiengTu = "quyen-rieng-tu";

    public event EventHandler? ThayDoi;

    public CauHinhHeThong HienTai
    {
        get
        {
            SystemConfiguration cauHinh = Kho.CauHinh.Get();
            ServerInfoRecord mayChu = KhoDichVuDungChung.Dashboard.GetServerInfo();
            return new CauHinhHeThong(
                new CauHinhMayChu(cauHinh.ServerAddress, cauHinh.DataPort, mayChu.Running, cauHinh.ScreenPort),
                new CauHinhThuThap(
                    cauHinh.ClientSendIntervalSeconds,
                    cauHinh.DashboardIntervalSeconds,
                    cauHinh.CollectCpu,
                    cauHinh.CollectRam,
                    cauHinh.CollectDisk,
                    cauHinh.CollectNetwork,
                    cauHinh.RetentionDays),
                new CauHinhCanhBao(
                    cauHinh.CpuThreshold,
                    cauHinh.RamThreshold,
                    cauHinh.DiskThreshold,
                    cauHinh.OfflineMinutes),
                new CauHinhBaoMat(
                    cauHinh.RequireAuthentication,
                    cauHinh.RoleBasedAccess,
                    cauHinh.AccessAuditEnabled,
                    cauHinh.MaxFailedLogins,
                    cauHinh.LockMinutes),
                new CauHinhQuyenRiengTu(
                    cauHinh.KeepResourcesDays,
                    cauHinh.KeepLogsDays,
                    cauHinh.KeepInputDays,
                    cauHinh.KeepScreenDays,
                    cauHinh.NotifyOnRevoke,
                    cauHinh.NotificationChannel),
                cauHinh.UpdatedAt,
                cauHinh.UpdatedBy);
        }
    }

    public KetQuaThaoTac Luu(CauHinhHeThong cauHinh, string nguoiThucHien, VaiTro vaiTro)
    {
        if (!QuyenHan.CaiDatHeThong(vaiTro))
        {
            Ghi($"người dùng {nguoiThucHien} cố gắng lưu cấu hình nhưng không có quyền", nguoiThucHien, "Từ chối");
            return KetQuaThaoTac.That("Chỉ quản trị viên mới được lưu thay đổi cấu hình.");
        }

        string? loi = KiemTra(cauHinh);
        if (loi is not null)
        {
            return KetQuaThaoTac.That(loi);
        }

        DateTime luc = DateTime.Now;
        string nguoi = string.IsNullOrWhiteSpace(nguoiThucHien) ? "system" : nguoiThucHien.Trim();
        Kho.CauHinh.Save(Chuyen(cauHinh, nguoi), nguoi);
        ThayDoi?.Invoke(this, EventArgs.Empty);

        Ghi(
            $"Cập nhật cấu hình: server {cauHinh.MayChu.DiaChiIp}:{cauHinh.MayChu.Cong}, " +
            $"chu kỳ dashboard {cauHinh.ThuThap.ChuKyDashboardGiay}s, " +
            $"ngưỡng CPU/RAM/Disk {cauHinh.CanhBao.NguongCpu:0}/{cauHinh.CanhBao.NguongRam:0}/" +
            $"{cauHinh.CanhBao.NguongDisk:0}%",
            nguoi,
            "Thành công");

        return KetQuaThaoTac.Dat($"Đã lưu cấu hình lúc {luc:HH:mm:ss dd/MM/yyyy} bởi {nguoi}.");
    }

    public KetQuaThaoTac KhoiPhucMacDinh(string nhom, string nguoiThucHien, VaiTro vaiTro)
    {
        if (!QuyenHan.CaiDatHeThong(vaiTro))
        {
            Ghi($"người dùng {nguoiThucHien} cố gắng khôi phục cấu hình nhưng không có quyền", nguoiThucHien, "Từ chối");
            return KetQuaThaoTac.That("Chỉ quản trị viên mới được khôi phục cấu hình mặc định.");
        }

        CauHinhHeThong macDinh = MacDinh();
        CauHinhHeThong hienTai = HienTai;
        string tenNhom;

        switch (nhom)
        {
            case NhomMayChu:
                tenNhom = "Cấu hình Server";
                hienTai = hienTai with { MayChu = macDinh.MayChu };
                break;

            case NhomThuThap:
                tenNhom = "Cấu hình thu thập dữ liệu";
                hienTai = hienTai with { ThuThap = macDinh.ThuThap };
                break;

            case NhomCanhBao:
                tenNhom = "Cấu hình cảnh báo";
                hienTai = hienTai with { CanhBao = macDinh.CanhBao };
                break;

            case NhomBaoMat:
                tenNhom = "Cấu hình bảo mật";
                hienTai = hienTai with { BaoMat = macDinh.BaoMat };
                break;

            case NhomQuyenRiengTu:
                tenNhom = "Cấu hình quyền riêng tư";
                hienTai = hienTai with { QuyenRiengTu = macDinh.QuyenRiengTu };
                break;

            default:
                return KetQuaThaoTac.That("Nhóm cấu hình không hợp lệ.");
        }

        string? loi = KiemTra(hienTai);
        if (loi is not null) return KetQuaThaoTac.That(loi);

        string nguoi = string.IsNullOrWhiteSpace(nguoiThucHien) ? "system" : nguoiThucHien.Trim();
        Kho.CauHinh.Save(Chuyen(hienTai, nguoi), nguoi);
        ThayDoi?.Invoke(this, EventArgs.Empty);
        Ghi($"Khôi phục mặc định {tenNhom}", nguoi, "Thành công");
        return KetQuaThaoTac.Dat($"Đã khôi phục mặc định {tenNhom}.");
    }

    public static CauHinhHeThong MacDinh()
    {
        UngDungOptions tuyChon = CauHinhUngDung.Doc();
        return new CauHinhHeThong(
            new CauHinhMayChu(tuyChon.ServerAddress, tuyChon.DataPort, false, tuyChon.ScreenPort),
            new CauHinhThuThap(1, 1, true, true, true, true, 90),
            new CauHinhCanhBao(90, 92, 95, 3),
            new CauHinhBaoMat(true, true, true, 5, 1),
            new CauHinhQuyenRiengTu(90, 365, 30, 30, true, "Thông báo trong ứng dụng + email quản trị"),
            DateTime.Now,
            "system");
    }

    private static SystemConfiguration Chuyen(CauHinhHeThong cauHinh, string nguoiCapNhat) => new(
        cauHinh.MayChu.DiaChiIp,
        cauHinh.MayChu.Cong,
        cauHinh.MayChu.CongManHinh,
        cauHinh.ThuThap.ChuKyGuiGiay,
        cauHinh.ThuThap.ChuKyDashboardGiay,
        cauHinh.ThuThap.ThuCpu,
        cauHinh.ThuThap.ThuRam,
        cauHinh.ThuThap.ThuDisk,
        cauHinh.ThuThap.ThuMang,
        cauHinh.ThuThap.SoNgayLuuTru,
        cauHinh.CanhBao.NguongCpu,
        cauHinh.CanhBao.NguongRam,
        cauHinh.CanhBao.NguongDisk,
        cauHinh.CanhBao.PhutXacDinhOffline,
        cauHinh.BaoMat.BatBuocXacThuc,
        cauHinh.BaoMat.PhanQuyenTheoVaiTro,
        cauHinh.BaoMat.GhiNhatKyTruyCap,
        cauHinh.BaoMat.SoLanSaiToiDa,
        cauHinh.BaoMat.PhutKhoa,
        cauHinh.QuyenRiengTu.NgayLuuTaiNguyen,
        cauHinh.QuyenRiengTu.NgayLuuNhatKy,
        cauHinh.QuyenRiengTu.NgayLuuNhapLieu,
        cauHinh.QuyenRiengTu.NgayLuuPhienManHinh,
        cauHinh.QuyenRiengTu.ThongBaoKhiThuHoi,
        cauHinh.QuyenRiengTu.KenhThongBao,
        DateTime.Now,
        nguoiCapNhat);

    private static string? KiemTra(CauHinhHeThong cauHinh)
    {
        CauHinhMayChu mayChu = cauHinh.MayChu;
        string? loi = DiaChiMayChu.KiemTra(mayChu.DiaChiIp, mayChu.Cong, mayChu.CongManHinh, CauHinhUngDung.Doc().ViewPort);
        if (loi is not null) return loi;

        if (cauHinh.ThuThap.ChuKyGuiGiay is < 1 or > 3600)
        {
            return "Chu kỳ gửi dữ liệu của Client phải từ 1 đến 3600 giây.";
        }

        if (cauHinh.ThuThap.ChuKyDashboardGiay is < 1 or > 300)
        {
            return "Chu kỳ cập nhật Dashboard phải từ 1 đến 300 giây.";
        }

        if (!cauHinh.ThuThap.ThuCpu && !cauHinh.ThuThap.ThuRam &&
            !cauHinh.ThuThap.ThuDisk && !cauHinh.ThuThap.ThuMang)
        {
            return "Phải cho phép thu thập ít nhất một loại thông số.";
        }

        if (cauHinh.ThuThap.SoNgayLuuTru is < 1 or > 3650)
        {
            return "Chính sách lưu trữ dữ liệu phải từ 1 đến 3650 ngày.";
        }

        if (cauHinh.CanhBao.NguongCpu is < 1 or > 100 ||
            cauHinh.CanhBao.NguongRam is < 1 or > 100 ||
            cauHinh.CanhBao.NguongDisk is < 1 or > 100)
        {
            return "Ngưỡng cảnh báo CPU/RAM/Disk phải nằm trong khoảng 1–100%.";
        }

        if (cauHinh.CanhBao.PhutXacDinhOffline is < 1 or > 1440)
        {
            return "Thời gian xác định thiết bị Offline phải từ 1 đến 1440 phút.";
        }

        if (cauHinh.BaoMat.SoLanSaiToiDa is < 3 or > 20)
        {
            return "Số lần đăng nhập sai tối đa phải từ 3 đến 20.";
        }

        if (cauHinh.BaoMat.PhutKhoa is < 1 or > 1440)
        {
            return "Thời gian khoá tạm phải từ 1 đến 1440 phút.";
        }

        if (cauHinh.QuyenRiengTu.NgayLuuTaiNguyen is < 1 or > 3650 ||
            cauHinh.QuyenRiengTu.NgayLuuNhatKy is < 1 or > 3650 ||
            cauHinh.QuyenRiengTu.NgayLuuNhapLieu is < 1 or > 3650 ||
            cauHinh.QuyenRiengTu.NgayLuuPhienManHinh is < 1 or > 3650)
        {
            return "Thời gian lưu trữ dữ liệu phải từ 1 đến 3650 ngày.";
        }

        if (cauHinh.QuyenRiengTu.ThongBaoKhiThuHoi &&
            string.IsNullOrWhiteSpace(cauHinh.QuyenRiengTu.KenhThongBao))
        {
            return "Vui lòng chọn kênh thông báo khi thu hồi quyền giám sát.";
        }

        return null;
    }

    private static void Ghi(string noiDung, string nguoiThucHien, string ketQua) =>
        KhoDichVuDungChung.GhiThaoTac(
            noiDung,
            nguoiThucHien,
            null,
            "—",
            "ThayDoiCauHinh",
            ketQua);

    private static KhoDuLieu Kho => KhoDichVuDungChung.Kho;
}
