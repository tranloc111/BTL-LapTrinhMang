# NetMonitorPro — kiến trúc phân tán

## Tổng quan

| Project | Framework | Vai trò |
|---|---|---|
| `GiamSatTuXa.DungChung` | .NET 8 | Model, interface, repository, service dùng chung; schema SQL nhúng |
| `GiamSatTuXa.MayChu` | .NET 8 (Console) | Server: 2 listener TCP, ghép nối, ingestion, ghi SQLite, nhật ký |
| `GiamSatTuXa.MayKhach` | .NET 8-windows (WinForms) | Client Agent thật (giữ nguyên) |
| `GiamSatTuXa.MayKhach.Simulator` | .NET 8 (Console) | Giả lập nhiều Client theo đúng giao thức — **chỉ dùng cho test, không build ở cấu hình Release** |
| `GiamSatTuXa.QuanTri` | .NET 8-windows (WinForms) | Controller/Dashboard: đọc SQLite qua interface, thao tác quản trị qua service |
| `GiamSatTuXa.Tests` | .NET 8 (Console) | Bộ kiểm tra không cần gói test bổ sung |

## Cấu hình dùng chung

`appsettings.json` ở thư mục gốc solution:

```json
{
  "Database": { "Path": "du-lieu/giamsattuxa.db" },
  "Server":   { "Address": "127.0.0.1", "DataPort": 9100, "ScreenPort": 9101 },
  "Logging":  { "Directory": "nhat-ky" }
}
```

Biến môi trường `GIAMSATTUXA_DB` ghi đè đường dẫn CSDL (hữu ích khi chạy thử nhiều môi trường).
SQLite bật WAL, `[Server]` và `[Controller]` cùng trỏ một tệp.

## Giao thức TCP

- Cổng dữ liệu (`DataPort`): `[4 byte độ dài big-endian][JSON]` — `ThongDiep` gồm
  `ghep-noi`, `ghep-noi-trang-thai`, `thong-so`, `phan-hoi`.
- Cổng màn hình (`ScreenPort`): bắt tay `ThongDiep` (`man-hinh` + token), sau đó
  `[4 byte độ dài][JPEG bytes]`.
- Không dùng mã ghép nối cố định. Thiết bị mới vào hàng chờ; Admin duyệt trên Dashboard;
  Server cấp GUID nội bộ + token; token được gửi lại mỗi lần kết nối; hỗ trợ thu hồi.

## Chạy Client Agent thật

```powershell
dotnet run --project GiamSatTuXa.MayKhach
```

Lần đầu: FormConnection hiện ra → nhập IP `127.0.0.1`, Port `9100` (cổng stream màn hình
tự suy là `9101`) → bấm **Kết nối**. Trạng thái chuyển sang vàng nhấp nháy + marquee
"Đang chờ quản trị viên phê duyệt...". Sang NetMonitorPro duyệt yêu cầu, Agent tự lưu GUID,
báo xanh và ẩn xuống khay. Lần sau có GUID hợp lệ, Agent tự kết nối ngầm.

IP/Port/GUID lưu tại `%LOCALAPPDATA%\NetMonitorPro\ClientAgent\cau-hinh.json`.
Chuột phải icon khay để xem trạng thái, mở lại cửa sổ hoặc thoát. Khi đang stream màn hình,
icon khay chuyển cảnh báo và tooltip "Đang được giám sát màn hình".

> `--auto-connect` là cờ dùng để test không cần bấm nút:
> `dotnet run --project GiamSatTuXa.MayKhach -- --auto-connect`.

## Chạy thử

Từ thư mục gốc solution, mở **3 terminal**:

```powershell
# 1) Server
dotnet run --project GiamSatTuXa.MayChu

# 2) Simulator (5 client) — chỉ có trong cấu hình Debug
dotnet run --project GiamSatTuXa.MayKhach.Simulator -- --count 5

# 3) Dashboard
dotnet run --project GiamSatTuXa.QuanTri
```

Trong Dashboard: đăng nhập `admin / Admin@123` → màn hình **Ghép nối** → duyệt các
yêu cầu `PC-SIM-xxx`. Simulator sẽ tự nhận GUID, bắt đầu gửi telemetry mỗi 5 giây và
stream JPEG mỗi 2 giây. Quay lại **Tổng quan** để thấy thiết bị Online, CPU/RAM/Disk,
cảnh báo và lịch sử.

Chạy kiểm tra:

```powershell
dotnet run --project GiamSatTuXa.Tests
```

Build toàn solution:

```powershell
dotnet build GiamSatTuXa.slnx
```

`GiamSatTuXa.MayKhach.Simulator` được khai báo `<Build Solution="Release|Any CPU" Project="False" />`
trong `GiamSatTuXa.slnx`: build Debug có Simulator, build Release bỏ qua. Khi cần dùng riêng
cho test vẫn có thể build trực tiếp project đó.
