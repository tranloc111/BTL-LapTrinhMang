using GiamSatTuXa.DungChung.DichVu;
using GiamSatTuXa.DungChung.Kho;
using GiamSatTuXa.DungChung.MoHinh;
using GiamSatTuXa.MayChu.NhatKy;

namespace GiamSatTuXa.MayChu.Ingestion;

/// <summary>Kiểm tra token và chuyển telemetry đã chuẩn hoá cho tầng ghi dữ liệu.</summary>
public sealed class DichVuThuThap
{
    private readonly ITelemetryRepository _thongSo;
    private readonly IDeviceRepository _thietBi;
    private readonly IPairingRepository _ghepNoi;
    private readonly IConfigRepository _cauHinh;
    private readonly TelemetryIngestionService _xuLy;
    private readonly GhiNhatKyMayChu _nhatKy;

    public DichVuThuThap(
        ITelemetryRepository thongSo,
        IDeviceRepository thietBi,
        IPairingRepository ghepNoi,
        IConfigRepository cauHinh,
        IActivityRepository hoatDong,
        IAlertRepository canhBao,
        GhiNhatKyMayChu nhatKy)
    {
        _thongSo = thongSo;
        _thietBi = thietBi;
        _ghepNoi = ghepNoi;
        _cauHinh = cauHinh;
        _xuLy = new TelemetryIngestionService(thietBi, thongSo, canhBao, hoatDong);
        _nhatKy = nhatKy;
    }

    public ThongDiep XuLy(ThongDiep goiTin, string diaChiTuXa)
    {
        if (string.IsNullOrWhiteSpace(goiTin.Token))
        {
            return That("Thiếu token xác thực thiết bị.");
        }

        if (goiTin.ThongSo is null)
        {
            return That("Gói tin không chứa dữ liệu thông số.");
        }

        string token = goiTin.Token.Trim();
        string? maThietBi = _thietBi.FindDeviceCodeByToken(token);

        if (maThietBi is null)
        {
            PairingRequestRecord? phep = _ghepNoi.FindByToken(token);
            if (phep is null || phep.State != PairingState.Approved)
            {
                // Token không còn hiệu lực (DB reset/thay đổi): báo "revoked" để Client
                // tự xóa GUID/token cục bộ và gửi yêu cầu ghép nối lại thay vì kẹt vĩnh viễn.
                return That("Token không hợp lệ hoặc thiết bị chưa được duyệt.", "revoked");
            }

            maThietBi = phep.DeviceCode;
        }

        if (string.IsNullOrWhiteSpace(maThietBi) || !_thietBi.IsAllowed(maThietBi))
        {
            return That("Thiết bị đã bị thu hồi quyền giám sát.", "revoked");
        }

        SystemConfiguration cauHinh = _cauHinh.Get();
        try
        {
            IngestionResult ketQua = _xuLy.XuLy(maThietBi, goiTin.ThongSo, cauHinh, diaChiTuXa);
            return new ThongDiep
            {
                Loai = LoaiThongDiep.PhanHoi,
                ThanhCong = ketQua.Accepted,
                DeviceCode = maThietBi,
                ChuKyGuiGiay = Math.Clamp(cauHinh.ClientSendIntervalSeconds, 1, 3600),
                NguongCpu = cauHinh.CpuThreshold,
                NguongRam = cauHinh.RamThreshold,
                NguongDisk = cauHinh.DiskThreshold,
                ThongBao = ketQua.AlertsCreated > 0
                    ? $"{ketQua.Message} Đã tạo {ketQua.AlertsCreated} cảnh báo."
                    : ketQua.Message
            };
        }
        catch (Exception loi)
        {
            _nhatKy.Loi($"Ghi telemetry cho thiết bị {maThietBi} thất bại.", loi, "Thu thập", maThietBi);
            return That("Máy chủ không ghi được dữ liệu telemetry.");
        }
    }

    private static ThongDiep That(string thongBao, string? trangThai = null) => new()
    {
        Loai = LoaiThongDiep.PhanHoi,
        ThanhCong = false,
        TrangThai = trangThai,
        ThongBao = thongBao
    };
}
