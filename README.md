# NetMonitorPro — kiến trúc phân tán

## Tổng quan

| Project | Framework | Vai trò |
|---|---|---|
| `GiamSatTuXa.DungChung` | .NET 8 | Model, interface, repository, service dùng chung; schema SQL nhúng |
| `GiamSatTuXa.MayChu` | .NET 8 (Console) | Server: 3 listener TCP (dữ liệu/màn hình/xem), ghép nối, ingestion, ghi SQLite, nhật ký |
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
  `[4 byte độ dài big-endian][access unit H.264 Annex B]`. Bắt tay có
  `CodecManHinh=h264-annexb`, `ChieuRongKhung`, `ChieuCaoKhung`, `KhungHinhGiay`.
  Client cũ bỏ trống codec vẫn gửi JPEG.
- Cổng xem (`ViewPort`, mặc định `9102`): bắt tay `xem-man-hinh` + `DeviceCode`;
  phản hồi có codec/kích thước rồi Server chuyển tiếp các khung qua RAM.
  `theo-doi-du-lieu` trên cùng cổng đăng ký sự kiện `cap-nhat-du-lieu` cho Dashboard.
- Không dùng mã ghép nối cố định. Thiết bị mới vào hàng chờ; Admin duyệt trên Dashboard;
  Server cấp GUID nội bộ + token; token được gửi lại mỗi lần kết nối; hỗ trợ thu hồi.

## Chạy Client Agent thật

Chuẩn bị FFmpeg một lần trên máy build (Windows x64), sau đó build:

```powershell
powershell -ExecutionPolicy Bypass -File tools/ChuanBi-FFmpeg.ps1
dotnet build GiamSatTuXa.slnx
```

Build/publish tự sao chép `tools/ffmpeg/` vào thư mục `ffmpeg/` cạnh ứng dụng Client
và Quản trị. Khi chuyển sang máy khác, chép cả thư mục output/publish, gồm FFmpeg
và giấy phép đi kèm. Server không cần cài FFmpeg. Có thể dùng bản riêng qua
`GIAMSATTUXA_FFMPEG` (đường dẫn đầy đủ đến `ffmpeg.exe`).

Màn hình chính được chụp bằng Desktop Duplication, giới hạn 1280×720 và giữ tỷ lệ,
60 FPS, H.264 khoảng 5 Mbit/s. Thử encoder AMD AMF, NVIDIA NVENC, Intel QSV,
rồi libx264 nếu GPU không hỗ trợ. Quản trị thử giải mã D3D11VA, có đường CPU dự phòng.
Đây là mục tiêu cấu hình; FPS thực tế phụ thuộc GPU, driver, mạng và số màn hình đang xem.
Khi xem lớn hoặc khi lưới chỉ có một luồng, Quản trị giữ tốc độ khung hình nguồn.
Để giảm tải khi xem nhiều máy, mỗi ô H.264 được giới hạn ở 30 FPS nếu trang đang
phát 2–4 luồng và 15 FPS nếu phát từ 5 luồng trở lên. Ô trống, thiết bị offline và
thiết bị đã dừng xem không tính vào số luồng. Khi đổi mức giới hạn, ứng dụng mở lại
luồng và giữ ảnh cuối trong lúc chờ khung khóa mới.

Quản trị dùng GDI StretchBlt với COLORONCOLOR để giảm thời gian phóng hình trên
màn hình độ phân giải cao. Khi hàng đợi giải mã tràn, bộ giải mã bỏ các khung chờ
và đồng bộ lại ở khung khóa IDR tiếp theo trong cùng phiên.
Badge FPS đếm khung thực sự được vẽ. H.264 không lưu video xuống SQLite; khi mất
stream, giao diện bỏ hình cũ. Client không có FFmpeg dùng JPEG tương thích cũ.

Xem [quyết định về luồng video](docs/decisions/0001-video-h264.md).

### Giám sát màn hình trên Quản trị

Trang mở ở lưới **3 × 3**, có thể đổi thành **2 × 2** hoặc **4 × 4**. Lọc theo nhóm,
trạng thái và ô tìm kiếm ở thanh trên; dùng nút chuyển trang khi có nhiều thiết bị.
Mỗi ô hiển thị tên, trạng thái và màn hình thật của thiết bị đang chia sẻ.

Bấm vào một ô để xem lớn trong cùng trang. Thanh trên hiển thị thiết bị, người dùng,
trạng thái, độ phân giải và thời gian bắt đầu phiên. **Quay lại lưới** giữ bộ lọc và trang
đang xem. **Toàn màn hình** mở vùng xem trên toàn màn hình máy Quản trị; nhấn **Esc**
để thoát. Khi xem lớn, lăn chuột để thu/phóng, giữ chuột giữa hoặc Ctrl + chuột trái
để di chuyển vùng xem; bấm đúp để đặt lại.

**Tạm dừng** giữ ảnh cuối và dừng nhận video, **Tiếp tục** kết nối lại. **Dừng giám sát**
đóng luồng xem trên máy Quản trị; dùng **Bắt đầu xem/giám sát** để mở lại. Các nút này
không kết thúc phiên chia sẻ do Agent tạo trên Server và không ảnh hưởng người xem khác.
Chỉ các ô của trang đang hiển thị mở luồng video; khi xem lớn, các ô còn lại được đóng.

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
