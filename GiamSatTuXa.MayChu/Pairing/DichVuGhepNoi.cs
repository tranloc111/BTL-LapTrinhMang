using GiamSatTuXa.DungChung.Kho;
using GiamSatTuXa.DungChung.MoHinh;
using GiamSatTuXa.MayChu.NhatKy;

namespace GiamSatTuXa.MayChu.Pairing;

/// <summary>
/// Xử lý yêu cầu ghép nối theo quy trình: thiết bị vào hàng chờ, Admin duyệt trên Dashboard,
/// Server cấp GUID nội bộ và trả token cho thiết bị ở lần hỏi trạng thái kế tiếp.
/// </summary>
public sealed class DichVuGhepNoi
{
    private readonly IPairingRepository _yeuCau;
    private readonly IDeviceRepository _thietBi;
    private readonly IConfigRepository _cauHinh;
    private readonly GhiNhatKyMayChu _nhatKy;

    public DichVuGhepNoi(
        IPairingRepository yeuCau,
        IDeviceRepository thietBi,
        IConfigRepository cauHinh,
        GhiNhatKyMayChu nhatKy)
    {
        _yeuCau = yeuCau;
        _thietBi = thietBi;
        _cauHinh = cauHinh;
        _nhatKy = nhatKy;
    }

    public ThongDiep XuLy(ThongDiep goiTin, string diaChiTuXa)
    {
        ThongTinDangKy? dangKy = goiTin.DangKy;
        if (dangKy is null || string.IsNullOrWhiteSpace(dangKy.MachineCode))
        {
            return new ThongDiep
            {
                Loai = LoaiThongDiep.GhepNoiTrangThai,
                ThanhCong = false,
                TrangThai = "error",
                ThongBao = "Thiếu mã máy (MachineCode) khi yêu cầu ghép nối."
            };
        }

        dangKy.MachineCode = dangKy.MachineCode.Trim();
        dangKy.MachineName = string.IsNullOrWhiteSpace(dangKy.MachineName)
            ? dangKy.MachineCode
            : dangKy.MachineName.Trim();
        string diaChi = string.IsNullOrWhiteSpace(diaChiTuXa) ? dangKy.IpAddress : diaChiTuXa;
        dangKy.IpAddress = diaChi;

        PairingRequestRecord? yeuCau = null;
        if (!string.IsNullOrWhiteSpace(goiTin.MaYeuCau))
        {
            yeuCau = _yeuCau.Get(goiTin.MaYeuCau);
            // Mã yêu cầu chỉ hợp lệ với máy đã tạo ra nó: kẻ khác biết MaYeuCau
            // không thể dùng để lấy pairing token của máy đó.
            if (yeuCau is not null
                && !string.Equals(yeuCau.MachineCode, dangKy.MachineCode, StringComparison.Ordinal))
            {
                _nhatKy.CanhBao(
                    $"Bỏ qua MaYeuCau {goiTin.MaYeuCau} không thuộc về máy {dangKy.MachineCode}.",
                    "Ghép nối",
                    dangKy.MachineCode);
                yeuCau = null;
            }
        }

        bool moiTao = false;
        if (yeuCau is null)
        {
            PairingRequestRecord? ganNhat = _yeuCau.GetLatestByMachine(dangKy.MachineCode);
            if (ganNhat is not null &&
                (ganNhat.State == PairingState.Pending || ganNhat.State == PairingState.Approved))
            {
                yeuCau = ganNhat;
            }
            else
            {
                yeuCau = _yeuCau.CreatePending(
                    dangKy.MachineCode,
                    dangKy.MachineName,
                    diaChi,
                    dangKy.OsName,
                    dangKy.OsVersion,
                    dangKy.WindowsUser);
                moiTao = true;
            }
        }

        if (moiTao)
        {
            _nhatKy.SuKienQuanTri(
                $"Thiết bị {dangKy.MachineName} ({dangKy.MachineCode}) gửi yêu cầu ghép nối từ {diaChi}.",
                "Ghép nối",
                "client",
                "Client",
                dangKy.MachineCode,
                "GhepNoiThietBi");
        }

        SystemConfiguration cauHinh = _cauHinh.Get();

        switch (yeuCau.State)
        {
            case PairingState.Pending:
                return new ThongDiep
                {
                    Loai = LoaiThongDiep.GhepNoiTrangThai,
                    MaYeuCau = yeuCau.Id,
                    ThanhCong = true,
                    TrangThai = "pending",
                    ChuKyGuiGiay = Math.Clamp(cauHinh.ClientSendIntervalSeconds, 1, 3600),
                    NguongCpu = cauHinh.CpuThreshold,
                    NguongRam = cauHinh.RamThreshold,
                    NguongDisk = cauHinh.DiskThreshold,
                    ThongBao = "Thiết bị đang chờ quản trị viên duyệt ghép nối."
                };

            case PairingState.Approved:
                if (string.IsNullOrWhiteSpace(yeuCau.DeviceCode) || string.IsNullOrWhiteSpace(yeuCau.PairingToken))
                {
                    return new ThongDiep
                    {
                        Loai = LoaiThongDiep.GhepNoiTrangThai,
                        MaYeuCau = yeuCau.Id,
                        ThanhCong = false,
                        TrangThai = "error",
                        ThongBao = "Yêu cầu đã duyệt nhưng thiếu mã thiết bị/token."
                    };
                }

                if (!_thietBi.IsAllowed(yeuCau.DeviceCode))
                {
                    // Hai trường hợp đều trả "revoked" để Client tự xóa GUID/token và ghép
                    // lại, nhưng phải log rõ thì mới chẩn đoán được: (a) allowed=0 là chủ
                    // đích thu hồi; (b) thiếu row trong devices nghĩa là record Approved
                    // không đi qua PheDuyetGhepNoi/EnsureApprovedDevice (duyệt tay ngoài luồng).
                    bool coRowThietBi = _thietBi.FindDeviceCodeByMachineCode(yeuCau.MachineCode) is not null;
                    _nhatKy.CanhBao(
                        coRowThietBi
                            ? $"Yêu cầu {yeuCau.Id} đã duyệt nhưng thiết bị {yeuCau.DeviceCode} đang bị thu hồi quyền (allowed=0)."
                            : $"Yêu cầu {yeuCau.Id} đã duyệt nhưng thiếu row devices cho máy {yeuCau.MachineCode} " +
                              "(duyệt ghép nối không qua EnsureApprovedDevice).",
                        "Ghép nối",
                        yeuCau.DeviceCode);

                    return new ThongDiep
                    {
                        Loai = LoaiThongDiep.GhepNoiTrangThai,
                        MaYeuCau = yeuCau.Id,
                        DeviceCode = yeuCau.DeviceCode,
                        ThanhCong = false,
                        TrangThai = "revoked",
                        ThongBao = coRowThietBi
                            ? "Quyền giám sát của thiết bị đã bị thu hồi."
                            : "Dữ liệu ghép nối chưa hoàn chỉnh, vui lòng duyệt lại thiết bị."
                    };
                }

                return new ThongDiep
                {
                    Loai = LoaiThongDiep.GhepNoiTrangThai,
                    MaYeuCau = yeuCau.Id,
                    DeviceCode = yeuCau.DeviceCode,
                    Token = yeuCau.PairingToken,
                    ThanhCong = true,
                    TrangThai = "approved",
                    ChuKyGuiGiay = Math.Clamp(cauHinh.ClientSendIntervalSeconds, 1, 3600),
                    NguongCpu = cauHinh.CpuThreshold,
                    NguongRam = cauHinh.RamThreshold,
                    NguongDisk = cauHinh.DiskThreshold,
                    ThongBao = "Thiết bị đã được duyệt ghép nối."
                };

            case PairingState.Rejected:
                return new ThongDiep
                {
                    Loai = LoaiThongDiep.GhepNoiTrangThai,
                    MaYeuCau = yeuCau.Id,
                    ThanhCong = false,
                    TrangThai = "rejected",
                    ThongBao = "Yêu cầu ghép nối đã bị từ chối."
                };

            default:
                return new ThongDiep
                {
                    Loai = LoaiThongDiep.GhepNoiTrangThai,
                    MaYeuCau = yeuCau.Id,
                    ThanhCong = false,
                    TrangThai = "revoked",
                    ThongBao = "Quyền giám sát của thiết bị đã bị thu hồi."
                };
        }
    }
}
