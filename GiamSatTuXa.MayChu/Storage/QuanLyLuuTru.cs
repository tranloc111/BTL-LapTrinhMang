using GiamSatTuXa.DungChung.DichVu;
using GiamSatTuXa.DungChung.Kho;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.MayChu.Storage;

/// <summary>
/// Quản lý vòng đời dữ liệu phía Server: nhịp tim, ảnh chụp trạng thái hệ thống,
/// xác định thiết bị Offline và dọn dữ liệu quá hạn.
/// </summary>
public sealed class QuanLyLuuTru
{
    private readonly KhoDuLieu _kho;
    private readonly TelemetryIngestionService _xuLy;
    private readonly DateTime _khoiDong = DateTime.Now;

    public QuanLyLuuTru(KhoDuLieu kho)
    {
        _kho = kho;
        _xuLy = new TelemetryIngestionService(kho.ThietBi, kho.GiamSat, kho.GiamSat, kho.GiamSat);
    }

    public void GhiNhipTim(string diaChi, int congDuLieu, int congManHinh, string phienBan)
    {
        _kho.GiamSat.Heartbeat(_khoiDong, DateTime.Now, phienBan, diaChi, congDuLieu, congManHinh);
    }

    public IReadOnlyList<string> XacDinhOffline(SystemConfiguration cauHinh)
    {
        DateTime nguong = DateTime.Now.AddMinutes(-Math.Clamp(cauHinh.OfflineMinutes, 1, 1440));
        IReadOnlyList<string> ds = _kho.ThietBi.MarkOffline(nguong);

        // Máy mới duyệt vẫn là Offline nếu hình đến trước gói dữ liệu đầu tiên.
        // Chỉ dọn phiên còn treo sau ngưỡng heartbeat, trừ khi đã thu hồi quyền.
        _kho.GiamSat.EndSharingSessionsOfOfflineDevices(nguong);

        if (ds.Count > 0)
        {
            _kho.GiamSat.EndSharingSessions(ds);
            _xuLy.TaoCanhBaoOffline(ds, DateTime.Now);
        }

        return ds;
    }

    public bool GhiNgatKetNoi(string maThietBi)
    {
        if (!_kho.ThietBi.MarkDisconnected(maThietBi))
        {
            return false;
        }

        _kho.GiamSat.EndSharingSessions([maThietBi]);
        _xuLy.TaoCanhBaoOffline(new[] { maThietBi }, DateTime.Now);
        return true;
    }

    public DashboardStatistics GhiAnhTrangThai()
    {
        IReadOnlyList<DeviceSummary> thietBi = _kho.ThietBi.GetDevices();
        int online = thietBi.Count(t => t.State == DeviceState.Online);
        int warning = thietBi.Count(t => t.State == DeviceState.Warning);
        int offline = thietBi.Count - online - warning;
        _kho.ThietBi.InsertStatusPoint(DateTime.Now, online, offline, warning);
        int chuaXuLy = ((IAlertRepository)_kho.GiamSat).GetAll().Count(c => !c.IsProcessed);
        int phien = _kho.GiamSat.GetSessions().Count(p => p.State == ScreenSessionState.Sharing);
        return new DashboardStatistics(thietBi.Count, online, offline, warning, chuaXuLy, phien);
    }

    public void DonDep(SystemConfiguration cauHinh)
    {
        DateTime thongSo = DateTime.Now.AddDays(-Math.Clamp(cauHinh.KeepResourcesDays, 1, 3650));
        DateTime canhBao = DateTime.Now.AddDays(-Math.Clamp(cauHinh.KeepResourcesDays, 1, 3650));
        DateTime nhatKy = DateTime.Now.AddDays(-Math.Clamp(cauHinh.KeepLogsDays, 1, 3650));
        DateTime manHinh = DateTime.Now.AddDays(-Math.Clamp(cauHinh.KeepScreenDays, 1, 3650));
        DateTime nhapLieu = DateTime.Now.AddDays(-Math.Clamp(cauHinh.KeepInputDays, 1, 3650));
        _kho.ThietBi.Cleanup(thongSo, canhBao);
        _kho.NhatKy.Cleanup(nhatKy);
        ((IScreenRepository)_kho.GiamSat).Cleanup(manHinh);
        ((IActivityRepository)_kho.GiamSat).CleanupKeylogs(nhapLieu);
        ((IActivityRepository)_kho.GiamSat).CleanupActivities(nhapLieu);
    }
}
