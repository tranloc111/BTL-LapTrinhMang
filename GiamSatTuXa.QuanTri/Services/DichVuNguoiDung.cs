using System.Text.RegularExpressions;
using GiamSatTuXa.DungChung.DichVu;
using GiamSatTuXa.DungChung.DuLieu;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.QuanTri.Services;

/// <summary>Kho tài khoản dùng chung cho đăng nhập và màn hình Quản lý người dùng.</summary>
public interface IDichVuNguoiDung
{
    IReadOnlyList<TaiKhoanNguoiDung> LayTatCa();

    TaiKhoanNguoiDung? Lay(string tenDangNhap);

    TaiKhoanNguoiDung? LayTheoTenHoacHoTen(string giaTri);

    bool KiemTraMatKhau(string tenDangNhap, string matKhau);

    KetQuaThaoTac TaoTaiKhoan(
        string tenDangNhap,
        string hoTen,
        VaiTro vaiTro,
        string matKhauTam,
        string nguoiThucHien,
        bool batBuocDoiMatKhau = true);

    KetQuaThaoTac CapNhatTaiKhoan(
        string tenDangNhap,
        string hoTen,
        VaiTro vaiTro,
        string nguoiThucHien);

    KetQuaThaoTac KhoaTaiKhoan(string tenDangNhap, string nguoiThucHien);

    KetQuaThaoTac MoKhoaTaiKhoan(string tenDangNhap, string nguoiThucHien);

    KetQuaThaoTac XoaTaiKhoan(string tenDangNhap, string nguoiThucHien);

    KetQuaThaoTac DatLaiMatKhau(string tenDangNhap, string matKhauTam, string nguoiThucHien);

    KetQuaThaoTac DoiMatKhau(string tenDangNhap, string matKhauMoi);

    void GhiNhanDangNhap(string tenDangNhap);

    int DemAdminDangHoatDong();
}

/// <summary>
/// Lưu tài khoản trong bảng accounts dùng chung. Mật khẩu được băm PBKDF2 có salt riêng,
/// không bao giờ lưu hoặc trả về dạng văn bản rõ.
/// </summary>
public sealed class DichVuNguoiDung : IDichVuNguoiDung
{
    private static readonly Regex MauTenDangNhap =
        new("^[a-zA-Z0-9._-]{3,32}$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private readonly object _khoa = new();

    public IReadOnlyList<TaiKhoanNguoiDung> LayTatCa() =>
        Kho.TaiKhoan.GetAll().Select(Chuyen).OrderBy(t => t.NgayTao).ToList();

    public TaiKhoanNguoiDung? Lay(string tenDangNhap)
    {
        if (string.IsNullOrWhiteSpace(tenDangNhap))
        {
            return null;
        }

        AccountRecord? banGhi = Kho.TaiKhoan.Get(tenDangNhap);
        return banGhi is null ? null : Chuyen(banGhi);
    }

    public TaiKhoanNguoiDung? LayTheoTenHoacHoTen(string giaTri)
    {
        if (string.IsNullOrWhiteSpace(giaTri))
        {
            return null;
        }

        AccountRecord? banGhi = Kho.TaiKhoan.FindByNameOrFullName(giaTri);
        return banGhi is null ? null : Chuyen(banGhi);
    }

    public bool KiemTraMatKhau(string tenDangNhap, string matKhau)
    {
        if (string.IsNullOrWhiteSpace(tenDangNhap) || matKhau is null)
        {
            return false;
        }

        AccountRecord? banGhi = Kho.TaiKhoan.Get(tenDangNhap);
        return banGhi is not null &&
               BamMatKhau.KiemTra(matKhau, banGhi.PasswordHash, banGhi.PasswordSalt, banGhi.Iterations);
    }

    public KetQuaThaoTac TaoTaiKhoan(
        string tenDangNhap,
        string hoTen,
        VaiTro vaiTro,
        string matKhauTam,
        string nguoiThucHien,
        bool batBuocDoiMatKhau = true)
    {
        tenDangNhap = (tenDangNhap ?? string.Empty).Trim();
        hoTen = (hoTen ?? string.Empty).Trim();

        if (!MauTenDangNhap.IsMatch(tenDangNhap))
        {
            return KetQuaThaoTac.That(
                "Tên đăng nhập phải dài 3–32 ký tự, chỉ gồm chữ, số và các ký tự . _ -");
        }

        if (hoTen.Length is < 3 or > 80)
        {
            return KetQuaThaoTac.That("Họ và tên phải có từ 3 đến 80 ký tự.");
        }

        if (string.IsNullOrWhiteSpace(matKhauTam) || matKhauTam.Length < 6)
        {
            return KetQuaThaoTac.That("Mật khẩu tạm phải có ít nhất 6 ký tự.");
        }

        lock (_khoa)
        {
            if (Kho.TaiKhoan.Get(tenDangNhap) is not null)
            {
                return KetQuaThaoTac.That($"Tên đăng nhập \"{tenDangNhap}\" đã tồn tại.");
            }

            (byte[] hash, byte[] salt, int iterations) = BamMatKhau.Tao(matKhauTam);
            Kho.TaiKhoan.Insert(
                tenDangNhap,
                hoTen,
                ChuyenVaiTro(vaiTro),
                hash,
                salt,
                iterations,
                DateTime.Now,
                batBuocDoiMatKhau);
        }

        GhiThaoTac(
            $"Tạo tài khoản {tenDangNhap} ({MoTa.TenVaiTro(vaiTro)}).",
            nguoiThucHien);
        return KetQuaThaoTac.Dat(
            $"Đã tạo tài khoản \"{tenDangNhap}\" ({MoTa.TenVaiTro(vaiTro)}). " +
            (batBuocDoiMatKhau
                ? "Tài khoản phải đổi mật khẩu ở lần đăng nhập đầu tiên."
                : "Tài khoản có thể đăng nhập ngay bằng mật khẩu tạm."));
    }

    public KetQuaThaoTac CapNhatTaiKhoan(
        string tenDangNhap,
        string hoTen,
        VaiTro vaiTro,
        string nguoiThucHien)
    {
        hoTen = (hoTen ?? string.Empty).Trim();
        if (hoTen.Length is < 3 or > 80)
        {
            return KetQuaThaoTac.That("Họ và tên phải có từ 3 đến 80 ký tự.");
        }

        lock (_khoa)
        {
            AccountRecord? banGhi = Kho.TaiKhoan.Get(tenDangNhap);
            if (banGhi is null)
            {
                return KetQuaThaoTac.That("Không tìm thấy tài khoản cần cập nhật.");
            }

            bool laChinhMinh = string.Equals(
                banGhi.Username,
                nguoiThucHien,
                StringComparison.OrdinalIgnoreCase);
            if (laChinhMinh && banGhi.Role != ChuyenVaiTro(vaiTro))
            {
                return KetQuaThaoTac.That("Không thể tự thay đổi vai trò của chính mình.");
            }

            if (banGhi.Role == AccountRole.Admin &&
                vaiTro != VaiTro.Admin &&
                banGhi.State == AccountState.Active &&
                DemAdminDangHoatDongNoiBo(banGhi.Username) == 0)
            {
                return KetQuaThaoTac.That("Hệ thống phải có ít nhất một quản trị viên đang hoạt động.");
            }

            Kho.TaiKhoan.UpdateProfile(tenDangNhap, hoTen, ChuyenVaiTro(vaiTro));
        }

        GhiThaoTac($"Cập nhật thông tin tài khoản {tenDangNhap}.", nguoiThucHien);
        return KetQuaThaoTac.Dat($"Đã cập nhật tài khoản \"{tenDangNhap}\".");
    }

    public KetQuaThaoTac KhoaTaiKhoan(string tenDangNhap, string nguoiThucHien)
    {
        lock (_khoa)
        {
            AccountRecord? banGhi = Kho.TaiKhoan.Get(tenDangNhap);
            if (banGhi is null)
            {
                return KetQuaThaoTac.That("Không tìm thấy tài khoản cần khoá.");
            }

            if (string.Equals(banGhi.Username, nguoiThucHien, StringComparison.OrdinalIgnoreCase))
            {
                return KetQuaThaoTac.That("Không thể khoá tài khoản đang đăng nhập.");
            }

            if (banGhi.Role == AccountRole.Admin &&
                banGhi.State == AccountState.Active &&
                DemAdminDangHoatDongNoiBo(banGhi.Username) == 0)
            {
                return KetQuaThaoTac.That("Không thể khoá quản trị viên đang hoạt động cuối cùng.");
            }

            Kho.TaiKhoan.UpdateState(tenDangNhap, AccountState.Locked);
        }

        GhiThaoTac($"Khoá tài khoản {tenDangNhap}.", nguoiThucHien);
        return KetQuaThaoTac.Dat($"Đã khoá tài khoản \"{tenDangNhap}\".");
    }

    public KetQuaThaoTac MoKhoaTaiKhoan(string tenDangNhap, string nguoiThucHien)
    {
        lock (_khoa)
        {
            if (Kho.TaiKhoan.Get(tenDangNhap) is null)
            {
                return KetQuaThaoTac.That("Không tìm thấy tài khoản cần mở khoá.");
            }

            Kho.TaiKhoan.UpdateState(tenDangNhap, AccountState.Active);
        }

        GhiThaoTac($"Mở khoá tài khoản {tenDangNhap}.", nguoiThucHien);
        return KetQuaThaoTac.Dat($"Đã mở khoá tài khoản \"{tenDangNhap}\".");
    }

    public KetQuaThaoTac XoaTaiKhoan(string tenDangNhap, string nguoiThucHien)
    {
        lock (_khoa)
        {
            AccountRecord? banGhi = Kho.TaiKhoan.Get(tenDangNhap);
            if (banGhi is null)
            {
                return KetQuaThaoTac.That("Không tìm thấy tài khoản cần xoá.");
            }

            if (string.Equals(banGhi.Username, nguoiThucHien, StringComparison.OrdinalIgnoreCase))
            {
                return KetQuaThaoTac.That("Không thể xoá tài khoản đang đăng nhập.");
            }

            if (banGhi.Role == AccountRole.Admin &&
                banGhi.State == AccountState.Active &&
                DemAdminDangHoatDongNoiBo(banGhi.Username) == 0)
            {
                return KetQuaThaoTac.That("Không thể xoá quản trị viên đang hoạt động cuối cùng.");
            }

            Kho.TaiKhoan.Delete(tenDangNhap);
        }

        GhiThaoTac($"Xoá tài khoản {tenDangNhap} khỏi hệ thống.", nguoiThucHien);
        return KetQuaThaoTac.Dat($"Đã xoá tài khoản \"{tenDangNhap}\" khỏi hệ thống.");
    }

    public KetQuaThaoTac DatLaiMatKhau(string tenDangNhap, string matKhauTam, string nguoiThucHien)
    {
        if (string.IsNullOrWhiteSpace(matKhauTam) || matKhauTam.Length < 6)
        {
            return KetQuaThaoTac.That("Mật khẩu tạm phải có ít nhất 6 ký tự.");
        }

        lock (_khoa)
        {
            AccountRecord? banGhi = Kho.TaiKhoan.Get(tenDangNhap);
            if (banGhi is null)
            {
                return KetQuaThaoTac.That("Không tìm thấy tài khoản cần đặt lại mật khẩu.");
            }

            if (string.Equals(banGhi.Username, nguoiThucHien, StringComparison.OrdinalIgnoreCase))
            {
                return KetQuaThaoTac.That("Hãy dùng chức năng Đổi mật khẩu cho tài khoản đang đăng nhập.");
            }

            (byte[] hash, byte[] salt, int iterations) = BamMatKhau.Tao(matKhauTam);
            Kho.TaiKhoan.UpdatePassword(tenDangNhap, hash, salt, iterations, mustChangePassword: true);
            if (banGhi.State == AccountState.Disabled)
            {
                Kho.TaiKhoan.UpdateState(tenDangNhap, AccountState.Active);
            }
        }

        GhiThaoTac($"Đặt lại mật khẩu cho tài khoản {tenDangNhap}.", nguoiThucHien);
        return KetQuaThaoTac.Dat(
            $"Đã đặt lại mật khẩu cho \"{tenDangNhap}\". " +
            "Người dùng phải đổi mật khẩu ở lần đăng nhập tới.");
    }

    public KetQuaThaoTac DoiMatKhau(string tenDangNhap, string matKhauMoi)
    {
        if (string.IsNullOrWhiteSpace(matKhauMoi) || matKhauMoi.Length < 6)
        {
            return KetQuaThaoTac.That("Mật khẩu mới phải có ít nhất 6 ký tự.");
        }

        lock (_khoa)
        {
            if (Kho.TaiKhoan.Get(tenDangNhap) is null)
            {
                return KetQuaThaoTac.That("Không tìm thấy tài khoản trong hệ thống.");
            }

            (byte[] hash, byte[] salt, int iterations) = BamMatKhau.Tao(matKhauMoi);
            Kho.TaiKhoan.UpdatePassword(tenDangNhap, hash, salt, iterations, mustChangePassword: false);
        }

        GhiThaoTac("Đổi mật khẩu thành công.", tenDangNhap);
        return KetQuaThaoTac.Dat("Đổi mật khẩu thành công.");
    }

    public void GhiNhanDangNhap(string tenDangNhap)
    {
        if (string.IsNullOrWhiteSpace(tenDangNhap))
        {
            return;
        }

        lock (_khoa)
        {
            Kho.TaiKhoan.MarkLogin(tenDangNhap, DateTime.Now);
        }
    }

    public int DemAdminDangHoatDong() => DemAdminDangHoatDongNoiBo(null);

    private int DemAdminDangHoatDongNoiBo(string? boQuaTenDangNhap) =>
        Kho.TaiKhoan.GetAll().Count(t =>
            t.Role == AccountRole.Admin &&
            t.State == AccountState.Active &&
            (boQuaTenDangNhap is null ||
             !string.Equals(t.Username, boQuaTenDangNhap, StringComparison.OrdinalIgnoreCase)));

    private static KhoDuLieu Kho => KhoDichVuDungChung.Kho;

    private static void GhiThaoTac(string noiDung, string nguoiThucHien) =>
        KhoDichVuDungChung.GhiThaoTac(noiDung, nguoiThucHien);

    private static AccountRole ChuyenVaiTro(VaiTro vaiTro) =>
        vaiTro == VaiTro.Admin ? AccountRole.Admin : AccountRole.Operator;

    private static VaiTro ChuyenVaiTro(AccountRole vaiTro) =>
        vaiTro == AccountRole.Admin ? VaiTro.Admin : VaiTro.Operator;

    private static TaiKhoanNguoiDung Chuyen(AccountRecord banGhi) => new(
        banGhi.Username,
        banGhi.FullName,
        ChuyenVaiTro(banGhi.Role),
        banGhi.CreatedAt,
        banGhi.LastLogin,
        banGhi.State switch
        {
            AccountState.Locked => TrangThaiTaiKhoan.TamKhoa,
            AccountState.Disabled => TrangThaiTaiKhoan.NgungHoatDong,
            _ => TrangThaiTaiKhoan.DangHoatDong
        },
        banGhi.MustChangePassword);
}
