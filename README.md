# SmartGymBooking

**Đồ án ứng dụng web quản lý phòng gym, đăng ký gói tập và đặt lịch tập.**

## Bài toán và mục tiêu

Khách hàng cần biết gói tập của mình còn hiệu lực đến khi nào, có bao gồm huấn luyện viên cá nhân (PT) hay không và lịch đã đặt đang ở trạng thái nào. Phòng gym cần theo dõi giao dịch, lịch tập và lượt check-in để nhân viên có thể xử lý công việc hằng ngày và quản trị viên có thể theo dõi hoạt động.

SmartGymBooking tập trung các nghiệp vụ này vào một hệ thống web với ba vai trò. Hệ thống cũng cung cấp giáo án và chatbot để hỗ trợ khách hàng trong quá trình tập luyện.

## Chức năng theo vai trò

| Vai trò | Chức năng |
| --- | --- |
| Khách hàng | Đăng ký bằng địa chỉ Gmail hợp lệ, cập nhật họ tên trong **Hồ sơ của tôi**, mua gói tập, chuyển khoản qua mã QR, đặt hoặc hủy lịch, xem trạng thái check-in, lịch PT và sử dụng tính năng hỗ trợ tập luyện. |
| Nhân viên | Kiểm tra và xác nhận giao dịch chuyển khoản, xử lý lịch đặt và ghi nhận check-in. |
| Quản trị viên | Quản lý khách hàng, nhân viên, PT, lịch PT, dịch vụ, gói tập và thư viện bài tập. Theo dõi doanh thu và tình trạng đặt lịch trên dashboard. |

## Quy trình nghiệp vụ chính

1. **Mua gói tập.** Khách hàng chọn gói thường hoặc gói có PT. Hệ thống tạo giao dịch và hiển thị mã QR để chuyển khoản.
2. **Kích hoạt gói.** Nhân viên đối chiếu giao dịch và xác nhận thanh toán. Hệ thống ghi nhận giao dịch đã thanh toán và kích hoạt gói cho khách hàng.
3. **Đặt lịch và check-in.** Khách hàng có gói hợp lệ chọn dịch vụ và ngày tập. Hệ thống kiểm tra lịch trùng và xác định khung check-in theo giờ mở cửa (06:00–22:00, giờ Việt Nam) và thời hạn gói. Admin hoặc nhân viên ghi nhận check-in tại quầy theo lịch đặt hoặc cho khách đủ điều kiện đến trực tiếp. Lịch hết khung check-in được hệ thống tự động hủy nếu khách chưa đến.
4. **Check-out.** Admin hoặc nhân viên có thể check-out sau khi khách đã check-in theo lịch hoặc tại quầy. Lượt còn mở tự hoàn thành lúc 22:00 (giờ Việt Nam). Nếu có lịch đặt đi kèm, lịch cũng chuyển sang Hoàn thành.
5. **Phân PT.** Nhân viên chọn giờ PT trong khung của lịch đã đặt. Hệ thống kiểm tra quyền lợi gói tập và lịch trùng của khách và PT.

## Hỗ trợ tập luyện

Khách hàng có thể tạo giáo án theo mục tiêu, trình độ và số buổi tập mỗi tuần. Khi dùng tính năng đề xuất, ứng dụng chạy mô hình ONNX để dự đoán loại giáo án và chọn bài tập phù hợp từ thư viện. Mô hình được huấn luyện bằng Python và chạy trực tiếp trong ứng dụng .NET thông qua ONNX Runtime.

Chatbot hỗ trợ giải đáp câu hỏi về tập luyện. Ứng dụng có chế độ demo và tích hợp OpenAI tùy cấu hình.

## Kiến trúc và công nghệ

| Thành phần | Công nghệ và vai trò |
| --- | --- |
| Giao diện | Razor Views và Bootstrap hiển thị các trang theo vai trò. |
| Ứng dụng | ASP.NET Core MVC trên .NET 10 xử lý yêu cầu, xác thực và phân quyền. |
| Dữ liệu | Entity Framework Core và SQL Server lưu tài khoản, gói tập, giao dịch, lịch đặt và giáo án. |
| Đề xuất giáo án | Python huấn luyện mô hình và ONNX Runtime chạy dự đoán trong ứng dụng. |

## Cài và chạy bản demo

Cần .NET 10 SDK, SQL Server 2025 (17.x) và SQL Server Management Studio (SSMS). File backup được tạo trên SQL Server 2025 và cần SQL Server cùng phiên bản chính hoặc mới hơn để phục hồi. [Hướng dẫn tương thích backup của Microsoft](https://learn.microsoft.com/en-us/sql/relational-databases/backup-restore/create-a-full-database-backup-sql-server?view=sql-server-ver17).

1. Trong SSMS, kết nối tới SQL Server. Nhấp phải **Databases → Restore Database**.
2. Ở **Source**, chọn **Device**, rồi thêm file `database/SmartGymBookingDemo.bak`. Nếu SQL Server chạy trên máy khác, đặt bản sao của file ở thư mục mà dịch vụ SQL Server trên máy đó đọc được.
3. Ở **Destination**, nhập `SmartGymBookingDemo`. Trong tab **Files**, kiểm tra file dữ liệu và file log sẽ được tạo ở đường dẫn riêng cho database demo. Bấm **OK** để phục hồi.
4. Trong SSMS, chọn đúng database vừa phục hồi và chạy `database/09_CheckOut.sql` để nâng cấp dữ liệu check-in cũ. Với database đã dùng từ trước, chạy script này một lần trên database đó trước khi khởi động bản app mới.
5. Mở PowerShell tại thư mục có `SmartGymBooking.csproj`. Thay `(local)\SQLEXPRESS` nếu tên instance trên máy khác, rồi chạy:

   ```powershell
   $env:ConnectionStrings__DefaultConnection = 'Server=(local)\SQLEXPRESS;Database=SmartGymBookingDemo;Integrated Security=true;TrustServerCertificate=true'
   $env:AI__Provider = 'DEMO'
   dotnet run --project SmartGymBooking.csproj
   ```

6. Mở địa chỉ mà `dotnet run` in ra và đăng nhập bằng một tài khoản mẫu bên dưới.

| Vai trò | Email | Mật khẩu demo |
| --- | --- | --- |
| Quản trị viên | `admin@example.test` | `DemoAdmin@2026` |
| Nhân viên | `staff@example.test` | `DemoStaff@2026` |
| Hội viên | `member@example.test` | `DemoMember@2026` |

Bản backup gồm tài khoản giả, gói tập, dịch vụ, huấn luyện viên và thư viện bài tập mẫu. Hội viên bắt đầu với lịch sử thanh toán trống để có thể thử trọn luồng mua gói, nhân viên xác nhận giao dịch mẫu, đặt lịch và tạo giáo án. Khi thử quy trình thanh toán, chỉ mô phỏng việc xác nhận trên database demo.

Khi đóng ZIP, thêm trực tiếp `database/SmartGymBookingDemo.bak` vì Git bỏ qua file `.bak`. Dùng file này để cài database cho bản nộp. Các script SQL đánh số trong thư mục là bản cũ, trong đó `02_CreateTables.sql` và `05_SeedData.sql` còn thiếu nội dung.

Để dùng AI Virtual PT qua OpenAI, đặt `AI__Provider` thành `OPENAI` và cấu hình biến môi trường `OPENAI_API_KEY` trên máy chạy ứng dụng. Random Forest chạy từ mô hình ONNX đi kèm.
