using GiamSatTuXa.DungChung.DichVu;
using GiamSatTuXa.DungChung.Kho;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.QuanTri.Services;

public interface IDichVuGiamSat
{
    bool MayChuDangChay { get; }

    int SoCanhBaoChuaXuLy { get; }

    ThongKeTongQuan LayThongKe();

    IReadOnlyList<ThietBi> LayThietBi();

    ThongTinMayChu LayThongTinMayChu();

    IReadOnlyList<NhomThietBi> LayNhomThietBi();

    KetQuaThaoTac ThemMotNhom(string tenNhom);

    KetQuaThaoTac DoiTenNhom(string maNhom, string tenMoi);

    KetQuaThaoTac XoaNhom(string maNhom);

    KetQuaThaoTac GanThietBiVaoNhom(string maThietBi, string? maNhom);

    IReadOnlyList<ThietBiChiTiet> LayChiTietThietBi();

    ThietBiChiTiet? LayChiTietThietBi(string maThietBi);

    KetQuaThaoTac DoiTenThietBi(string maThietBi, string tenMoi);

    KetQuaThaoTac XoaThietBi(string maThietBi);

    KetQuaThaoTac ThuHoiQuyenKetNoi(string maThietBi);

    IReadOnlyList<YeuCauGhepNoi> LayYeuCauGhepNoi();

    KetQuaThaoTac PheDuyetGhepNoi(string maYeuCau);

    KetQuaThaoTac TuChoiGhepNoi(string maYeuCau);

    KetQuaThaoTac ThuHoiGhepNoi(string maYeuCau);

    IReadOnlyList<CanhBao> LayCanhBaoMoiNhat(int soLuong);

    IReadOnlyList<CanhBao> LayTatCaCanhBao();

    CanhBao? LayCanhBao(string maCanhBao);

    KetQuaThaoTac XacNhanCanhBao(string maCanhBao, string nguoiXuLy);

    KetQuaThaoTac DanhDauDaXuLyCanhBao(string maCanhBao, string nguoiXuLy);

    KetQuaThaoTac DongCanhBao(string maCanhBao, string nguoiXuLy);

    IReadOnlyList<PhienHoatDongNguoiDung> LayPhienHoatDongNguoiDung();

    IReadOnlyList<HoatDongNguoiDung> LayHoatDongGanNhat(DateTime tu, DateTime den);

    IReadOnlyList<HoatDongNguoiDung> LayLichSuHoatDong(string maThietBi, DateTime tu, DateTime den, int soDong = 500);

    IReadOnlyList<PhienNhapLieu> LayPhienNhapLieu(string? maThietBi, string? nguoiDung, DateTime tu, DateTime den);

    IReadOnlyList<DiemNhapLieu> LayLichSuNhapLieu(DateTime tu, DateTime den);

    IReadOnlyList<NhatKyPhim> LayNhatKyPhim(
        string? maThietBi,
        DateTime tu,
        DateTime den,
        string? tuKhoa,
        int soDong = 500);

    IReadOnlyList<NhatKyPhimTheoThietBi> LayNhatKyPhimTheoThietBi(
        DateTime tu,
        DateTime den,
        string? tuKhoa);

    IReadOnlyList<DiemOnlineOffline> LayLichSuOnlineOfflineTheoKhoang(DateTime tu, DateTime den);

    IReadOnlyList<ChiSoTaiNguyen> LayLichSuTaiNguyen(int soDiem);

    IReadOnlyList<MauTaiNguyen> LayMauTaiNguyen(string? maThietBi, string? maNhom, DateTime tu, DateTime den);

    IReadOnlyList<PhienXemManHinh> LayPhienXemManHinh();

    KetQuaThaoTac MoPhienXemManHinh(string maThietBi, string nguoiXem);

    KetQuaThaoTac KetThucPhienXemManHinh(string maPhien, string nguoiXem);

    IReadOnlyList<ThongTinTienTrinh> LayTienTrinh(string maThietBi);

    IReadOnlyList<ThongTinCardMang> LayCardMang(string maThietBi);

    IReadOnlyList<DiemOnlineOffline> LayLichSuOnlineOffline(int soDiem);

    BangDuLieu LayBang(string khoaManHinh);

    void LamMoi();
}

/// <summary>
/// Controller đọc telemetry qua IDashboardDataProvider/IDeviceDataProvider (SELECT).
/// Các thao tác quản trị đi qua repository dùng chung và được ghi nhật ký bắt buộc.
/// Không mở TCP listener và không chứa SQL trong UI.
/// </summary>
public sealed class DichVuGiamSatSqlite : IDichVuGiamSat
{
    private static IDashboardDataProvider BangDieuKhien => KhoDichVuDungChung.Dashboard;

    private static IDeviceDataProvider ThietBiDoc => KhoDichVuDungChung.ThietBi;

    private static KhoDuLieu Kho => KhoDichVuDungChung.Kho;

    private static IPairingRepository GhepNoi => (IPairingRepository)Kho.GiamSat;

    private static IAlertRepository CanhBaoKho => (IAlertRepository)Kho.GiamSat;

    private static ITelemetryRepository ThongSoKho => (ITelemetryRepository)Kho.GiamSat;

    public bool MayChuDangChay => BangDieuKhien.GetServerInfo().Running;

    public int SoCanhBaoChuaXuLy => BangDieuKhien.CountUnresolvedAlerts();

    public ThongKeTongQuan LayThongKe()
    {
        DashboardStatistics thongKe = BangDieuKhien.GetStatistics();
        return new ThongKeTongQuan(
            thongKe.TotalDevices,
            thongKe.Online,
            thongKe.Offline,
            thongKe.Warning,
            thongKe.ActiveScreenSessions);
    }

    public IReadOnlyList<ThietBi> LayThietBi() =>
        BangDieuKhien.GetDevices()
            .Select(t => new ThietBi(
                t.Code,
                t.Name,
                t.IpAddress,
                t.OsName,
                ChuyenTrangThai(t.State),
                LamTron(t.Cpu),
                LamTron(t.Ram),
                LamTron(t.Disk),
                LamTron(t.NetworkMbps)))
            .ToList();

    public ThongTinMayChu LayThongTinMayChu()
    {
        ServerInfoRecord mayChu = BangDieuKhien.GetServerInfo();
        return new ThongTinMayChu(
            mayChu.Address,
            mayChu.DataPort,
            mayChu.Running,
            mayChu.Version,
            mayChu.ScreenPort);
    }

    public IReadOnlyList<NhomThietBi> LayNhomThietBi() =>
        Kho.ThietBi.GetGroups().Select(t => new NhomThietBi(t.Code, t.Name)).ToList();

    public KetQuaThaoTac ThemMotNhom(string tenNhom)
    {
        tenNhom = (tenNhom ?? string.Empty).Trim();
        if (tenNhom.Length < 2 || tenNhom.Length > 60)
        {
            return KetQuaThaoTac.That("Tên nhóm phải từ 2 đến 60 ký tự.");
        }

        try
        {
            int soTiep = 1;
            foreach (DeviceGroup nhom in Kho.ThietBi.GetGroups())
            {
                if (nhom.Code.StartsWith("NH-", StringComparison.OrdinalIgnoreCase) &&
                    int.TryParse(nhom.Code[3..], out int so) && so >= soTiep)
                {
                    soTiep = so + 1;
                }
            }
            Kho.ThietBi.AddGroup($"NH-{soTiep:000}", tenNhom);
        }
        catch (Microsoft.Data.Sqlite.SqliteException loi) when (loi.SqliteExtendedErrorCode == 2067)
        {
            return KetQuaThaoTac.That("Tên nhóm đã tồn tại. Vui lòng chọn tên khác.");
        }
        catch (Microsoft.Data.Sqlite.SqliteException)
        {
            return KetQuaThaoTac.That("Không thêm được nhóm. Vui lòng làm mới và thử lại.");
        }

        GhiThaoTac($"Thêm nhóm thiết bị \"{tenNhom}\".", "admin", null, "GhepNoiThietBi");
        return KetQuaThaoTac.Dat($"Đã thêm nhóm \"{tenNhom}\".");
    }

    public KetQuaThaoTac DoiTenNhom(string maNhom, string tenMoi)
    {
        tenMoi = (tenMoi ?? string.Empty).Trim();
        if (tenMoi.Length < 2 || tenMoi.Length > 60)
        {
            return KetQuaThaoTac.That("Tên nhóm phải từ 2 đến 60 ký tự.");
        }

        try
        {
            if (!Kho.ThietBi.RenameGroup(maNhom, tenMoi))
            {
                return KetQuaThaoTac.That("Không tìm thấy nhóm cần đổi tên.");
            }
        }
        catch (Microsoft.Data.Sqlite.SqliteException loi) when (loi.SqliteExtendedErrorCode == 2067)
        {
            return KetQuaThaoTac.That("Tên nhóm đã tồn tại. Vui lòng chọn tên khác.");
        }
        catch (Microsoft.Data.Sqlite.SqliteException)
        {
            return KetQuaThaoTac.That("Không đổi được tên nhóm. Vui lòng làm mới và thử lại.");
        }

        GhiThaoTac($"Đổi tên nhóm {maNhom} thành \"{tenMoi}\".", "admin", null, "GhepNoiThietBi");
        return KetQuaThaoTac.Dat("Đã đổi tên nhóm.");
    }

    public KetQuaThaoTac XoaNhom(string maNhom)
    {
        if (!Kho.ThietBi.DeleteGroup(maNhom))
        {
            return KetQuaThaoTac.That("Không tìm thấy nhóm cần xoá.");
        }

        GhiThaoTac($"Xoá nhóm thiết bị {maNhom}.", "admin", null, "GhepNoiThietBi");
        return KetQuaThaoTac.Dat("Đã xoá nhóm.");
    }

    public KetQuaThaoTac GanThietBiVaoNhom(string maThietBi, string? maNhom)
    {
        if (!Kho.ThietBi.AssignGroup(maThietBi, maNhom))
        {
            return KetQuaThaoTac.That("Không tìm thấy thiết bị cần gán nhóm.");
        }

        GhiThaoTac(
            $"Gán thiết bị {maThietBi} vào nhóm {maNhom ?? "(không có)"}.",
            "admin",
            maThietBi,
            "GhepNoiThietBi");
        return KetQuaThaoTac.Dat("Đã cập nhật nhóm của thiết bị.");
    }

    public IReadOnlyList<ThietBiChiTiet> LayChiTietThietBi() =>
        ThietBiDoc.GetAllDetails().Select(ChuyenChiTiet).ToList();

    public ThietBiChiTiet? LayChiTietThietBi(string maThietBi)
    {
        DeviceDetail? chiTiet = ThietBiDoc.GetDevice(maThietBi);
        return chiTiet is null ? null : ChuyenChiTiet(chiTiet);
    }

    public KetQuaThaoTac DoiTenThietBi(string maThietBi, string tenMoi)
    {
        tenMoi = (tenMoi ?? string.Empty).Trim();
        if (tenMoi.Length < 2 || tenMoi.Length > 80)
        {
            return KetQuaThaoTac.That("Tên thiết bị phải từ 2 đến 80 ký tự.");
        }

        if (!Kho.ThietBi.RenameDevice(maThietBi, tenMoi))
        {
            return KetQuaThaoTac.That("Không tìm thấy thiết bị cần đổi tên.");
        }

        GhiThaoTac($"Đổi tên thiết bị {maThietBi} thành \"{tenMoi}\".", "admin", maThietBi, "GhepNoiThietBi");
        return KetQuaThaoTac.Dat("Đã đổi tên thiết bị.");
    }

    public KetQuaThaoTac XoaThietBi(string maThietBi)
    {
        if (!Kho.ThietBi.DeleteDevice(maThietBi))
        {
            return KetQuaThaoTac.That("Không tìm thấy thiết bị cần xoá.");
        }

        GhiThaoTac($"Xoá thiết bị {maThietBi} khỏi danh sách giám sát.", "admin", maThietBi, "GhepNoiThietBi");
        return KetQuaThaoTac.Dat("Đã xoá thiết bị.");
    }

    public KetQuaThaoTac ThuHoiQuyenKetNoi(string maThietBi)
    {
        if (!Kho.ThietBi.RevokeDevice(maThietBi))
        {
            return KetQuaThaoTac.That("Không tìm thấy thiết bị cần thu hồi quyền.");
        }

        PairingRequestRecord? yeuCau = GhepNoi.GetAll()
            .FirstOrDefault(t => t.DeviceCode == maThietBi && t.State == PairingState.Approved);
        if (yeuCau is not null)
        {
            GhepNoi.Revoke(yeuCau.Id, "admin", DateTime.Now);
        }

        GhiThaoTac($"Thu hồi quyền giám sát của thiết bị {maThietBi}.", "admin", maThietBi, "GhepNoiThietBi");
        return KetQuaThaoTac.Dat("Đã thu hồi quyền kết nối của thiết bị.");
    }

    public IReadOnlyList<YeuCauGhepNoi> LayYeuCauGhepNoi() =>
        GhepNoi.GetAll().Select(t => new YeuCauGhepNoi(
            t.Id,
            t.MachineName,
            t.IpAddress,
            t.RequestedAt,
            ChuyenTrangThai(t.State),
            t.DeviceCode)).ToList();

    public KetQuaThaoTac PheDuyetGhepNoi(string maYeuCau)
    {
        PairingRequestRecord? yeuCau = GhepNoi.Get(maYeuCau);
        if (yeuCau is null)
        {
            return KetQuaThaoTac.That("Không tìm thấy yêu cầu ghép nối.");
        }

        if (yeuCau.State != PairingState.Pending)
        {
            return KetQuaThaoTac.That("Yêu cầu này đã được xử lý trước đó.");
        }

        string maThietBi = Guid.NewGuid().ToString("N");
        string token = Guid.NewGuid().ToString("N");
        string maThucTe = Kho.ThietBi.EnsureApprovedDevice(
            yeuCau.MachineCode,
            yeuCau.MachineName,
            maThietBi,
            token,
            yeuCau.IpAddress,
            yeuCau.OsName,
            yeuCau.OsVersion,
            yeuCau.WindowsUser);

        GhepNoi.Approve(maYeuCau, maThucTe, token, "admin", DateTime.Now);
        GhiThaoTac(
            $"Đã duyệt ghép nối thiết bị {yeuCau.MachineName} ({maThucTe}).",
            "admin",
            maThucTe,
            "GhepNoiThietBi");
        return KetQuaThaoTac.Dat("Đã duyệt ghép nối. Thiết bị sẽ nhận GUID nội bộ ở lần kết nối tiếp theo.");
    }

    public KetQuaThaoTac TuChoiGhepNoi(string maYeuCau)
    {
        PairingRequestRecord? yeuCau = GhepNoi.Get(maYeuCau);
        if (yeuCau is null || yeuCau.State != PairingState.Pending)
        {
            return KetQuaThaoTac.That("Không tìm thấy yêu cầu chờ duyệt.");
        }

        GhepNoi.Reject(maYeuCau, "admin", DateTime.Now);
        GhiThaoTac($"Từ chối ghép nối thiết bị {yeuCau.MachineName}.", "admin", yeuCau.MachineCode, "GhepNoiThietBi");
        return KetQuaThaoTac.Dat("Đã từ chối yêu cầu ghép nối.");
    }

    public KetQuaThaoTac ThuHoiGhepNoi(string maYeuCau)
    {
        PairingRequestRecord? yeuCau = GhepNoi.Get(maYeuCau);
        if (yeuCau is null)
        {
            return KetQuaThaoTac.That("Không tìm thấy yêu cầu ghép nối.");
        }

        GhepNoi.Revoke(maYeuCau, "admin", DateTime.Now);
        if (!string.IsNullOrWhiteSpace(yeuCau.DeviceCode))
        {
            Kho.ThietBi.RevokeDevice(yeuCau.DeviceCode);
        }

        GhiThaoTac($"Thu hồi ghép nối thiết bị {yeuCau.MachineName}.", "admin", yeuCau.DeviceCode, "GhepNoiThietBi");
        return KetQuaThaoTac.Dat("Đã thu hồi quyền ghép nối.");
    }

    public IReadOnlyList<CanhBao> LayCanhBaoMoiNhat(int soLuong) =>
        BangDieuKhien.GetRecentAlerts(soLuong).Select(ChuyenCanhBao).ToList();

    public IReadOnlyList<CanhBao> LayTatCaCanhBao() =>
        BangDieuKhien.GetAllAlerts()?.Select(ChuyenCanhBao).ToList() ?? new List<CanhBao>();

    public CanhBao? LayCanhBao(string maCanhBao)
    {
        AlertRecord? canhBao = CanhBaoKho.Get(maCanhBao);
        return canhBao is null ? null : ChuyenCanhBao(canhBao);
    }

    public KetQuaThaoTac XacNhanCanhBao(string maCanhBao, string nguoiXuLy) =>
        CapNhatCanhBao(maCanhBao, false, "Đã xác nhận", nguoiXuLy, "xác nhận");

    public KetQuaThaoTac DanhDauDaXuLyCanhBao(string maCanhBao, string nguoiXuLy) =>
        CapNhatCanhBao(maCanhBao, true, "Đã xử lý", nguoiXuLy, "đánh dấu đã xử lý");

    public KetQuaThaoTac DongCanhBao(string maCanhBao, string nguoiXuLy) =>
        CapNhatCanhBao(maCanhBao, true, "Đã đóng", nguoiXuLy, "đóng");

    private static KetQuaThaoTac CapNhatCanhBao(
        string ma,
        bool daXuLy,
        string trangThai,
        string nguoiXuLy,
        string hanhDong)
    {
        string nguoi = string.IsNullOrWhiteSpace(nguoiXuLy) ? "admin" : nguoiXuLy.Trim();
        if (!CanhBaoKho.UpdateStatus(ma, daXuLy, trangThai, nguoi, DateTime.Now))
        {
            return KetQuaThaoTac.That("Không tìm thấy cảnh báo cần xử lý.");
        }

        GhiThaoTac($"Đã {hanhDong} cảnh báo {ma}.", nguoi, "—", "ThaoTacQuanTri");
        return KetQuaThaoTac.Dat($"Đã {hanhDong} cảnh báo {ma}.");
    }

    public IReadOnlyList<PhienHoatDongNguoiDung> LayPhienHoatDongNguoiDung()
    {
        var tenThietBi = BangDieuKhien.GetDevices()?.ToDictionary(t => t.Code, t => t.Name, StringComparer.Ordinal) ?? new Dictionary<string, string>(StringComparer.Ordinal);
        return ThietBiDoc.GetUserSessions()?.Select(t => new PhienHoatDongNguoiDung(
                t.Id,
                t.WindowsAccount,
                tenThietBi.TryGetValue(t.DeviceCode, out string? ten) ? ten : t.DeviceCode,
                t.StartedAt,
                t.EndedAt,
                t.StatusText,
                t.LockState,
                t.Duration,
                t.Active))
            .ToList() ?? new List<PhienHoatDongNguoiDung>();
    }

    public IReadOnlyList<HoatDongNguoiDung> LayHoatDongGanNhat(DateTime tu, DateTime den) =>
        ThietBiDoc.GetLatestActivities(tu, den, 200)
            .Select(ChuyenHoatDong)
            .ToList();

    public IReadOnlyList<HoatDongNguoiDung> LayLichSuHoatDong(
        string maThietBi,
        DateTime tu,
        DateTime den,
        int soDong = 500) =>
        ThietBiDoc.GetActivityHistory(maThietBi, tu, den, soDong)
            .Select(ChuyenHoatDong)
            .ToList();

    public IReadOnlyList<PhienNhapLieu> LayPhienNhapLieu(
        string? maThietBi,
        string? nguoiDung,
        DateTime tu,
        DateTime den) =>
        ThietBiDoc.GetInputSessions(maThietBi, nguoiDung, tu, den)
            ?.Select(t => new PhienNhapLieu(
                t.Id,
                t.DeviceName,
                t.UserName,
                t.StartedAt,
                t.EndedAt,
                t.EventCount,
                t.Duration,
                t.StatusText))
            .ToList() ?? new List<PhienNhapLieu>();

    public IReadOnlyList<DiemNhapLieu> LayLichSuNhapLieu(DateTime tu, DateTime den) =>
        BangDieuKhien.GetInputHistory(tu, den)
            .Select(t => new DiemNhapLieu(t.RecordedAt, t.EventCount, t.ActiveDevices))
            .ToList();

    public IReadOnlyList<NhatKyPhim> LayNhatKyPhim(
        string? maThietBi,
        DateTime tu,
        DateTime den,
        string? tuKhoa,
        int soDong = 500) =>
        ThietBiDoc.GetKeylogs(maThietBi, tu, den, tuKhoa, soDong)
            .Select(t => new NhatKyPhim(
                t.Id,
                t.DeviceName,
                t.WindowsUser,
                t.CapturedAt,
                t.WindowTitle,
                t.ProcessName,
                t.Text,
                t.KeyCount))
            .ToList();

    public IReadOnlyList<NhatKyPhimTheoThietBi> LayNhatKyPhimTheoThietBi(
        DateTime tu,
        DateTime den,
        string? tuKhoa) =>
        ThietBiDoc.GetKeylogDevices(tu, den, tuKhoa)
            .Select(t => new NhatKyPhimTheoThietBi(
                t.DeviceCode,
                t.DeviceName,
                t.WindowsUsers,
                t.SegmentCount,
                t.KeyCount,
                t.LastCapturedAt))
            .ToList();

    public IReadOnlyList<DiemOnlineOffline> LayLichSuOnlineOfflineTheoKhoang(DateTime tu, DateTime den) =>
        ThongSoKho.GetStatusHistory(tu, den)
            ?.Select(t => new DiemOnlineOffline(t.RecordedAt, t.Online, t.Offline))
            .ToList() ?? new List<DiemOnlineOffline>();

    public IReadOnlyList<ChiSoTaiNguyen> LayLichSuTaiNguyen(int soDiem) =>
        BangDieuKhien.GetRecentResources(soDiem)
            .Select(t => new ChiSoTaiNguyen(
                t.RecordedAt,
                LamTron(t.Cpu),
                LamTron(t.Ram),
                LamTron(t.Disk),
                LamTron(t.UploadMbps + t.DownloadMbps)))
            .ToList();

    public IReadOnlyList<MauTaiNguyen> LayMauTaiNguyen(
        string? maThietBi,
        string? maNhom,
        DateTime tu,
        DateTime den) =>
        ThongSoKho.Query(maThietBi, maNhom, tu, den)
            ?.Select(t => new MauTaiNguyen(
                t.RecordedAt,
                t.DeviceCode,
                LamTron(t.Cpu),
                LamTron(t.Ram),
                LamTron(t.Disk),
                LamTron(t.DiskReadMbps),
                LamTron(t.DiskWriteMbps),
                LamTron(t.UploadMbps),
                LamTron(t.DownloadMbps),
                TimeSpan.FromSeconds(t.UptimeSeconds),
                t.TemperatureC is { } nhietDo ? Math.Round(nhietDo, 1) : null))
            .ToList() ?? new List<MauTaiNguyen>();

    public IReadOnlyList<PhienXemManHinh> LayPhienXemManHinh() =>
        BangDieuKhien.GetScreenSessions().Select(ChuyenPhien).ToList();

    public KetQuaThaoTac MoPhienXemManHinh(string maThietBi, string nguoiXem)
    {
        if (Kho.ThietBi.GetDevice(maThietBi) is null)
        {
            return KetQuaThaoTac.That("Không tìm thấy thiết bị cần xem màn hình.");
        }

        string ma = Kho.GiamSat.OpenSession(maThietBi, nguoiXem);
        GhiThaoTac($"Mở phiên xem màn hình {ma} của {maThietBi}.", nguoiXem, maThietBi, "PhienChiaSeManHinh");
        return KetQuaThaoTac.Dat($"Đã mở phiên xem màn hình {ma}.");
    }

    public KetQuaThaoTac KetThucPhienXemManHinh(string maPhien, string nguoiXem)
    {
        if (!Kho.GiamSat.EndSession(maPhien, nguoiXem))
        {
            return KetQuaThaoTac.That("Không tìm thấy phiên đang chia sẻ.");
        }

        GhiThaoTac($"Kết thúc phiên xem màn hình {maPhien}.", nguoiXem, "—", "PhienChiaSeManHinh");
        return KetQuaThaoTac.Dat("Đã kết thúc phiên xem màn hình.");
    }

    public IReadOnlyList<ThongTinTienTrinh> LayTienTrinh(string maThietBi) =>
        ThietBiDoc.GetProcesses(maThietBi)
            .Select(t => new ThongTinTienTrinh(t.Name, t.Pid, LamTron(t.Cpu), LamTron(t.RamMb), t.Status))
            .ToList();

    public IReadOnlyList<ThongTinCardMang> LayCardMang(string maThietBi) =>
        ThietBiDoc.GetNetworkCards(maThietBi)
            .Select(t => new ThongTinCardMang(
                t.Name,
                t.IpAddress,
                t.MacAddress,
                LamTron(t.UploadMbps),
                LamTron(t.DownloadMbps),
                LamTron(t.TotalSentMb),
                LamTron(t.TotalReceivedMb)))
            .ToList();

    public IReadOnlyList<DiemOnlineOffline> LayLichSuOnlineOffline(int soDiem) =>
        BangDieuKhien.GetStatusHistory(soDiem)
            .Select(t => new DiemOnlineOffline(t.RecordedAt, t.Online, t.Offline))
            .ToList();

    public void LamMoi()
    {
        // Dữ liệu luôn đọc trực tiếp từ CSDL dùng chung nên không cần cache phải xoá.
    }

    public BangDuLieu LayBang(string khoaManHinh)
    {
        string khoa = (khoaManHinh ?? string.Empty).Trim().ToLowerInvariant();
        return khoa switch
        {
            "thiet-bi" or "devices" => BangThietBi(),
            "canh-bao" or "alerts" => BangCanhBao(),
            "ghep-noi" or "pairing" => BangGhepNoi(),
            "phien-man-hinh" or "screen" => BangPhienManHinh(),
            "nguoi-dung" or "users" => BangNguoiDung(),
            "nhat-ky" or "logs" => BangNhatKy(),
            "cai-dat" or "settings" => BangCaiDat(),
            "tien-trinh" or "processes" => BangTienTrinh(),
            "hoat-dong" or "activity" => BangHoatDong(),
            "nhap-lieu" or "input" => BangNhapLieu(),
            "tai-nguyen" or "resources" => BangTaiNguyen(),
            "online-offline" or "status" => BangOnlineOffline(),
            _ => BangDuLieu.Rong
        };
    }

    private BangDuLieu BangThietBi() => new(
        new[] { "Mã", "Tên thiết bị", "Địa chỉ IP", "Hệ điều hành", "Trạng thái", "CPU (%)", "RAM (%)", "Disk (%)", "Mạng (Mbps)" },
        LayThietBi().Select(t => new[]
        {
            t.Ma, t.Ten, t.DiaChiIp, t.HeDieuHanh, MoTa.TenTrangThai(t.TrangThai),
            $"{t.Cpu:0}", $"{t.Ram:0}", $"{t.Disk:0}", $"{t.Mang:0.#}"
        }).ToList());

    private BangDuLieu BangCanhBao() => new(
        new[] { "Mã", "Thiết bị", "Nội dung", "Mức độ", "Thời gian", "Trạng thái" },
        LayTatCaCanhBao().Select(t => new[]
        {
            t.Ma, t.MaThietBi, t.NoiDung, MoTa.TenMucDo(t.MucDo),
            t.ThoiGian.ToString("HH:mm dd/MM"), t.TrangThaiXuLy
        }).ToList());

    private BangDuLieu BangGhepNoi() => new(
        new[] { "Mã yêu cầu", "Tên máy", "IP", "Thời gian", "Trạng thái", "Mã thiết bị" },
        LayYeuCauGhepNoi().Select(t => new[]
        {
            t.Ma, t.TenMay, t.DiaChiIp, t.ThoiGian.ToString("HH:mm dd/MM"),
            MoTa.TenTrangThaiGhepNoi(t.TrangThai), t.MaThietBi ?? "—"
        }).ToList());

    private BangDuLieu BangPhienManHinh() => new(
        new[] { "Mã", "Thiết bị", "Người dùng", "Độ phân giải", "Bắt đầu", "Trạng thái", "Người xem" },
        LayPhienXemManHinh().Select(t => new[]
        {
            t.Ma, t.TenThietBi, t.TenNguoiDung, t.DoPhanGiai,
            t.ThoiDiemBatDau.ToString("HH:mm dd/MM"),
            MoTa.TenTrangThaiPhien(t.TrangThai), t.NguoiXem
        }).ToList());

    private BangDuLieu BangNguoiDung() => new(
        new[] { "Tên đăng nhập", "Họ và tên", "Vai trò", "Ngày tạo", "Đăng nhập gần nhất", "Trạng thái" },
        Kho.TaiKhoan.GetAll().Select(t => new[]
        {
            t.Username,
            t.FullName,
            t.Role.ToString(),
            t.CreatedAt.ToString("dd/MM/yyyy"),
            t.LastLogin?.ToString("HH:mm dd/MM/yyyy") ?? "Chưa đăng nhập",
            t.State.ToString()
        }).ToList());

    private BangDuLieu BangNhatKy() => new(
        new[] { "Thời gian", "Tài khoản", "Vai trò", "Thiết bị", "Loại sự kiện", "Kết quả", "Nội dung" },
        Kho.NhatKy.GetAll().Select(t => new[]
        {
            t.At.ToString("HH:mm:ss dd/MM"), t.Actor, t.Role ?? "—", t.DeviceCode,
            t.Category, t.Result, t.Content
        }).ToList());

    private BangDuLieu BangCaiDat()
    {
        SystemConfiguration cauHinh = Kho.CauHinh.Get();
        return new BangDuLieu(
            new[] { "Nhóm", "Khoá", "Giá trị", "Mô tả" },
            new List<string[]>
            {
                new[] { "Server", "dia-chi-ip", cauHinh.ServerAddress, "Địa chỉ IP của Server" },
                new[] { "Server", "port-data", cauHinh.DataPort.ToString(), "Cổng dữ liệu TCP" },
                new[] { "Server", "port-screen", cauHinh.ScreenPort.ToString(), "Cổng stream màn hình" },
                new[] { "Thu thập", "chu-ky-gui", $"{cauHinh.ClientSendIntervalSeconds} giây", "Chu kỳ gửi dữ liệu Client" },
                new[] { "Thu thập", "chu-ky-dashboard", $"{cauHinh.DashboardIntervalSeconds} giây", "Chu kỳ cập nhật Dashboard" },
                new[] { "Cảnh báo", "nguong-cpu", $"{cauHinh.CpuThreshold:0}%", "Ngưỡng cảnh báo CPU" },
                new[] { "Cảnh báo", "nguong-ram", $"{cauHinh.RamThreshold:0}%", "Ngưỡng cảnh báo RAM" },
                new[] { "Cảnh báo", "nguong-disk", $"{cauHinh.DiskThreshold:0}%", "Ngưỡng cảnh báo dung lượng ổ đĩa" },
                new[] { "Cảnh báo", "phut-offline", $"{cauHinh.OfflineMinutes} phút", "Thời gian xác định Offline" },
                new[] { "Bảo mật", "so-lan-sai-toi-da", cauHinh.MaxFailedLogins.ToString(), "Số lần đăng nhập sai tối đa" },
                new[] { "Bảo mật", "phut-khoa", $"{cauHinh.LockMinutes} phút", "Thời gian khoá tạm" },
                new[] { "Nhật ký", "bat-buoc", cauHinh.AccessAuditEnabled ? "Có" : "Không", "Ghi nhật ký truy cập" }
            });
    }

    private BangDuLieu BangTienTrinh()
    {
        var dong = new List<string[]>();
        foreach (ThietBiChiTiet thietBi in LayChiTietThietBi())
        {
            foreach (ThongTinTienTrinh tienTrinh in LayTienTrinh(thietBi.Ma))
            {
                dong.Add(new[]
                {
                    thietBi.Ma, tienTrinh.Ten, tienTrinh.Pid.ToString(),
                    $"{tienTrinh.Cpu:0.#}", $"{tienTrinh.RamMB:0.#}", tienTrinh.TrangThai
                });
            }
        }

        return new BangDuLieu(
            new[] { "Thiết bị", "Tiến trình", "PID", "CPU (%)", "RAM (MB)", "Trạng thái" },
            dong);
    }

    private BangDuLieu BangHoatDong() => new(
        new[] { "Thiết bị", "Tài khoản Windows", "Trạng thái", "Khoá/mở máy", "Thời lượng" },
        LayPhienHoatDongNguoiDung().Select(t => new[]
        {
            t.TenThietBi, t.TaiKhoanWindows, t.TrangThai, t.KhoaMoMay,
            $"{t.ThoiLuong.TotalMinutes:0.#} phút"
        }).ToList());

    private BangDuLieu BangNhapLieu() => new(
        new[] { "Thiết bị", "Người dùng", "Số sự kiện", "Thời lượng", "Trạng thái" },
        ThietBiDoc.GetInputSessions(null, null, DateTime.Now.AddDays(-30), DateTime.Now)
            .Select(t => new[]
            {
                t.DeviceName, t.UserName, t.EventCount.ToString(),
                $"{t.Duration.TotalMinutes:0.#} phút", t.StatusText
            }).ToList());

    private BangDuLieu BangTaiNguyen() => new(
        new[] { "Thời gian", "Thiết bị", "CPU (%)", "RAM (%)", "Disk (%)", "Upload", "Download" },
        BangDieuKhien.GetRecentResources(100).Select(t => new[]
        {
            t.RecordedAt.ToString("HH:mm:ss dd/MM"), t.DeviceCode,
            $"{t.Cpu:0.#}", $"{t.Ram:0.#}", $"{t.Disk:0.#}",
            $"{t.UploadMbps:0.#} Mbps", $"{t.DownloadMbps:0.#} Mbps"
        }).ToList());

    private BangDuLieu BangOnlineOffline() => new(
        new[] { "Thời gian", "Online", "Offline" },
        BangDieuKhien.GetStatusHistory(100)
            .Select(t => new[] { t.RecordedAt.ToString("HH:mm:ss dd/MM"), t.Online.ToString(), t.Offline.ToString() })
            .ToList());

    private static HoatDongNguoiDung ChuyenHoatDong(ActivityRecord t) => new(
        t.Id,
        t.DeviceCode,
        t.DeviceName,
        t.WindowsUser,
        t.ObservedAt,
        t.ProcessName,
        t.WindowTitle,
        t.IdleSeconds);

    private static ThietBiChiTiet ChuyenChiTiet(DeviceDetail t)
    {
        ResourceSample? mau = ThongSoKho
            .Query(t.Code, null, DateTime.Now.AddDays(-1), DateTime.Now, 1)
            .FirstOrDefault();

        double ram = mau?.Ram ?? 0;
        return new ThietBiChiTiet(
            t.Code,
            t.DisplayName,
            t.MachineName,
            t.WindowsUser,
            t.IpAddress,
            t.OsName,
            ChuyenTrangThai(t.State),
            t.Allowed,
            t.GroupCode,
            t.LastSeen,
            t.CpuName,
            t.CpuCores,
            t.CpuThreads,
            t.CpuSpeedGhz,
            t.RamTotalGb,
            t.RamTotalGb > 0 ? Math.Round(t.RamTotalGb * ram / 100D, 1) : 0,
            t.Disks.Select(o => new ThongTinODia(o.Name, o.TotalGb, o.UsedGb)).ToList(),
            t.GpuName,
            t.GpuMemoryMb,
            t.OsVersion,
            t.OsArch,
            t.OsInstallDate,
            t.Resolution,
            t.MonitorCount,
            t.NetworkAdapter,
            t.Peripherals,
            t.SendHistory.Select(h => new LichSuGuiDuLieu(
                h.Time, h.Success, h.Cpu, h.Ram, h.Content)).ToList(),
            t.AlertHistory.Select(ChuyenCanhBao).ToList());
    }

    private static CanhBao ChuyenCanhBao(AlertRecord t) => new(
        t.Code,
        t.DeviceCode,
        t.Content,
        ChuyenMucDo(t.Severity),
        t.CreatedAt,
        t.IsProcessed,
        t.Source,
        t.Type,
        t.ObservedValue,
        t.Reason,
        t.Snapshot,
        t.Timeline.Select(d => d.Content).ToList(),
        t.StatusText,
        t.ProcessedAt,
        t.ProcessedBy);

    private static PhienXemManHinh ChuyenPhien(ScreenSessionRecord t) => new(
        t.Id,
        t.DeviceCode,
        t.DeviceName,
        t.UserName,
        t.Resolution,
        t.StartedAt,
        t.EndedAt,
        t.State == ScreenSessionState.Sharing
            ? TrangThaiPhienManHinh.DangChiaSe
            : TrangThaiPhienManHinh.DaKetThuc,
        t.Viewer);

    private static TrangThaiThietBi ChuyenTrangThai(DeviceState trangThai) => trangThai switch
    {
        DeviceState.Online => TrangThaiThietBi.Online,
        DeviceState.Warning => TrangThaiThietBi.CanhBao,
        _ => TrangThaiThietBi.Offline
    };

    private static MucDoCanhBao ChuyenMucDo(AlertSeverity mucDo) => mucDo switch
    {
        AlertSeverity.Information => MucDoCanhBao.ThongTin,
        AlertSeverity.Critical => MucDoCanhBao.NghiemTrong,
        _ => MucDoCanhBao.CanhBao
    };

    private static TrangThaiGhepNoi ChuyenTrangThai(PairingState trangThai) => trangThai switch
    {
        PairingState.Approved => TrangThaiGhepNoi.DaDuyet,
        PairingState.Rejected => TrangThaiGhepNoi.TuChoi,
        PairingState.Revoked => TrangThaiGhepNoi.DaThuHoi,
        _ => TrangThaiGhepNoi.ChoDuyet
    };

    private static double LamTron(double giaTri) => Math.Round(double.IsFinite(giaTri) ? giaTri : 0, 1);

    private static void GhiThaoTac(
        string noiDung,
        string nguoiThucHien,
        string? thietBi,
        string nhom) =>
        KhoDichVuDungChung.GhiThaoTac(noiDung, nguoiThucHien, null, thietBi, nhom, "Thành công");
}
