using System.Collections.Concurrent;
using System.Threading.Channels;
using GiamSatTuXa.DungChung.GiaoThuc;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.MayChu.Networking;

/// <summary>Chuyển tiếp khung trong RAM. H.264 phải đợi IDR khi mới xem hoặc mất khung tham chiếu.</summary>
public sealed class TrungTamKhungManHinh
{
    private readonly ConcurrentDictionary<string, PhienPhat> _phien = new(StringComparer.Ordinal);

    public sealed class DangKyXem
    {
        /// <summary>
        /// Hàng đợi tới người xem. Để sâu (16) cho phép UI bận vài chục mili giây
        /// mà không phải đồng bộ lại bằng IDR; vẫn TryWrite nên không bao giờ chặn.
        /// </summary>
        public Channel<byte[]> Kenh { get; } = Channel.CreateBounded<byte[]>(new BoundedChannelOptions(16)
        {
            FullMode = BoundedChannelFullMode.Wait, SingleReader = false
        });
        internal bool ChoKhungKhoa { get; set; }
    }

    public sealed class PhienPhat
    {
        public ThongDiep DinhDang { get; }
        private readonly List<DangKyXem> _nghe = new();
        private readonly CancellationTokenSource _dung = new();
        internal CancellationToken KetThuc { get; }
        private bool _daDong;

        internal PhienPhat(ThongDiep dinhDang)
        {
            DinhDang = dinhDang;
            KetThuc = _dung.Token;
        }

        public DangKyXem DangKy()
        {
            var nghe = new DangKyXem { ChoKhungKhoa = DinhDang.CodecManHinh == H264AnnexB.Codec };
            lock (_nghe)
            {
                if (_daDong) nghe.Kenh.Writer.TryComplete();
                else _nghe.Add(nghe);
            }
            return nghe;
        }

        public void Gui(byte[] khung)
        {
            bool h264 = DinhDang.CodecManHinh == H264AnnexB.Codec;
            bool khoa = !h264 || H264AnnexB.LaKhungKhoa(khung);
            lock (_nghe)
            {
                foreach (DangKyXem nghe in _nghe)
                {
                    if (nghe.ChoKhungKhoa && !khoa) continue;
                    if (!nghe.Kenh.Writer.TryWrite(khung))
                    {
                        // Không bỏ tùy ý P-frame: bỏ hàng đợi và đồng bộ lại ở IDR tiếp theo.
                        while (nghe.Kenh.Reader.TryRead(out _)) { }
                        nghe.ChoKhungKhoa = h264;
                        if (!khoa) continue;
                        nghe.Kenh.Writer.TryWrite(khung);
                    }
                    nghe.ChoKhungKhoa = false;
                }
            }
        }

        public void HuyDangKy(DangKyXem nghe)
        {
            lock (_nghe) _nghe.Remove(nghe);
            nghe.Kenh.Writer.TryComplete();
        }

        internal void Dong()
        {
            lock (_nghe)
            {
                if (_daDong) return;
                _daDong = true;
                foreach (DangKyXem nghe in _nghe)
                {
                    while (nghe.Kenh.Reader.TryRead(out _)) { }
                    nghe.Kenh.Writer.TryComplete();
                }
                _nghe.Clear();
            }
            // Đánh thức cả lệnh đọc đang chờ ở cổng màn hình, kể cả khi không còn khung mới.
            _dung.Cancel();
            _dung.Dispose();
        }
    }

    public PhienPhat BatDau(string maThietBi, ThongDiep dinhDang)
    {
        var moi = new PhienPhat(dinhDang);
        _phien.AddOrUpdate(maThietBi, moi, (_, cu) => { cu.Dong(); return moi; });
        return moi;
    }

    public PhienPhat? Tim(string maThietBi) => _phien.GetValueOrDefault(maThietBi);

    public bool KetThuc(string maThietBi, PhienPhat phien)
    {
        bool daXoa = ((ICollection<KeyValuePair<string, PhienPhat>>)_phien)
            .Remove(new KeyValuePair<string, PhienPhat>(maThietBi, phien));
        phien.Dong();
        return daXoa;
    }
}
