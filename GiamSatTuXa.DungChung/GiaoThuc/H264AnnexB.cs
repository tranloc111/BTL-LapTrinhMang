using System.Runtime.CompilerServices;

namespace GiamSatTuXa.DungChung.GiaoThuc;

/// <summary>Tách access unit theo AUD (NAL 9); mỗi gói chứa đủ một khung H.264.</summary>
public static class H264AnnexB
{
    public const string Codec = "h264-annexb";

    public static bool LaKhungKhoa(ReadOnlySpan<byte> khung) => CoNal(khung, 5);

    public static bool CoNal(ReadOnlySpan<byte> khung, int loai)
    {
        for (int i = 0; i + 3 < khung.Length; i++)
        {
            int dau = DoDaiDau(khung, i);
            if (dau > 0 && i + dau < khung.Length && (khung[i + dau] & 31) == loai)
                return true;
        }
        return false;
    }

    public static async IAsyncEnumerable<byte[]> DocKhungAsync(
        Stream luong, [EnumeratorCancellation] CancellationToken huyBo = default)
    {
        byte[] boDem = new byte[64 * 1024];
        using var khung = new MemoryStream();
        int soKhong = 0;
        bool choLoai = false;
        bool daCoAud = false;
        while (true)
        {
            int doc = await luong.ReadAsync(boDem, huyBo).ConfigureAwait(false);
            if (doc == 0) break;
            for (int i = 0; i < doc; i++)
            {
                byte b = boDem[i];
                if (choLoai)
                {
                    if ((b & 31) == 9)
                    {
                        // Start code đã ghi ở cuối khung trước: chuyển sang đầu khung sau.
                        int dau = (int)khung.Length - (soKhong + 1);
                        if (daCoAud && dau > 0)
                        {
                            byte[] dayDu = khung.GetBuffer().AsSpan(0, dau).ToArray();
                            khung.SetLength(0);
                            for (int z = 0; z < soKhong; z++) khung.WriteByte(0);
                            khung.WriteByte(1);
                            yield return dayDu;
                        }
                        daCoAud = true;
                    }
                    choLoai = false;
                    soKhong = 0;
                }
                else if (b == 1 && soKhong >= 2)
                {
                    choLoai = true;
                }
                else
                {
                    soKhong = b == 0 ? soKhong + 1 : 0;
                }
                khung.WriteByte(b);
                if (khung.Length > XuLyGoiTinTcp.KichThuocToiDaAnh)
                    throw new InvalidDataException("Khung H.264 quá lớn hoặc thiếu AUD.");
            }
        }
        if (daCoAud && khung.Length > 0) yield return khung.ToArray();
    }

    private static int DoDaiDau(ReadOnlySpan<byte> data, int i)
    {
        if (data[i] != 0 || data[i + 1] != 0) return 0;
        if (data[i + 2] == 1) return 3;
        return i + 4 < data.Length && data[i + 2] == 0 && data[i + 3] == 1 ? 4 : 0;
    }
}
