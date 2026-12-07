using System.Diagnostics.Eventing.Reader;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.MayKhach.Collectors;

/// <summary>
/// Phiên Windows (đăng nhập/đăng xuất/khoá/mở khoá) đọc từ Event Log.
/// Chu kỳ 60 giây. Nếu không có quyền đọc Security log, dùng phiên hiện tại làm dự phòng.
/// </summary>
public sealed class UserSessionCollector : ITelemetryCollector
{
    private readonly string _maMay = Environment.MachineName;

    public string Ten => "Phiên người dùng";

    public TimeSpan ChuKy => TimeSpan.FromSeconds(60);

    public Task CollectAsync(CapNhatTelemetry capNhat, CancellationToken huyBo = default)
    {
        List<UserSessionSample> phien = DocTuEventLog();
        if (phien.Count == 0)
        {
            phien.Add(new UserSessionSample
            {
                Id = $"US-LOCAL-{_maMay}",
                WindowsAccount = Environment.UserName,
                StartedAt = DateTime.Now.AddHours(-2),
                Status = "Đang hoạt động",
                LockState = "Không có khóa/mở khóa",
                DurationSeconds = 7200,
                Active = true
            });
        }

        capNhat(data => data.UserSessions = phien);
        return Task.CompletedTask;
    }

    private static List<UserSessionSample> DocTuEventLog()
    {
        var ketQua = new List<UserSessionSample>();
        try
        {
            string tu = DateTime.UtcNow.AddMinutes(-30).ToString("yyyy-MM-ddTHH:mm:ss.fffffffZ");
            string truyVan =
                $"*[System[(EventID=4624 or EventID=4634 or EventID=4802 or EventID=4803) " +
                $"and TimeCreated[@SystemTime>='{tu}']]]";
            var truy = new EventLogQuery("Security", PathType.LogName, truyVan);
            using var doc = new EventLogReader(truy);

            for (EventRecord? banGhi = doc.ReadEvent(); banGhi is not null; banGhi = doc.ReadEvent())
            {
                if (ketQua.Count >= 30)
                {
                    break;
                }

                int id = banGhi.Id;
                DateTime thoiGian = banGhi.TimeCreated?.ToLocalTime() ?? DateTime.Now;
                string trangThai = id switch
                {
                    4624 => "Đăng nhập",
                    4634 => "Đăng xuất",
                    4802 => "Khoá màn hình",
                    4803 => "Mở khoá màn hình",
                    _ => "Khác"
                };

                ketQua.Add(new UserSessionSample
                {
                    Id = $"US-{banGhi.RecordId}-{thoiGian:HHmmss}",
                    WindowsAccount = Environment.UserName,
                    StartedAt = thoiGian,
                    EndedAt = id is 4634 ? thoiGian : null,
                    Status = trangThai,
                    LockState = id switch
                    {
                        4802 => "Đã khoá",
                        4803 => "Đã mở khoá",
                        _ => "Không có khóa/mở khóa"
                    },
                    DurationSeconds = 0,
                    Active = id is 4624 or 4803
                });
            }
        }
        catch (Exception)
        {
            // Event Log Security thường bị khóa với tài khoản thường: dùng bản ghi dự phòng.
        }

        return ketQua;
    }
}
