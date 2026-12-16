namespace GiamSatTuXa.MayKhach.Networking;

/// <summary>
/// Bộ điều tiết chế độ video thích ứng: giữ 60 FPS khi máy/mạng đủ nhanh; nếu phát hiện
/// tải cao (CPU/RAM) hoặc gửi khung chậm kéo dài thì tự chuyển 30 FPS; khi điều kiện
/// tốt trở lại trong thời gian dài thì nâng lại 60 FPS (có trễ để tránh dao động).
/// </summary>
public sealed class DieuTietFps
{
    private static readonly TimeSpan ThoiGianXauDeHa = TimeSpan.FromSeconds(3);
    private static readonly TimeSpan ThoiGianTotDeNang = TimeSpan.FromSeconds(15);

    private readonly double _nguongGuiXauMs;
    private readonly double _nguongGuiTotMs;
    private readonly double _nguongCpuXau;
    private readonly double _nguongRamXau;
    private readonly double _nguongCpuTot;
    private readonly double _nguongRamTot;

    private DateTime? _batDauXau;
    private DateTime? _batDauTot;
    private CheDoVideo _cheDo = CheDoVideo.Cao;

    public DieuTietFps(
        double nguongGuiXauMs = 80,
        double nguongGuiTotMs = 40,
        double nguongCpuXau = 85,
        double nguongRamXau = 90,
        double nguongCpuTot = 75,
        double nguongRamTot = 85)
    {
        _nguongGuiXauMs = nguongGuiXauMs;
        _nguongGuiTotMs = nguongGuiTotMs;
        _nguongCpuXau = nguongCpuXau;
        _nguongRamXau = nguongRamXau;
        _nguongCpuTot = nguongCpuTot;
        _nguongRamTot = nguongRamTot;
    }

    public CheDoVideo CheDo => _cheDo;

    /// <summary>Đặt lại chế độ đang dùng và xóa bộ đếm (ví dụ khi không mở được chế độ mới).</summary>
    public void DatLai(CheDoVideo cheDo)
    {
        _cheDo = cheDo;
        _batDauXau = null;
        _batDauTot = null;
    }

    /// <summary>Cập nhật một mẫu (thời gian gửi khung, CPU%, RAM%) và trả về chế độ sau đánh giá.</summary>
    public CheDoVideo DanhGia(DateTime now, double guiMs, double cpu, double ram)
    {
        bool xau = guiMs >= _nguongGuiXauMs || cpu >= _nguongCpuXau || ram >= _nguongRamXau;
        bool tot = guiMs <= _nguongGuiTotMs && cpu <= _nguongCpuTot && ram <= _nguongRamTot;

        if (_cheDo == CheDoVideo.Cao)
        {
            if (xau)
            {
                _batDauXau ??= now;
                if (now - _batDauXau.Value >= ThoiGianXauDeHa)
                {
                    _cheDo = CheDoVideo.TietKiem;
                    _batDauXau = null;
                    _batDauTot = null;
                }
            }
            else
            {
                _batDauXau = null;
            }
        }
        else
        {
            if (tot)
            {
                _batDauTot ??= now;
                if (now - _batDauTot.Value >= ThoiGianTotDeNang)
                {
                    _cheDo = CheDoVideo.Cao;
                    _batDauTot = null;
                    _batDauXau = null;
                }
            }
            else
            {
                _batDauTot = null;
            }
        }

        return _cheDo;
    }
}
