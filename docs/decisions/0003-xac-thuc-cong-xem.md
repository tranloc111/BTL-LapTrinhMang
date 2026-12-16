# ADR-0003 — Xác thực cổng xem bằng vé một lần

## Trạng thái

Đã chọn.

## Ngày

2026-12-15

## Bối cảnh

Server và Quản trị dùng chung SQLite. Luồng cập nhật Dashboard và luồng xem màn hình
đều dùng cổng xem. Cả hai cần kiểm tra quyền trước khi gửi thông tin thiết bị.

## Quyết định

Sau khi Admin đăng nhập và hoàn tất đổi mật khẩu tạm, Quản trị mở phiên xem có thời hạn
12 giờ. Mỗi kết nối nhận một vé ngẫu nhiên có hiệu lực 15 giây, gắn với loại yêu cầu
và thiết bị. SQLite lưu giá trị băm của vé. Server tiêu thụ vé trong một câu lệnh SQLite
và xác minh phiên trước khi trả dữ liệu. Server kiểm tra lại mỗi giây để ngắt kết nối
khi phiên hết hạn hoặc bị thu hồi. Quản trị kiểm tra quyền trước khi đọc ảnh dự phòng.

## Phương án đã cân nhắc

Chỉ kiểm tra quyền trong giao diện sẽ bỏ sót các kết nối TCP trực tiếp. Gửi mật khẩu
trong từng lần bắt tay sẽ đưa thông tin đăng nhập lên đường truyền TCP chưa mã hóa.

## Hệ quả

Quản trị và Server cần dùng cùng phiên bản giao thức và cùng tệp SQLite. Quyền ghi vào
tệp này thuộc phạm vi tin cậy của hai ứng dụng. Vé kiểm soát quyền truy cập. Dữ liệu
trên kết nối TCP vẫn chưa được mã hóa.
