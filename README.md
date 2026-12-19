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


---

## Kiến trúc Giao diện WinForms Shell & Phân quyền RBAC (Buổi 4)

### 1. Kiến trúc Single-Form Shell (`FormMainShell`)
- **`panelSidebar`** (trái, rộng `230px`): Thanh điều hướng chứa logo `MiniMart POS`, các nút chức năng (`btnPOS`, `btnCategory`, `btnProduct`, `btnCustomer`, `btnReports`, `btnUserManage`) và nút đăng xuất (`btnLogout`).
- **`panelTopHeader`** (trên, cao `60px`): Hiển thị tiêu đề màn hình hiện tại (`lblTitle`) và thông tin phiên đăng nhập (`lblUserInfo`).
- **`panelMainContent`** (trung tâm, `Dock = Fill`): Vùng chứa nhúng động các Form con (`TopLevel = false`, `FormBorderStyle = FormBorderStyle.None`, `Dock = DockStyle.Fill`).

### 2. Danh sách các Form con động
1. `FormPOS`: Màn hình bán hàng quầy thu ngân (quét mã vạch, giỏ hàng, tính tiền thừa, thanh toán).
2. `FormCategoryManagement`: Quản lý danh mục nhóm hàng.
3. `FormProductManagement`: Quản lý thông tin sản phẩm & tồn kho.
4. `FormCustomerManagement`: Quản lý khách hàng & tích điểm.
5. `FormQuickReport`: Báo cáo doanh thu nhanh & KPI theo ngày.
6. `FormUserManagement`: Quản trị tài khoản & phân quyền người dùng.

### 3. Bảng phân quyền 3 vai trò (RBAC)
| Vai trò (Role) | Form khởi chạy mặc định | Các Form được cấp phép mở | Quyền hạn bị chặn |
| :--- | :--- | :--- | :--- |
| **Admin** | `FormCategoryManagement` | Toàn bộ 6 Form (`FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormQuickReport`, `FormUserManagement`) | Không bị chặn |
| **Cashier** | `FormPOS` | `FormPOS`, `FormCustomerManagement` | Quản lý danh mục, sản phẩm, báo cáo doanh thu, quản trị tài khoản |
| **Warehouse** | `FormProductManagement` | `FormProductManagement`, `FormCategoryManagement` | Bán hàng POS, khách hàng, báo cáo doanh thu, quản trị tài khoản |
