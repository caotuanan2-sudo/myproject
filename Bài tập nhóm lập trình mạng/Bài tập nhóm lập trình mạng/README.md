# Chat Server–Client (Nhóm 11)

Ứng dụng chat TCP cho nhiều người dùng, viết bằng C# trên .NET Framework 4.8. Chương trình hỗ trợ tài khoản mật khẩu, danh sách trực tuyến, chat broadcast, nhắn tin riêng, hàng đợi tin ngoại tuyến và phòng chat nhóm.

## Cấu trúc solution

- `Bài tập nhóm lập trình mạng.csproj`: ứng dụng Client giao diện WinForms.
- `Server/Chat.Server.csproj`: Server TCP có form quản lý, hỗ trợ nhiều kết nối đồng thời.
- `Shared/Chat.Shared.csproj`: định nghĩa gói tin và giao thức JSON dùng chung.
- `Client/ChatClient.cs`: kết nối TCP và xử lý gửi/nhận ở phía Client.

Thông điệp JSON được đóng khung bằng một dòng UTF-8 kết thúc bằng newline. Cách này giúp phân biệt các thông điệp trên TCP stream, kể cả khi dữ liệu bị chia thành nhiều lần nhận.

## Chạy trong Visual Studio

1. Mở `Bài tập nhóm lập trình mạng.sln`.
2. Chọn project `Chat.Server` làm Startup Project và chạy. Trong form quản lý, nhập port (mặc định `5000`) rồi bấm **BAT SERVER**.
3. Chọn project WinForms `Bài tập nhóm lập trình mạng` làm Startup Project và chạy. Bấm **Tạo tài khoản** để mở form đăng ký riêng; sau khi tạo xong, nhập thông tin vào màn hình chính và bấm **Đăng nhập**.
4. Form Server hiển thị trạng thái, danh sách Client trực tuyến và nhật ký kết nối. Tại ô **Phát thông báo**, nhập nội dung rồi bấm **Gửi thông báo** để gửi broadcast tới tất cả Client đang kết nối.
5. Mở thêm các cửa sổ Client với tên khác nhau để thử chat.
6. Danh bạ hiển thị các tài khoản đã đăng ký cùng trạng thái **Trực tuyến/Ngoại tuyến**. Bấm tên người đang ngoại tuyến để gửi tin riêng; Server sẽ giao tin khi họ đăng nhập. Chọn **Phòng nhóm**, nhập tên phòng và dùng **Tạo nhóm**, **Tham gia** hoặc **Rời nhóm** để quản lý cuộc trò chuyện nhóm.

Client và Server cùng máy dùng `127.0.0.1`. Máy khác trong mạng LAN cần nhập IPv4 LAN của máy chạy Server và cho phép kết nối TCP qua port tương ứng trong Windows Firewall.

Tài khoản và tin nhắn riêng đang chờ được lưu trong `%LOCALAPPDATA%\NetTalkChat\server-data.json` trên máy chạy Server. Mật khẩu được lưu dưới dạng salt và PBKDF2 hash.

## Giới hạn hiện tại

SQLite chưa được tích hợp; dữ liệu bền vững dùng tệp JSON. Phòng nhóm và thành viên được giữ trong bộ nhớ Server và mất khi Server dừng. Kết nối TCP hiện chưa mã hóa bằng TLS, vì vậy chỉ nên dùng mật khẩu thử nghiệm trong môi trường đồ án/mạng tin cậy.
