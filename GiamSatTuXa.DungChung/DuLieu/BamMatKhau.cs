using System.Security.Cryptography;

namespace GiamSatTuXa.DungChung.DuLieu;

/// <summary>Băm mật khẩu bằng PBKDF2-SHA256, mỗi tài khoản có salt riêng.</summary>
public static class BamMatKhau
{
    public const int MacDinhIterations = 100_000;
    private const int KichThuocSalt = 16;
    private const int KichThuocHash = 32;

    public static (byte[] Hash, byte[] Salt, int Iterations) Tao(string matKhau)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(KichThuocSalt);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            matKhau,
            salt,
            MacDinhIterations,
            HashAlgorithmName.SHA256,
            KichThuocHash);

        return (hash, salt, MacDinhIterations);
    }

    public static bool KiemTra(string matKhau, byte[] hash, byte[] salt, int iterations)
    {
        try
        {
            byte[] tinhToan = Rfc2898DeriveBytes.Pbkdf2(
                matKhau,
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                hash.Length);

            return CryptographicOperations.FixedTimeEquals(tinhToan, hash);
        }
        catch (ArgumentException)
        {
            return false;
        }
    }
}
