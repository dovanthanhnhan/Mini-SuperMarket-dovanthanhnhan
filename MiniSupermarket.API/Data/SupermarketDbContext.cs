using System;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unique Indexes
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
            modelBuilder.Entity<Category>().HasIndex(c => c.CategoryName).IsUnique();
            modelBuilder.Entity<Product>().HasIndex(p => p.Barcode).IsUnique();
            modelBuilder.Entity<Customer>().HasIndex(c => c.PhoneNumber).IsUnique();
            modelBuilder.Entity<Order>().HasIndex(o => o.OrderCode).IsUnique();

            // 1. Users (15)
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin", PasswordHash = "admin@123", FullName = "Nguyễn Quản Trị", Role = "Admin", IsActive = true },
                new User { UserId = 2, Username = "manager01", PasswordHash = "manager@123", FullName = "Trần Cửa Hàng Trưởng", Role = "Admin", IsActive = true },
                new User { UserId = 3, Username = "cashier01", PasswordHash = "cashier@123", FullName = "Lê Thu Ngân 1", Role = "Cashier", IsActive = true },
                new User { UserId = 4, Username = "cashier02", PasswordHash = "cashier@123", FullName = "Phạm Thu Ngân 2", Role = "Cashier", IsActive = true },
                new User { UserId = 5, Username = "cashier03", PasswordHash = "cashier@123", FullName = "Hoàng Thu Ngân 3", Role = "Cashier", IsActive = true },
                new User { UserId = 6, Username = "cashier04", PasswordHash = "cashier@123", FullName = "Vũ Thu Ngân 4", Role = "Cashier", IsActive = true },
                new User { UserId = 7, Username = "cashier05", PasswordHash = "cashier@123", FullName = "Đỗ Thu Ngân 5", Role = "Cashier", IsActive = true },
                new User { UserId = 8, Username = "cashier06", PasswordHash = "cashier@123", FullName = "Ngô Thu Ngân 6", Role = "Cashier", IsActive = true },
                new User { UserId = 9, Username = "cashier07", PasswordHash = "cashier@123", FullName = "Bùi Thu Ngân 7", Role = "Cashier", IsActive = true },
                new User { UserId = 10, Username = "warehouse01", PasswordHash = "wh@123", FullName = "Đặng Thủ Kho 1", Role = "Warehouse", IsActive = true },
                new User { UserId = 11, Username = "warehouse02", PasswordHash = "wh@123", FullName = "Trương Thủ Kho 2", Role = "Warehouse", IsActive = true },
                new User { UserId = 12, Username = "warehouse03", PasswordHash = "wh@123", FullName = "Lý Kiểm Kê", Role = "Warehouse", IsActive = true },
                new User { UserId = 13, Username = "cashier08", PasswordHash = "cashier@123", FullName = "Mai Thu Ngân 8", Role = "Cashier", IsActive = true },
                new User { UserId = 14, Username = "cashier09", PasswordHash = "cashier@123", FullName = "Dương Thu Ngân 9", Role = "Cashier", IsActive = true },
                new User { UserId = 15, Username = "staff_lock", PasswordHash = "lock@123", FullName = "Hồ Nhân Viên Nghỉ Việc", Role = "Cashier", IsActive = false }
            );

            // 2. Categories (15 Nhóm hàng Tiệm Tạp hóa Chăm sóc Thú cưng Pet Mart)
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Thức ăn hạt cho Chó", Description = "Hạt khô dinh dưỡng cho chó con, chó trưởng thành các giống" },
                new Category { CategoryId = 2, CategoryName = "Thức ăn hạt cho Mèo", Description = "Hạt khô cho mèo mọi lứa tuổi, hỗ trợ tiêu hóa và lông mượt" },
                new Category { CategoryId = 3, CategoryName = "Pate & Thức ăn ướt", Description = "Pate lon, gói sốt thịt cá cho chó mèo" },
                new Category { CategoryId = 4, CategoryName = "Bánh thưởng & Snack thú cưng", Description = "Xương gặm sạch răng, súp thưởng, bánh quy cho thú cưng" },
                new Category { CategoryId = 5, CategoryName = "Cát vệ sinh & Khay vệ sinh", Description = "Cát đất sét, cát đậu nành, xẻng xúc và khay vệ sinh mèo" },
                new Category { CategoryId = 6, CategoryName = "Sữa tắm & Chăm sóc lông", Description = "Sữa tắm khử mùi, dầu xả mượt lông, xịt dưỡng lông" },
                new Category { CategoryId = 7, CategoryName = "Thuốc thú y & Vitamin", Description = "Thuốc nhỏ gáy trị ve rận, tẩy giun, vitamin tổng hợp" },
                new Category { CategoryId = 8, CategoryName = "Vòng cổ, Dây dắt & Rọ mõm", Description = "Dây dắt yếm ngực, vòng cổ gắn chuông, rọ mõm an toàn" },
                new Category { CategoryId = 9, CategoryName = "Đồ chơi cho Chó & Mèo", Description = "Cần câu mèo, bóng cao su, dây thừng gặm, trụ cào móng" },
                new Category { CategoryId = 10, CategoryName = "Chuồng, Lồng & Nệm ngủ", Description = "Nệm bông êm ái, lồng vận chuyển hàng không, nhà cây mèo" },
                new Category { CategoryId = 11, CategoryName = "Bát ăn & Bình uống nước", Description = "Bát inox chống trượt, bình nước tự động, máy lọc nước" },
                new Category { CategoryId = 12, CategoryName = "Quần áo & Phụ kiện thời trang", Description = "Áo thun, áo mưa, nơ cổ, giày đi mưa cho thú cưng" },
                new Category { CategoryId = 13, CategoryName = "Dụng cụ chải lông & Cắt móng", Description = "Lược chải lông rụng, kềm cắt móng, bàn chải đánh răng" },
                new Category { CategoryId = 14, CategoryName = "Vệ sinh khử mùi chuồng trại", Description = "Xịt khử mùi sinh học, tã lót vệ sinh, dung dịch lau sàn" },
                new Category { CategoryId = 15, CategoryName = "Vật tư đóng gói Pet Mart", Description = "Túi đựng sản phẩm, giấy in hóa đơn K80, tem nhãn mã vạch" }
            );

            // 3. Products (20 Mặt hàng chăm sóc thú cưng Pet Mart)
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "893456789001", ProductName = "Hạt Royal Canin Mini Adult Cho Chó Nhỏ 800g", Price = 165000m, StockQuantity = 60, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "893456789002", ProductName = "Hạt Pedigree Vị Thịt Bò & Rau Củ 1.5kg", Price = 135000m, StockQuantity = 45, CategoryId = 1 },
                new Product { ProductId = 3, Barcode = "893456789003", ProductName = "Hạt Ganador Cho Chó Con Vị Sữa 400g", Price = 38000m, StockQuantity = 100, CategoryId = 1 },
                new Product { ProductId = 4, Barcode = "893456789004", ProductName = "Hạt Whiskas Vị Cá Biển Cho Mèo 1.2kg", Price = 115000m, StockQuantity = 75, CategoryId = 2 },
                new Product { ProductId = 5, Barcode = "893456789005", ProductName = "Hạt Me-O Vị Cá Ngừ Cho Mèo 1.1kg", Price = 95000m, StockQuantity = 90, CategoryId = 2 },
                new Product { ProductId = 6, Barcode = "893456789006", ProductName = "Pate Whiskas Gói 80g Vị Cá Ngừ", Price = 14000m, StockQuantity = 250, CategoryId = 3 },
                new Product { ProductId = 7, Barcode = "893456789007", ProductName = "Pate Snappy Tom Lon 400g Cho Mèo", Price = 32000m, StockQuantity = 140, CategoryId = 3 },
                new Product { ProductId = 8, Barcode = "893456789008", ProductName = "Súp Thưởng Ciao Churu Túi 4 Tuýp", Price = 42000m, StockQuantity = 180, CategoryId = 4 },
                new Product { ProductId = 9, Barcode = "893456789009", ProductName = "Xương Gặm Sạch Răng Orgo Cho Chó 90g", Price = 35000m, StockQuantity = 110, CategoryId = 4 },
                new Product { ProductId = 10, Barcode = "893456789010", ProductName = "Cát Vệ Sinh Đậu Nành Tofu 6L Hương Trà Xanh", Price = 89000m, StockQuantity = 80, CategoryId = 5 },
                new Product { ProductId = 11, Barcode = "893456789011", ProductName = "Cát Đất Sét Vón Cục Meow Cat 5L", Price = 55000m, StockQuantity = 120, CategoryId = 5 },
                new Product { ProductId = 12, Barcode = "893456789012", ProductName = "Sữa Tắm SOS Cho Chó Mèo Lông Trắng 530ml", Price = 98000m, StockQuantity = 55, CategoryId = 6 },
                new Product { ProductId = 13, Barcode = "893456789013", ProductName = "Sữa Tắm Joyce & Dolls Dưỡng Lông Mềm Mượt 400ml", Price = 145000m, StockQuantity = 40, CategoryId = 6 },
                new Product { ProductId = 14, Barcode = "893456789014", ProductName = "Nhỏ Gáy Trị Ve Rận Frontline Plus Cho Chó", Price = 160000m, StockQuantity = 65, CategoryId = 7 },
                new Product { ProductId = 15, Barcode = "893456789015", ProductName = "Gel Dinh Dưỡng Virbac Nutri-Plus 120g", Price = 210000m, StockQuantity = 35, CategoryId = 7 },
                new Product { ProductId = 16, Barcode = "893456789016", ProductName = "Dây Dắt Yếm Ngực Phản Quang Kèm Dây 1.5m", Price = 85000m, StockQuantity = 70, CategoryId = 8 },
                new Product { ProductId = 17, Barcode = "893456789017", ProductName = "Cần Câu Mèo Gắn Lông Vũ & Chuông", Price = 25000m, StockQuantity = 130, CategoryId = 9 },
                new Product { ProductId = 18, Barcode = "893456789018", ProductName = "Nệm Ngủ Tròn Nhung Mềm Cho Thú Cưng Size M", Price = 185000m, StockQuantity = 30, CategoryId = 10 },
                new Product { ProductId = 19, Barcode = "893456789019", ProductName = "Bát Ăn Đôi Inox Chống Trượt Cho Chó Mèo", Price = 75000m, StockQuantity = 85, CategoryId = 11 },
                new Product { ProductId = 20, Barcode = "893456789020", ProductName = "Lược Chải Lông Rụng Nút Bấm Tự Đẩy", Price = 65000m, StockQuantity = 95, CategoryId = 13 }
            );

            // 4. Customers (15)
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Trần Văn Hoàng", PhoneNumber = "0903123456", Address = "123 Lê Lợi, Phường Bến Thành, TP. Hồ Chí Minh", RewardPoints = 120, MembershipRank = "Bạc" },
                new Customer { CustomerId = 2, CustomerName = "Nguyễn Thị Kim Loan", PhoneNumber = "0918234567", Address = "45 Điện Biên Phủ, Phường Gia Định, TP. Hồ Chí Minh", RewardPoints = 350, MembershipRank = "Vàng" },
                new Customer { CustomerId = 3, CustomerName = "Lê Minh Trí", PhoneNumber = "0977345678", Address = "88 Nam Kỳ Khởi Nghĩa, Phường Xuân Hòa, TP. Hồ Chí Minh", RewardPoints = 45, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "102 Quang Trung, Phường Gò Vấp, TP. Hồ Chí Minh", RewardPoints = 520, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "15 Phan Xích Long, Phường Cầu Kiệu, TP. Hồ Chí Minh", RewardPoints = 80, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 6, CustomerName = "Đỗ Thị Mỹ Duyên", PhoneNumber = "0933678901", Address = "234 Hoàng Văn Thụ, Phường Tân Sơn Nhất, TP. Hồ Chí Minh", RewardPoints = 210, MembershipRank = "Bạc" },
                new Customer { CustomerId = 7, CustomerName = "Hoàng Quốc Bảo", PhoneNumber = "0944789012", Address = "312 Ba Tháng Hai, Phường Diên Hồng, TP. Hồ Chí Minh", RewardPoints = 15, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 8, CustomerName = "Bùi Lan Hương", PhoneNumber = "0966890123", Address = "56 Nguyễn Thị Thập, Phường Tân Hưng, TP. Hồ Chí Minh", RewardPoints = 410, MembershipRank = "Vàng" },
                new Customer { CustomerId = 9, CustomerName = "Đặng Tuấn Kiệt", PhoneNumber = "0922901234", Address = "79 Kinh Dương Vương, Phường An Lạc, TP. Hồ Chí Minh", RewardPoints = 95, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 10, CustomerName = "Ngô Thanh Vân", PhoneNumber = "0971012345", Address = "18 Hoàng Diệu, Phường Khánh Hội, TP. Hồ Chí Minh", RewardPoints = 650, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 11, CustomerName = "Trương Đình Trọng", PhoneNumber = "0982123456", Address = "405 Lê Văn Khương, Phường Thới An, TP. Hồ Chí Minh", RewardPoints = 30, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 12, CustomerName = "Lý Mỹ Lệ", PhoneNumber = "0904234567", Address = "123 Long Thuận, Phường Long Phước, TP. Hồ Chí Minh", RewardPoints = 180, MembershipRank = "Bạc" },
                new Customer { CustomerId = 13, CustomerName = "Vũ Đức Thịnh", PhoneNumber = "0915345678", Address = "67 Lũy Bán Bích, Phường Phú Thạnh, TP. Hồ Chí Minh", RewardPoints = 290, MembershipRank = "Bạc" },
                new Customer { CustomerId = 14, CustomerName = "Phan Bích Thủy", PhoneNumber = "0936456789", Address = "142 Phạm Thế Hiển, Phường Bình Đông, TP. Hồ Chí Minh", RewardPoints = 480, MembershipRank = "Vàng" },
                new Customer { CustomerId = 15, CustomerName = "Dương Gia Huy", PhoneNumber = "0977567890", Address = "89 An Dương Vương, Phường Chợ Quán, TP. Hồ Chí Minh", RewardPoints = 0, MembershipRank = "Chuẩn" }
            );

            // 5. Orders (15)
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderCode = "HD20261001-001", CreatedDate = new DateTime(2026, 10, 1, 8, 30, 0), CustomerId = 1, CashierUsername = "cashier01", TotalItems = 3, FinalAmount = 57000m, RewardPoints = 5 },
                new Order { OrderId = 2, OrderCode = "HD20261001-002", CreatedDate = new DateTime(2026, 10, 1, 9, 15, 0), CustomerId = 2, CashierUsername = "cashier01", TotalItems = 2, FinalAmount = 145000m, RewardPoints = 14 },
                new Order { OrderId = 3, OrderCode = "HD20261001-003", CreatedDate = new DateTime(2026, 10, 1, 10, 0, 0), CustomerId = 3, CashierUsername = "cashier02", TotalItems = 10, FinalAmount = 45000m, RewardPoints = 4 },
                new Order { OrderId = 4, OrderCode = "HD20261002-001", CreatedDate = new DateTime(2026, 10, 2, 8, 45, 0), CustomerId = 4, CashierUsername = "cashier02", TotalItems = 4, FinalAmount = 138000m, RewardPoints = 13 },
                new Order { OrderId = 5, OrderCode = "HD20261002-002", CreatedDate = new DateTime(2026, 10, 2, 11, 20, 0), CustomerId = 5, CashierUsername = "cashier03", TotalItems = 2, FinalAmount = 69000m, RewardPoints = 6 },
                new Order { OrderId = 6, OrderCode = "HD20261003-001", CreatedDate = new DateTime(2026, 10, 3, 14, 10, 0), CustomerId = 6, CashierUsername = "cashier03", TotalItems = 3, FinalAmount = 53500m, RewardPoints = 5 },
                new Order { OrderId = 7, OrderCode = "HD20261003-002", CreatedDate = new DateTime(2026, 10, 3, 16, 40, 0), CustomerId = 7, CashierUsername = "cashier04", TotalItems = 5, FinalAmount = 30000m, RewardPoints = 3 },
                new Order { OrderId = 8, OrderCode = "HD20261004-001", CreatedDate = new DateTime(2026, 10, 4, 9, 5, 0), CustomerId = 8, CashierUsername = "cashier04", TotalItems = 2, FinalAmount = 155000m, RewardPoints = 15 },
                new Order { OrderId = 9, OrderCode = "HD20261004-002", CreatedDate = new DateTime(2026, 10, 4, 13, 30, 0), CustomerId = 9, CashierUsername = "cashier05", TotalItems = 4, FinalAmount = 48500m, RewardPoints = 4 },
                new Order { OrderId = 10, OrderCode = "HD20261005-001", CreatedDate = new DateTime(2026, 10, 5, 10, 50, 0), CustomerId = 10, CashierUsername = "cashier05", TotalItems = 6, FinalAmount = 168000m, RewardPoints = 16 },
                new Order { OrderId = 11, OrderCode = "HD20261005-002", CreatedDate = new DateTime(2026, 10, 5, 17, 15, 0), CustomerId = 11, CashierUsername = "cashier06", TotalItems = 8, FinalAmount = 36000m, RewardPoints = 3 },
                new Order { OrderId = 12, OrderCode = "HD20261006-001", CreatedDate = new DateTime(2026, 10, 6, 8, 20, 0), CustomerId = 12, CashierUsername = "cashier06", TotalItems = 2, FinalAmount = 108000m, RewardPoints = 10 },
                new Order { OrderId = 13, OrderCode = "HD20261006-002", CreatedDate = new DateTime(2026, 10, 6, 15, 0, 0), CustomerId = 13, CashierUsername = "cashier07", TotalItems = 3, FinalAmount = 78000m, RewardPoints = 7 },
                new Order { OrderId = 14, OrderCode = "HD20261007-001", CreatedDate = new DateTime(2026, 10, 7, 12, 10, 0), CustomerId = 14, CashierUsername = "cashier07", TotalItems = 1, FinalAmount = 125000m, RewardPoints = 12 },
                new Order { OrderId = 15, OrderCode = "HD20261007-002", CreatedDate = new DateTime(2026, 10, 7, 18, 45, 0), CustomerId = 15, CashierUsername = "cashier01", TotalItems = 4, FinalAmount = 40000m, RewardPoints = 4 }
            );

            // 6. OrderDetails (18)
            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 5, Quantity = 1, UnitPrice = 10000m, LineTotal = 10000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 12500m, LineTotal = 12500m },
                new OrderDetail { OrderDetailId = 3, OrderId = 1, ProductId = 9, Quantity = 1, UnitPrice = 34500m, LineTotal = 34500m },
                new OrderDetail { OrderDetailId = 4, OrderId = 2, ProductId = 2, Quantity = 1, UnitPrice = 135000m, LineTotal = 135000m },
                new OrderDetail { OrderDetailId = 5, OrderId = 2, ProductId = 5, Quantity = 1, UnitPrice = 10000m, LineTotal = 10000m },
                new OrderDetail { OrderDetailId = 6, OrderId = 3, ProductId = 13, Quantity = 10, UnitPrice = 4500m, LineTotal = 45000m },
                new OrderDetail { OrderDetailId = 7, OrderId = 4, ProductId = 9, Quantity = 4, UnitPrice = 34500m, LineTotal = 138000m },
                new OrderDetail { OrderDetailId = 8, OrderId = 5, ProductId = 9, Quantity = 1, UnitPrice = 34500m, LineTotal = 34500m },
                new OrderDetail { OrderDetailId = 9, OrderId = 5, ProductId = 9, Quantity = 1, UnitPrice = 34500m, LineTotal = 34500m },
                new OrderDetail { OrderDetailId = 10, OrderId = 6, ProductId = 4, Quantity = 1, UnitPrice = 53500m, LineTotal = 53500m },
                new OrderDetail { OrderDetailId = 11, OrderId = 7, ProductId = 6, Quantity = 5, UnitPrice = 6000m, LineTotal = 30000m },
                new OrderDetail { OrderDetailId = 12, OrderId = 8, ProductId = 16, Quantity = 1, UnitPrice = 125000m, LineTotal = 125000m },
                new OrderDetail { OrderDetailId = 13, OrderId = 8, ProductId = 17, Quantity = 1, UnitPrice = 30000m, LineTotal = 30000m },
                new OrderDetail { OrderDetailId = 14, OrderId = 9, ProductId = 3, Quantity = 2, UnitPrice = 15000m, LineTotal = 30000m },
                new OrderDetail { OrderDetailId = 15, OrderId = 9, ProductId = 7, Quantity = 1, UnitPrice = 11000m, LineTotal = 11000m },
                new OrderDetail { OrderDetailId = 16, OrderId = 10, ProductId = 4, Quantity = 2, UnitPrice = 54000m, LineTotal = 108000m },
                new OrderDetail { OrderDetailId = 17, OrderId = 10, ProductId = 18, Quantity = 2, UnitPrice = 30000m, LineTotal = 60000m },
                new OrderDetail { OrderDetailId = 18, OrderId = 14, ProductId = 16, Quantity = 1, UnitPrice = 125000m, LineTotal = 125000m }
            );
        }
    }
}
