namespace GiamSatTuXa.MayKhach.Forms;

/// <summary>
/// TextBox có viền. Lưu ý: TextBox là control gốc (windowed) nên không raise
/// OnPaint — không thể tự vẽ viền bằng OnPaint; dùng BorderStyle.FixedSingle.
/// </summary>
public sealed class OIpTextBox : TextBox
{
    public OIpTextBox()
    {
        BorderStyle = BorderStyle.FixedSingle;
    }
}
