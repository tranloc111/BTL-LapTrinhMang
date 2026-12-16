# ADR-0002 — Đồng bộ địa chỉ lắng nghe qua SQLite

## Trạng thái

Đã chọn.

## Ngày

2026-12-14

## Bối cảnh

Quản trị lưu IP vào `system_config`, Ghép nối lấy IP từ tệp và Server mở cổng trên mọi
giao diện mạng. Sau khi đổi IP, người dùng khó biết địa chỉ nào đang nhận kết nối.

## Quyết định

`system_config` lưu địa chỉ và cổng mong muốn. Server đọc lại mỗi giây, kiểm tra IP
trên các giao diện đang hoạt động và mở đủ ba cổng trước khi đóng các cổng cũ.
Server ghi IP thực tế vào `server_status.address` cùng các cổng khi chuyển thành công
và mỗi 10 giây. Cột này cho phép `NULL` để đọc được nhịp tim từ phiên bản cũ.

## Phương án đã cân nhắc

- Ghi lại `appsettings.json` từ Quản trị có thể khiến các bản sao ở thư mục chạy khác nhau bị lệch.
- Hiển thị ngay IP vừa lưu có thể hướng Client tới cổng chưa mở được.

## Hệ quả

Ghép nối và các kết nối mới của Quản trị ưu tiên địa chỉ đang hoạt động. Sau 20 giây
thiếu nhịp tim, giao diện dùng cấu hình đã lưu. Việc chọn IP dựa trên các card mạng của
máy chạy Quản trị nên thao tác này được thực hiện trên máy chạy Server.
