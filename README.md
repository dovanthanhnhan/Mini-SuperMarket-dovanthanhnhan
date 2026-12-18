# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)
> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 1 – Xây dựng RESTful Web API (In-Memory) & Kết nối WinForms Client (CRUD)
---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)
Dự án được tổ chức theo mô hình phân tầng chuẩn mực gồm 2 project độc lập trong cùng một Solution:
* **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 8.0) chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ và cung cấp các RESTful API chuẩn hóa (GET, POST, PUT, DELETE, Search).
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0) đóng vai trò giao diện quản lý tại quầy, sử dụng `HttpClient` và `System.Net.Http.Json` để giao tiếp với Web API và hiển thị dữ liệu trực quan lên `DataGridView`.
---
## 🛠️ 2. Công nghệ & Công cụ Sử dụng
* **Ngôn ngữ lập trình:** C# (.NET 8.0)
* **Backend:** ASP.NET Core Web API, Controllers, In-Memory Data, LINQ
* **Frontend:** Windows Forms App (.NET 8.0), `System.Net.Http.Json`
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`)
* **Môi trường phát triển:** Visual Studio 2022 / 2026
---
## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành
```text
Mini-SuperMarket-hotensinhvien/
│
├── MiniSupermarket.API/                # Dự án Backend Web API
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa
│   │   └── Customer.cs                 # Thực thể Khách hàng thân thiết
│   ├── Controllers/
│   │   ├── CategoriesController.cs     # API CRUD & Tìm kiếm Nhóm hàng
│   │   └── CustomersController.cs      # API CRUD, Tìm kiếm & Kiểm tra trùng SĐT
│   └── Program.cs                      # Cấu hình dịch vụ & Swagger UI
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms
│   ├── FormCategoryManagement.cs       # Giao diện Quản lý Nhóm hàng (CRUD & Search)
│   └── FormCustomerManagement.cs       # Giao diện Quản lý Khách hàng (CRUD & Search)
│
└── README.md                           # Tài liệu mô tả dự án
🚀 4. Hướng dẫn Chạy và Kiểm thử Dự án
Cách chạy đồng thời cả 2 Project trên Visual Studio
Mở tệp .sln bằng Visual Studio.
Nhấp chuột phải vào tên Solution (trên cùng)  chọn Properties.
Chọn mục Startup Project  tích chọn Multiple startup projects.
Thiết lập cột Action cho cả 2 project thành Start:
MiniSupermarket.API  Start
MiniSupermarket.WinForms  Start
Nhấn Apply  OK, sau đó nhấn F5 để khởi chạy đồng thời Web API (Swagger UI) và giao diện WinForms.
Lưu ý: Đảm bảo số cổng (Port) trong BaseAddress (ví dụ: https://localhost:7123/api/) tại FormCategoryManagement.cs và FormCustomerManagement.cs trùng khớp với cổng HTTPS đang chạy của MiniSupermarket.API.
👨‍💻 5. Tác giả
Họ tên sinh viên: Đỗ Văn Thành Nhân
Mã sinh viên: 2124110200
Lớp học phần: CCQ2411F


---
## 🔐 6. Cập nhật Buổi 2: Bảo mật JWT & Phân quyền (Authentication & Authorization)
* **Backend (`MiniSupermarket.API`):**
  * `AuthController.cs`: Cấp phát JWT Token (`POST /api/auth/login`) cho tài khoản mẫu `admin` (Role: `Admin`) và `cashier` (Role: `Cashier`).
  * `Program.cs`: Cấu hình `JwtBearer` Authentication và thứ tự middleware `UseAuthentication()` trước `UseAuthorization()`.
  * `CategoriesController.cs`: Bảo vệ bằng `[Authorize]` và bổ sung endpoint phân quyền `admin-dashboard` (`Admin`) và `staff-pos` (`Admin,Cashier`).
  * `Customer.cs` & `CustomersController.cs`: Bổ sung Data Annotations (`[Required]`, `[StringLength]`, `[RegularExpression]`, `[Range]`) và phân quyền `[Authorize(Roles = "Admin,Cashier")]` (riêng `Delete` chỉ cho phép `Admin`).
* **Frontend (`MiniSupermarket.WinForms`):**
  * `SessionManager.cs`: Lưu trữ `JwtToken` và `CurrentRole` dùng chung toàn ứng dụng.
  * `FormLogin.cs`: Màn hình đăng nhập đầu tiên, gọi `POST /api/auth/login` và lưu token vào `SessionManager`.
  * `FormCategoryManagement.cs`: Đính kèm `Bearer` Token vào `HttpClient` thông qua `GetAuthenticatedClient()`.


---
## 🗄️ 7. Cập nhật Buổi 3: Tích hợp SQL Server & Entity Framework Core Code-First
* **Cài đặt NuGet Packages (`MiniSupermarket.API`):**
  * `Microsoft.EntityFrameworkCore.SqlServer` (9.0.0)
  * `Microsoft.EntityFrameworkCore.Tools` (9.0.0)
  * `Microsoft.EntityFrameworkCore.Design` (9.0.0)
* **Models & DbContext:**
  * `Models/Category.cs`: Bổ sung Data Annotations (`[Table("Categories")]`, `[Key]`, `[DatabaseGenerated]`) và quan hệ 1-N với `Product`.
  * `Models/Product.cs`: Thực thể Sản phẩm với khóa ngoại `CategoryId` liên kết `Categories`.
  * `Models/Customer.cs`: Bổ sung Data Annotations ánh xạ bảng `Customers`.
  * `Data/SupermarketDbContext.cs`: Khai báo `DbSet<Category>`, `DbSet<Product>`, `DbSet<Customer>` và cấu hình Data Seeding (5 danh mục mẫu, 3 khách hàng mẫu).
* **Cấu hình & Controllers:**
  * `appsettings.json` & `Program.cs`: Khai báo `DefaultConnection` và đăng ký `AddDbContext<SupermarketDbContext>` với SQL Server.
  * `CategoriesController.cs` & `CustomersController.cs`: Tái cấu trúc sử dụng `SupermarketDbContext` với `async/await`, `AsNoTracking()`, và LINQ truy vấn trực tiếp SQL Server.
* **EF Core Migrations:**
  * Chạy `Add-Migration InitialCreateDatabase` và `Update-Database` trong Package Manager Console để khởi tạo CSDL `MiniSupermarketDb` trên SQL Server.
