---

## 🗄️ 7. Cập nhật Buổi 3: Tích hợp SQL Server & Entity Framework Core Code-First

- **Cài đặt NuGet Packages (`MiniSupermarket.API`):**
  - `Microsoft.EntityFrameworkCore.SqlServer` (9.0.0).
  - `Microsoft.EntityFrameworkCore.Tools` (9.0.0).
  - `Microsoft.EntityFrameworkCore.Design` (9.0.0).

- **Models & DbContext (6 thực thể chuẩn 3NF - Chủ đề Pet Mart):**
  - `User.cs`: Thực thể tài khoản nhân viên và phân quyền (`Admin`, `Cashier`, `Warehouse`).
  - `Category.cs`: Ánh xạ bảng `Categories` và quan hệ 1-N với `Product`.
  - `Product.cs`: Thực thể sản phẩm, khóa ngoại `CategoryId` và thuộc tính `IsLowStock` cảnh báo tồn kho.
  - `Customer.cs`: Ánh xạ bảng `Customers` và quan hệ 1-N với `Order`.
  - `Order.cs` & `OrderDetail.cs`: Thực thể hóa đơn bán lẻ và chi tiết hóa đơn.
  - `SupermarketDbContext.cs`: Khai báo 6 `DbSet`, cấu hình Unique Index và nạp Data Seeding toàn diện (15 Users, 15 Categories, 20 Products, 15 Customers, 15 Orders, 18 OrderDetails cho Tiệm Tạp hóa Chăm sóc Thú cưng Pet Mart).

- **Cấu hình & Controllers:**
  - `appsettings.json` (`localhost\SQLEXPRESS`) và `Program.cs`: Cấu hình chuỗi kết nối SQL Server và đăng ký `AddDbContext<SupermarketDbContext>`.
  - `CategoriesController.cs` & `CustomersController.cs`: Chuyển từ In-Memory sang Entity Framework Core với `async/await`, `AsNoTracking()` và LINQ.
  - `ProductsController.cs`: Bổ sung API lấy danh sách sản phẩm kèm tên danh mục (`GET /api/products/with-category`) bằng Eager Loading (`.Include()`).

- **EF Core Migrations:**
  - Chạy `Add-Migration InitFullDatabaseWithSeedData`.
  - Chạy `Update-Database` để khởi tạo cơ sở dữ liệu `MiniSupermarketDb` trên SQL Server.

---

**Kết quả:** Hoàn thành bài thực hành Buổi 3 về tích hợp SQL Server với Entity Framework Core Code-First, khởi tạo 6 bảng dữ liệu chuẩn 3NF kèm Data Seeding Pet Mart, và đồng bộ dữ liệu bền vững giữa WinForms Client, Web API và SQL Server.