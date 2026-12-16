namespace GiamSatTuXa.MayKhach.Networking;

public enum LoaiTrangThai
{
    DangKetNoi,
    DangChoDuyet,
    DaKetNoi,
    KetNoiThatBai,
    DaNgat,
    DangMoChiaSe,
    DangGiamSatManHinh,
    KetThucGiamSat,

    /// <summary>Mới khởi động, chưa bấm Kết nối (khác với DangChoDuyet = đã gửi yêu cầu).</summary>
    ChuaKetNoi,

    /// <summary>
    /// Lỗi stream màn hình (cổng 9101). KHÔNG phải lỗi kết nối dữ liệu (9100):
    /// không đổi tiêu đề, không bật lại nút Kết nối, chỉ cập nhật chi tiết/footer.
    /// </summary>
    LoiManHinh,

    /// <summary>
    /// Một Collector lỗi. Agent vẫn chạy và kết nối vẫn ổn định — chỉ một nguồn
    /// dữ liệu bị gián đoạn, vì vậy không được hiển thị thành "Kết nối thất bại".
    /// </summary>
    LoiCollector
}

public sealed class TrangThaiEventArgs : EventArgs
{
    public TrangThaiEventArgs(LoaiTrangThai loai, string thongBao)
    {
        Loai = loai;
        ThongBao = thongBao;
    }

    public LoaiTrangThai Loai { get; }

    public string ThongBao { get; }
}
