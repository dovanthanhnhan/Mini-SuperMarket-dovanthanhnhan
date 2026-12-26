# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 5 – ADO.NET Nâng cao, Stored Procedure & Giao dịch POS Checkout (`SqlTransaction` / chuẩn ACID)

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống & Tầng Dữ liệu ADO.NET

Solution gồm 4 project (kết hợp EF Core sẵn có và ADO.NET thuần `Microsoft.Data.SqlClient`):

* **`Lab05_Tiet1_AdoNet` (Console – .NET 9.0):** Thực hành nền tảng ADO.NET (`ExecuteScalar`, `ExecuteNonQuery` + `SqlParameter`, `SqlDataReader`).
* **`Lab05_Tiet4_Transaction` (Console – .NET 9.0):** Thực hành điều khiển giao dịch với `SqlTransaction` và kiểm chứng `Rollback()` theo chuẩn ACID.
* **`MiniSupermarket.API` (Backend – .NET 9.0):** Bổ sung 3 Controller sử dụng ADO.NET thuần (`AdoProductController`, `ReportsController`, `CheckoutController`) kết nối SQL Server (`MiniSupermarketDb`).
* **`MiniSupermarket.WinForms` (Frontend Client – .NET Framework 4.7.2):** Ứng dụng WinForms Shell hiện có.

**Chuỗi kết nối sử dụng (`appsettings.json`):**

```text
Server=localhost\SQLEXPRESS;Database=MiniSupermarketDb;Trusted_Connection=True;TrustServerCertificate=True;
```

---

## 🧭 2. Luồng Xử lý ADO.NET & Giao dịch `SqlTransaction`

```text
┌─────────────────────────────────────────────────────────────────────────────┐
│                    C# (.NET 9.0 Web API / Console App)                      │
├──────────────────────────────────────┬──────────────────────────────────────┤
│  Connected Mode (SqlDataReader)      │  Disconnected Mode (DataTable)       │
│  - Mở SqlConnection                  │  - SqlDataAdapter.Fill(dataTable)    │
│  - Đọc tuần tự Forward-Only          │  - Tự mở -> đổ vào RAM -> tự đóng    │
│  - Tốn ít RAM (Barcode, Report)      │  - Xử lý ngoại tuyến trên RAM        │
├──────────────────────────────────────┴──────────────────────────────────────┤
│                       POS Checkout (SqlTransaction)                         │
│  BeginTransaction()                                                         │
│    1. INSERT Orders (OUTPUT INSERTED.OrderId) -> ExecuteScalar()            │
│    2. Kiểm tra tồn kho & INSERT OrderDetails                                │
│    3. UPDATE Products (trừ StockQuantity)                                   │
│    4. UPDATE Customers (cộng RewardPoints = FinalAmount / 10.000)           │
│  Thành công -> Commit()   |   Có bất kỳ lỗi nào -> Rollback() (ACID)        │
└─────────────────────────────────────────────────────────────────────────────┘
```

---

## 📂 3. Nội dung Thực hành theo 5 Tiết

| Tiết | Chủ đề | Project / File chính | Trọng tâm |
| :--- | :--- | :--- | :--- |
| **Tiết 1** | Kiến trúc ADO.NET căn bản | `Lab05_Tiet1_AdoNet/Program.cs`<br>`Exercises/Bai1_DemSanPham_Scalar.cs`<br>`Exercises/Bai2_CapNhatTonKho_NonQuery.cs`<br>`Exercises/Bai3_DocDanhSach_DataReader.cs` | `SqlConnection`, `SqlCommand`, `SqlParameter` chống SQL Injection, `ExecuteScalar()`, `ExecuteNonQuery()`, `ExecuteReader()`, xử lý `DBNull.Value` |
| **Tiết 2** | Tra cứu Barcode & `DataTable` | `MiniSupermarket.API/Controllers/AdoProductController.cs` | Connected Mode (`SqlDataReader`) và Disconnected Mode (`SqlDataAdapter` + `DataTable`) |
| **Tiết 3** | Stored Procedure & Báo cáo | `Database/Lab05_Tiet3_StoredProcedures.sql`<br>`Models/CashierRevenueDto.cs`<br>`Controllers/ReportsController.cs` | Tạo 3 Stored Procedure trên SQL Server, gọi từ C# bằng `CommandType.StoredProcedure` |
| **Tiết 4** | Chuẩn ACID & `SqlTransaction` | `Lab05_Tiet4_Transaction/Program.cs` | Mô phỏng trừ kho SP 1 → giả lập lỗi hết hàng → `Rollback()` và đối chiếu tồn kho trước/sau |
| **Tiết 5** | API Checkout đa bảng | `Models/CheckoutDtos.cs`<br>`Controllers/CheckoutController.cs` | Thanh toán POS (`Commit` / `Rollback`) & Bài mở rộng hủy hóa đơn hoàn trả tồn kho |

---

## 🗄️ 4. Danh sách Stored Procedure (Tiết 3)

Script tạo thủ tục: `Database/Lab05_Tiet3_StoredProcedures.sql` (database: `MiniSupermarketDb`)

| Tên Stored Procedure | Tham số | Chức năng |
| :--- | :--- | :--- |
| `sp_GetRevenueByCashier` | Không có | Thống kê số đơn, tổng doanh thu, tổng điểm thưởng theo từng thu ngân |
| `sp_GetRevenueByDateRange` | `@FromDate`, `@ToDate` | **Bài tập 3.1:** Thống kê doanh thu theo khoảng ngày |
| `sp_GetTop5SellingProducts` | Không có | **Bài tập 3.2:** Top 5 sản phẩm bán chạy nhất |

---

## 🌐 5. Danh sách API Endpoints Mới (`https://localhost:7087/api/`)

| Nhóm | Method & Route | Kỹ thuật ADO.NET | Chức năng |
| :--- | :--- | :--- | :--- |
| AdoProduct | `GET /api/ado-products/barcode/{barcode}` | `SqlDataReader` | Tra cứu sản phẩm theo mã vạch (`200 OK` / `404 Not Found`) |
| AdoProduct | `GET /api/ado-products/disconnected-cache` | `SqlDataAdapter` + `DataTable` | Tải danh sách sản phẩm lưu đệm trên RAM |
| AdoProduct | `GET /api/ado-products/filter-stock?minStock=50` | `SqlDataReader` | **Bài tập 2.1:** Lọc sản phẩm tồn kho `<= minStock` |
| AdoProduct | `GET /api/ado-products/count-by-category` | `SqlDataAdapter` + `DataTable` | **Bài tập 2.2:** Đếm số lượng sản phẩm theo `CategoryId` |
| Reports | `GET /api/reports/revenue-by-cashier` | `StoredProcedure` + `SqlDataReader` | Báo cáo doanh thu theo thu ngân |
| Reports | `GET /api/reports/revenue-by-date-range?fromDate=...&toDate=...` | `StoredProcedure` + `SqlParameter` | **Bài tập 3.1:** Báo cáo doanh thu theo khoảng ngày |
| Reports | `GET /api/reports/top-selling-products` | `StoredProcedure` + `SqlDataReader` | **Bài tập 3.2:** Top 5 sản phẩm bán chạy nhất |
| Checkout | `POST /api/checkout` | `SqlTransaction` | Thanh toán POS: tạo `Orders`, `OrderDetails`, trừ kho, cộng điểm |
| Checkout | `DELETE /api/checkout/cancel/{orderId}` | `SqlTransaction` | **Bài mở rộng:** Hủy đơn hàng, hoàn trả tồn kho & trừ lại điểm |

> **Lưu ý:** DTO của `CheckoutController` được đặt tên `PosCheckoutRequestDto` (trong `Models/CheckoutDtos.cs`) để không trùng với `CheckoutRequestDto` sẵn có trong `OrdersController.cs` và tránh lỗi xung đột SchemaId trên Swagger.

---

## 📂 6. Cấu trúc Solution (cập nhật Buổi 5)

```text
Mini-SuperMarket-dovanthanhnhan/
│
├── Database/
│   └── Lab05_Tiet3_StoredProcedures.sql
│
├── Lab05_Tiet1_AdoNet/
│   ├── Lab05_Tiet1_AdoNet.csproj
│   ├── Program.cs
│   └── Exercises/
│       ├── Bai1_DemSanPham_Scalar.cs
│       ├── Bai2_CapNhatTonKho_NonQuery.cs
│       └── Bai3_DocDanhSach_DataReader.cs
│
├── Lab05_Tiet4_Transaction/
│   ├── Lab05_Tiet4_Transaction.csproj
│   └── Program.cs
│
├── MiniSupermarket.API/
│   ├── Controllers/
│   │   ├── AdoProductController.cs      (Tiết 2)
│   │   ├── CheckoutController.cs        (Tiết 5)
│   │   ├── ReportsController.cs         (Tiết 3)
│   │   ├── AuthController.cs
│   │   ├── CategoriesController.cs
│   │   ├── CustomersController.cs
│   │   ├── OrdersController.cs
│   │   ├── ProductsController.cs
│   │   └── UsersController.cs
│   ├── Models/
│   │   ├── CashierRevenueDto.cs         (Tiết 3)
│   │   └── CheckoutDtos.cs              (Tiết 5)
│   ├── appsettings.json
│   └── Program.cs
│
├── MiniSupermarket.WinForms/
├── Mini-SuperMarket-dovanthanhnhan.sln
└── README.md
```

---

## 🚀 7. Hướng dẫn Chạy và Kiểm thử

### 7.1. Chạy bài thực hành Console (Tiết 1 & Tiết 4)
```powershell
# Tiết 1: Menu 3 bài ADO.NET căn bản
dotnet run --project Lab05_Tiet1_AdoNet --no-restore

# Tiết 4: Kiểm chứng Rollback với SqlTransaction
dotnet run --project Lab05_Tiet4_Transaction --no-restore
```

### 7.2. Tạo Stored Procedure (Tiết 3)
Mở `Database/Lab05_Tiet3_StoredProcedures.sql` trong **SSMS** (chọn DB `MiniSupermarketDb`) nhấn **F5**, hoặc chạy lệnh:
```powershell
sqlcmd -S localhost\SQLEXPRESS -E -C -i Database\Lab05_Tiet3_StoredProcedures.sql
```

### 7.3. Kiểm thử Web API trên Swagger (Tiết 2, 3, 5)
1. Mở `Mini-SuperMarket-dovanthanhnhan.sln` bằng Visual Studio.
2. Chọn startup project **`MiniSupermarket.API`** (profile **`https`**) → nhấn **F5**.
3. Mở Swagger tại `https://localhost:7087/swagger`.
4. Kiểm thử 2 kịch bản cho `POST /api/checkout`:
   * **Kịch bản 1 – Hợp lệ (`200 OK`, Commit):**
     ```json
     {
       "cashierUsername": "cashier01",
       "customerId": 1,
       "items": [
         { "productId": 1, "quantity": 2, "unitPrice": 165000 },
         { "productId": 5, "quantity": 3, "unitPrice": 95000 }
       ]
     }
     ```
   * **Kịch bản 2 – Vượt tồn kho (`400 BadRequest`, Rollback):**
     ```json
     {
       "cashierUsername": "cashier01",
       "customerId": 1,
       "items": [
         { "productId": 1, "quantity": 1, "unitPrice": 165000 },
         { "productId": 2, "quantity": 999, "unitPrice": 135000 }
       ]
     }
     ```
   * **Kịch bản 3 – Hủy đơn hàng (`DELETE /api/checkout/cancel/{orderId}`):** Nhập `orderId` vừa tạo ở Kịch bản 1 → hoàn trả tồn kho và trừ lại điểm thưởng.

---

## ✅ 8. Checklist Nghiệm thu Buổi 5

* [x] **Tiết 1:** Hoàn thành `Lab05_Tiet1_AdoNet` (`ExecuteScalar`, `ExecuteNonQuery` + `SqlParameter`, `SqlDataReader`).
* [x] **Tiết 2:** Hoàn thành `AdoProductController` (`barcode`, `disconnected-cache`, `filter-stock`, `count-by-category`).
* [x] **Tiết 3:** Tạo 3 Stored Procedure trên SQL Server và hoàn thành `ReportsController`.
* [x] **Tiết 4:** Hoàn thành `Lab05_Tiet4_Transaction`, kiểm chứng dữ liệu giữ nguyên khi `Rollback()`.
* [x] **Tiết 5:** Hoàn thành `CheckoutController` (`POST /api/checkout` & `DELETE /api/checkout/cancel/{orderId}`).
* [x] Build sạch cả 3 project (`Lab05_Tiet1_AdoNet`, `Lab05_Tiet4_Transaction`, `MiniSupermarket.API`) — `0 Warning(s), 0 Error(s)`.

---

## 👨‍💻 9. Tác giả

* **Họ tên sinh viên:** Đỗ Văn Thành Nhân
* **Mã sinh viên:** 2124110200
* **Lớp học phần:** CCQ2411F
