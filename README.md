# Website quản lý doanh nghiệp tuyển dụng

Đồ án chuyên ngành xây dựng website quản lý doanh nghiệp tuyển dụng lao động trong nước cho Trung tâm Dịch vụ việc làm. Cán bộ trung tâm dùng hệ thống để lưu thông tin doanh nghiệp, tiếp nhận hồ sơ theo đợt, theo dõi vị trí tuyển dụng và tổng hợp số liệu. Doanh nghiệp gửi hồ sơ cho trung tâm. Sinh viên nhận thông báo tuyển dụng qua website của trường.

## Chức năng hiện có

- **Tài khoản nội bộ** — đăng nhập, đăng xuất và yêu cầu xác thực để truy cập màn hình quản lý.
- **Doanh nghiệp** — thêm, sửa, xóa, tìm kiếm và lọc theo tình trạng hoạt động. Quản lý mã số thuế, trụ sở, loại hình, địa bàn và nhiều người liên hệ.
- **Danh mục** — quản lý ngành nghề, vị trí, kiến thức, kỹ năng, chứng chỉ, bằng cấp, loại hình doanh nghiệp, tỉnh/thành và xã/phường.
- **Hồ sơ tuyển dụng** — quản lý hồ sơ theo đợt, tìm kiếm và lọc theo doanh nghiệp, năm, đợt và trạng thái. Mỗi hồ sơ có thể có nhiều vị trí. Mỗi vị trí có thể lưu số lượng, khoảng lương, hạn nộp và các nhóm yêu cầu riêng.
- **Tổng quan và thống kê** — xem số nhà tuyển dụng, hồ sơ, vị trí và số người cần tuyển theo tháng, năm. Xem thêm danh sách nhà tuyển dụng theo năm và nhu cầu tuyển theo ngành.

Hệ thống kiểm tra mã số thuế trùng, chặn xóa doanh nghiệp đã có hồ sơ, chặn xóa danh mục đang được tham chiếu và chỉ tiếp nhận hồ sơ mới của doanh nghiệp đang hoạt động.

## Công nghệ sử dụng

| Thành phần | Công nghệ |
| --- | --- |
| Ứng dụng | C#, .NET 9, ASP.NET Core MVC |
| Giao diện | Razor, Bootstrap, Font Awesome Free, CSS và JavaScript |
| Truy cập dữ liệu | Entity Framework Core 9, LINQ, SQL Server |
| Xác thực | Cookie xác thực ASP.NET Core và mật khẩu được băm |
| Sắp xếp và tìm kiếm | Quick Sort cho danh sách doanh nghiệp, tìm kiếm nhị phân khi tra chính xác theo mã số thuế |

## Cài đặt và chạy trên Windows

### Yêu cầu

- .NET SDK 9. Kiểm tra bằng `dotnet --list-sdks`.
- Một instance SQL Server đang chạy. Có thể dùng SQL Server Express hoặc LocalDB khi phát triển.
- Visual Studio có hỗ trợ .NET 9 nếu chạy qua IDE. SQL Server Management Studio (SSMS) dùng để quản lý hoặc nâng cấp cơ sở dữ liệu.

### Cấu hình kết nối

Từ thư mục chứa `QuanLyTuyenDung.sln`, mở PowerShell và đặt biến môi trường cho phiên làm việc hiện tại. Ví dụ dưới đây dùng SQL Server cục bộ và xác thực Windows.

```powershell
$env:ConnectionStrings__QuanLyTuyenDung = 'Server=.;Database=QuanLyTuyenDungDB;Trusted_Connection=True;TrustServerCertificate=True'
```

Thay `Server=.` bằng `Server=.\SQLEXPRESS` nếu dùng SQL Server Express hoặc `Server=(localdb)\MSSQLLocalDB` nếu dùng LocalDB. Tài khoản Windows chạy ứng dụng cần có quyền truy cập cơ sở dữ liệu và quyền tạo cơ sở dữ liệu nếu chạy lần đầu với một tên mới.

Khi chạy trực tiếp từ Visual Studio, có thể điền khóa `ConnectionStrings:QuanLyTuyenDung` trong [appsettings.Development.json](src/QuanLyTuyenDung.Web/appsettings.Development.json) trên máy cá nhân. Giữ thông tin xác thực riêng trong biến môi trường và chỉ đưa cấu hình mẫu vào Git.

### Khởi chạy

```powershell
dotnet restore QuanLyTuyenDung.sln
dotnet run --project src/QuanLyTuyenDung.Web --launch-profile http
```

Mở [http://localhost:5238](http://localhost:5238). Trong Visual Studio, mở [QuanLyTuyenDung.sln](QuanLyTuyenDung.sln), chọn dự án `QuanLyTuyenDung.Web` làm startup project và chạy bằng hồ sơ `http`.

Lần đầu chạy với cơ sở dữ liệu mới, ứng dụng tạo bảng qua EF Core và nạp dữ liệu mẫu. Tài khoản demo được tạo khi bảng người dùng còn trống.

| Tài khoản demo | Mật khẩu |
| --- | --- |
| `admin` | `admin123` |

Dùng tài khoản trên khi demo cục bộ. Khi triển khai cho cán bộ sử dụng thực tế, cấp tài khoản nội bộ với mật khẩu riêng.

### Nâng cấp cơ sở dữ liệu cũ

Nếu đang dùng cơ sở dữ liệu từ phiên bản trước khi sửa ERD, sao lưu dữ liệu rồi mở [sql/CapNhatERD.sql](sql/CapNhatERD.sql) trong SSMS. Chọn đúng cơ sở dữ liệu ứng dụng, chạy script và khởi động lại website. Script bổ sung cấu trúc mới và chuyển dữ liệu người liên hệ, yêu cầu bằng cấp cũ. Tỉnh/thành dạng văn bản và mức lương nhập tự do được giữ lại để đối chiếu. Các vị trí cũ từng dùng cho nhiều ngành cần được gán ngành trong danh mục **Vị trí tuyển dụng**.

### Kiểm tra khi chạy lần đầu

- Nếu ứng dụng báo lỗi kết nối SQL Server, kiểm tra instance đang chạy, tên máy chủ và quyền của tài khoản Windows.
- Nếu báo cơ sở dữ liệu cũ cần nâng cấp, thực hiện bước nâng cấp trên đúng cơ sở dữ liệu trong chuỗi kết nối.
- Nếu cổng `5238` đang bận, xem địa chỉ ứng dụng in ra hoặc đổi cổng trong [launchSettings.json](src/QuanLyTuyenDung.Web/Properties/launchSettings.json).
- Để kiểm tra bản build, chạy `dotnet build QuanLyTuyenDung.sln` từ thư mục gốc.

## Cấu trúc dự án

| Đường dẫn | Nội dung |
| --- | --- |
| `src/QuanLyTuyenDung.Web/Controllers/` | Luồng đăng nhập, CRUD, hồ sơ và thống kê |
| `src/QuanLyTuyenDung.Web/Models/` và `ViewModels/` | Thực thể, trạng thái và dữ liệu biểu mẫu |
| `src/QuanLyTuyenDung.Web/Data/` | Cấu hình EF Core và dữ liệu mẫu |
| `src/QuanLyTuyenDung.Web/Services/` và `Helpers/` | Nghiệp vụ thống kê, giải thuật và tiện ích |
| `src/QuanLyTuyenDung.Web/Views/` và `wwwroot/` | Giao diện Razor và tài nguyên tĩnh |
| [`sql/CapNhatERD.sql`](sql/CapNhatERD.sql) | Script nâng cấp từ cơ sở dữ liệu cũ |

Phạm vi học thuật và các đầu ra dự kiến được mô tả trong [đề cương chi tiết](De_cuong_chi_tiet_Quan_ly_doanh_nghiep_tuyen_dung.docx).
