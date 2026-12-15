using GiamSatTuXa.DungChung.DichVu;
using GiamSatTuXa.DungChung.DuLieu;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.QuanTri.Services;

public enum KetQuaDangNhap
{
    ThanhCong,
    SaiThongTin,
    LoiKetNoi,
    DangBiKhoa,
    TaiKhoanBiKhoa
}

public sealed record KetQuaXacThuc(KetQuaDangNhap KetQua, PhienNguoiDung? Phien = null, int GiayConLai = 0);

public sealed record KetQuaDoiMatKhau(bool ThanhCong, string ThongDiep);

public interface IDichVuXacThuc
{
    bool GiaLapLoiKetNoi { get; set; }

    int SoLanSaiLienTiep { get; }

    TimeSpan ThoiGianKhoaConLai { get; }

    Task<KetQuaXacThuc> DangNhapAsync(string tenDangNhap, string matKhau, CancellationToken huy = default);

    Task<KetQuaDoiMatKhau> DoiMatKhauAsync(
        string tenDangNhap,
        string matKhauCu,
        string matKhauMoi,
        CancellationToken huy = default);
}

/// <summary>
/// Xác thực bằng tài khoản trong CSDL dùng chung. Khoá theo TỪNG tài khoản,
/// số lần sai và thời gian khoá được lưu vào bảng login_attempts (không mất khi đổi mật khẩu).
/// </summary>
public sealed class DichVuXacThuc : IDichVuXacThuc
{
    private string? _tenDangNhapCuoi;

    public bool GiaLapLoiKetNoi { get; set; }

    public int SoLanSaiLienTiep =>
        _tenDangNhapCuoi is null
            ? 0
            : Kho.TaiKhoan.GetLoginAttempt(_tenDangNhapCuoi)?.FailedCount ?? 0;

    public TimeSpan ThoiGianKhoaConLai
    {
        get
        {
            if (_tenDangNhapCuoi is null)
            {
                return TimeSpan.Zero;
            }

            DateTime? khoaDen = Kho.TaiKhoan.GetLoginAttempt(_tenDangNhapCuoi)?.LockedUntil;
            return khoaDen is not null && khoaDen.Value > DateTime.Now
                ? khoaDen.Value - DateTime.Now
                : TimeSpan.Zero;
        }
    }

    public async Task<KetQuaXacThuc> DangNhapAsync(
        string tenDangNhap,
        string matKhau,
        CancellationToken huy = default)
    {
        await Task.Delay(120, huy).ConfigureAwait(true);

        if (GiaLapLoiKetNoi)
        {
            return new KetQuaXacThuc(KetQuaDangNhap.LoiKetNoi);
        }

        string ten = (tenDangNhap ?? string.Empty).Trim();
        _tenDangNhapCuoi = ten;
        if (ten.Length == 0)
        {
            return new KetQuaXacThuc(KetQuaDangNhap.SaiThongTin);
        }

        SystemConfiguration cauHinh = Kho.CauHinh.Get();
        int soLanToiDa = Math.Clamp(cauHinh.MaxFailedLogins, 3, 20);
        int phutKhoa = Math.Clamp(cauHinh.LockMinutes, 1, 1440);
        LoginAttemptRecord? coLichSu = Kho.TaiKhoan.GetLoginAttempt(ten);

        if (coLichSu?.LockedUntil is DateTime khoaDen && khoaDen > DateTime.Now)
        {
            return new KetQuaXacThuc(
                KetQuaDangNhap.DangBiKhoa,
                null,
                (int)Math.Ceiling((khoaDen - DateTime.Now).TotalSeconds));
        }

        if (coLichSu?.LockedUntil is not null && coLichSu.LockedUntil <= DateTime.Now)
        {
            // Lần thử ngay sau khi hết hạn bắt đầu một lượt đếm mới.
            coLichSu = null;
        }

        AccountRecord? taiKhoan = Kho.TaiKhoan.Get(ten);
        if (taiKhoan is not null && taiKhoan.State != AccountState.Active)
        {
            GhiDangNhap(ten, "Tài khoản bị khoá", "Thất bại");
            return new KetQuaXacThuc(KetQuaDangNhap.TaiKhoanBiKhoa);
        }

        if (taiKhoan is null ||
            !BamMatKhau.KiemTra(matKhau ?? string.Empty, taiKhoan.PasswordHash, taiKhoan.PasswordSalt, taiKhoan.Iterations))
        {
            int soLanMoi = (coLichSu?.FailedCount ?? 0) + 1;
            DateTime? khoaMoi = soLanMoi >= soLanToiDa ? DateTime.Now.AddMinutes(phutKhoa) : null;
            Kho.TaiKhoan.SaveLoginAttempt(ten, soLanMoi, khoaMoi);
            GhiDangNhap(ten, $"Đăng nhập sai lần thứ {soLanMoi}", "Thất bại");

            return khoaMoi is not null
                ? new KetQuaXacThuc(KetQuaDangNhap.DangBiKhoa, null, phutKhoa * 60)
                : new KetQuaXacThuc(KetQuaDangNhap.SaiThongTin);
        }

        Kho.TaiKhoan.SaveLoginAttempt(ten, 0, null);
        Kho.TaiKhoan.MarkLogin(taiKhoan.Username, DateTime.Now);
        if (taiKhoan.Role == AccountRole.Admin && !taiKhoan.MustChangePassword)
            KhoDichVuDungChung.MoPhienXem(ten, matKhau ?? string.Empty);
        else
            KhoDichVuDungChung.DongPhienXem();
        GhiDangNhap(ten, "Đăng nhập thành công", "Thành công");

        return new KetQuaXacThuc(
            KetQuaDangNhap.ThanhCong,
            new PhienNguoiDung
            {
                TenDangNhap = taiKhoan.Username,
                TenHienThi = taiKhoan.FullName,
                VaiTro = taiKhoan.Role == AccountRole.Admin ? VaiTro.Admin : VaiTro.Operator,
                BatBuocDoiMatKhau = taiKhoan.MustChangePassword
            });
    }

    public async Task<KetQuaDoiMatKhau> DoiMatKhauAsync(
        string tenDangNhap,
        string matKhauCu,
        string matKhauMoi,
        CancellationToken huy = default)
    {
        await Task.Delay(180, huy).ConfigureAwait(true);

        string ten = (tenDangNhap ?? string.Empty).Trim();
        AccountRecord? taiKhoan = Kho.TaiKhoan.Get(ten);
        if (taiKhoan is null)
        {
            return new KetQuaDoiMatKhau(false, "Không tìm thấy tài khoản trong phiên hiện tại.");
        }

        if (!BamMatKhau.KiemTra(
                matKhauCu ?? string.Empty,
                taiKhoan.PasswordHash,
                taiKhoan.PasswordSalt,
                taiKhoan.Iterations))
        {
            return new KetQuaDoiMatKhau(false, "Mật khẩu hiện tại không đúng.");
        }

        if ((matKhauMoi ?? string.Empty).Length < 6)
        {
            return new KetQuaDoiMatKhau(false, "Mật khẩu mới phải có ít nhất 6 ký tự.");
        }

        if (string.Equals(matKhauCu, matKhauMoi, StringComparison.Ordinal))
        {
            return new KetQuaDoiMatKhau(false, "Mật khẩu mới phải khác mật khẩu hiện tại.");
        }

        (byte[] hash, byte[] salt, int iterations) = BamMatKhau.Tao(matKhauMoi ?? string.Empty);
        Kho.TaiKhoan.UpdatePassword(ten, hash, salt, iterations, mustChangePassword: false);
        if (taiKhoan.Role == AccountRole.Admin)
            KhoDichVuDungChung.MoPhienXem(ten, matKhauMoi ?? string.Empty);
        GhiDangNhap(ten, "Đổi mật khẩu thành công", "Thành công");

        return new KetQuaDoiMatKhau(true, "Đã đổi mật khẩu thành công.");
    }

    private static KhoDuLieu Kho => KhoDichVuDungChung.Kho;

    private static void GhiDangNhap(string ten, string noiDung, string ketQua) =>
        KhoDichVuDungChung.GhiThaoTac(
            $"{ten}: {noiDung}",
            ten,
            null,
            "—",
            "DangNhapDangXuat",
            ketQua);
}
