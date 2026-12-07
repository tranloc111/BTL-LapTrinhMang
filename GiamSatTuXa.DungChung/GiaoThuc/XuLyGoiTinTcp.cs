using System.Buffers.Binary;
using System.Text;
using System.Text.Json;

namespace GiamSatTuXa.DungChung.GiaoThuc;

/// <summary>
/// Khung truyền TCP dùng chung: [4 byte độ dài big-endian][payload].
/// Cổng dữ liệu dùng payload JSON, cổng màn hình dùng payload JPEG.
/// </summary>
public static class XuLyGoiTinTcp
{
    public const int KichThuocToiDaJson = 16 * 1024 * 1024;
    public const int KichThuocToiDaAnh = 8 * 1024 * 1024;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = null
    };

    public static async Task GuiJsonAsync<T>(
        Stream luongDuLieu,
        T duLieu,
        CancellationToken huyBo = default)
    {
        string chuoiJson = JsonSerializer.Serialize(duLieu, JsonOptions);
        byte[] mangDuLieu = Encoding.UTF8.GetBytes(chuoiJson);
        await GuiKhungNhiPhanAsync(luongDuLieu, mangDuLieu, huyBo).ConfigureAwait(false);
    }

    public static async Task<T?> NhanJsonAsync<T>(
        Stream luongDuLieu,
        CancellationToken huyBo = default)
    {
        byte[]? mangDuLieu = await NhanKhungNhiPhanAsync(luongDuLieu, KichThuocToiDaJson, huyBo)
            .ConfigureAwait(false);

        if (mangDuLieu is null)
        {
            return default;
        }

        string chuoiJson = Encoding.UTF8.GetString(mangDuLieu);
        return JsonSerializer.Deserialize<T>(chuoiJson, JsonOptions);
    }

    public static async Task GuiKhungNhiPhanAsync(
        Stream luongDuLieu,
        ReadOnlyMemory<byte> duLieu,
        CancellationToken huyBo = default)
    {
        byte[] doDaiDauGoi = new byte[4];
        BinaryPrimitives.WriteInt32BigEndian(doDaiDauGoi, duLieu.Length);
        await luongDuLieu.WriteAsync(doDaiDauGoi, huyBo).ConfigureAwait(false);
        await luongDuLieu.WriteAsync(duLieu, huyBo).ConfigureAwait(false);
        await luongDuLieu.FlushAsync(huyBo).ConfigureAwait(false);
    }

    public static async Task<byte[]?> NhanKhungNhiPhanAsync(
        Stream luongDuLieu,
        int kichThuocToiDa,
        CancellationToken huyBo = default)
    {
        byte[] doDaiDauGoi = new byte[4];
        if (!await DocDuSoByteAsync(luongDuLieu, doDaiDauGoi, huyBo).ConfigureAwait(false))
        {
            return null;
        }

        int kichThuocGoi = BinaryPrimitives.ReadInt32BigEndian(doDaiDauGoi);
        if (kichThuocGoi <= 0 || kichThuocGoi > kichThuocToiDa)
        {
            throw new InvalidDataException($"Kích thước gói tin không hợp lệ: {kichThuocGoi} byte.");
        }

        byte[] mangDuLieu = new byte[kichThuocGoi];
        if (!await DocDuSoByteAsync(luongDuLieu, mangDuLieu, huyBo).ConfigureAwait(false))
        {
            return null;
        }

        return mangDuLieu;
    }

    private static async Task<bool> DocDuSoByteAsync(
        Stream luongDuLieu,
        byte[] boDem,
        CancellationToken huyBo)
    {
        int tongDaDoc = 0;
        while (tongDaDoc < boDem.Length)
        {
            int soByteDocDuoc = await luongDuLieu
                .ReadAsync(boDem.AsMemory(tongDaDoc, boDem.Length - tongDaDoc), huyBo)
                .ConfigureAwait(false);

            if (soByteDocDuoc == 0)
            {
                return false;
            }

            tongDaDoc += soByteDocDuoc;
        }

        return true;
    }
}
