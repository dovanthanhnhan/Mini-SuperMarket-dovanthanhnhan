using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class InitFullDatabaseWithSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RewardPoints = table.Column<int>(type: "int", nullable: false),
                    MembershipRank = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    CashierUsername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TotalItems = table.Column<int>(type: "int", nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RewardPoints = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Thức ăn hạt cho Chó", "Hạt khô dinh dưỡng cho chó con, chó trưởng thành các giống" },
                    { 2, "Thức ăn hạt cho Mèo", "Hạt khô cho mèo mọi lứa tuổi, hỗ trợ tiêu hóa và lông mượt" },
                    { 3, "Pate & Thức ăn ướt", "Pate lon, gói sốt thịt cá cho chó mèo" },
                    { 4, "Bánh thưởng & Snack thú cưng", "Xương gặm sạch răng, súp thưởng, bánh quy cho thú cưng" },
                    { 5, "Cát vệ sinh & Khay vệ sinh", "Cát đất sét, cát đậu nành, xẻng xúc và khay vệ sinh mèo" },
                    { 6, "Sữa tắm & Chăm sóc lông", "Sữa tắm khử mùi, dầu xả mượt lông, xịt dưỡng lông" },
                    { 7, "Thuốc thú y & Vitamin", "Thuốc nhỏ gáy trị ve rận, tẩy giun, vitamin tổng hợp" },
                    { 8, "Vòng cổ, Dây dắt & Rọ mõm", "Dây dắt yếm ngực, vòng cổ gắn chuông, rọ mõm an toàn" },
                    { 9, "Đồ chơi cho Chó & Mèo", "Cần câu mèo, bóng cao su, dây thừng gặm, trụ cào móng" },
                    { 10, "Chuồng, Lồng & Nệm ngủ", "Nệm bông êm ái, lồng vận chuyển hàng không, nhà cây mèo" },
                    { 11, "Bát ăn & Bình uống nước", "Bát inox chống trượt, bình nước tự động, máy lọc nước" },
                    { 12, "Quần áo & Phụ kiện thời trang", "Áo thun, áo mưa, nơ cổ, giày đi mưa cho thú cưng" },
                    { 13, "Dụng cụ chải lông & Cắt móng", "Lược chải lông rụng, kềm cắt móng, bàn chải đánh răng" },
                    { 14, "Vệ sinh khử mùi chuồng trại", "Xịt khử mùi sinh học, tã lót vệ sinh, dung dịch lau sàn" },
                    { 15, "Vật tư đóng gói Pet Mart", "Túi đựng sản phẩm, giấy in hóa đơn K80, tem nhãn mã vạch" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, "123 Lê Lợi, Phường Bến Thành, TP. Hồ Chí Minh", "Trần Văn Hoàng", "Bạc", "0903123456", 120 },
                    { 2, "45 Điện Biên Phủ, Phường Gia Định, TP. Hồ Chí Minh", "Nguyễn Thị Kim Loan", "Vàng", "0918234567", 350 },
                    { 3, "88 Nam Kỳ Khởi Nghĩa, Phường Xuân Hòa, TP. Hồ Chí Minh", "Lê Minh Trí", "Chuẩn", "0977345678", 45 },
                    { 4, "102 Quang Trung, Phường Gò Vấp, TP. Hồ Chí Minh", "Phạm Hồng Nhung", "Bạch Kim", "0988456789", 520 },
                    { 5, "15 Phan Xích Long, Phường Cầu Kiệu, TP. Hồ Chí Minh", "Võ Thành Nam", "Chuẩn", "0909567890", 80 },
                    { 6, "234 Hoàng Văn Thụ, Phường Tân Sơn Nhất, TP. Hồ Chí Minh", "Đỗ Thị Mỹ Duyên", "Bạc", "0933678901", 210 },
                    { 7, "312 Ba Tháng Hai, Phường Diên Hồng, TP. Hồ Chí Minh", "Hoàng Quốc Bảo", "Chuẩn", "0944789012", 15 },
                    { 8, "56 Nguyễn Thị Thập, Phường Tân Hưng, TP. Hồ Chí Minh", "Bùi Lan Hương", "Vàng", "0966890123", 410 },
                    { 9, "79 Kinh Dương Vương, Phường An Lạc, TP. Hồ Chí Minh", "Đặng Tuấn Kiệt", "Chuẩn", "0922901234", 95 },
                    { 10, "18 Hoàng Diệu, Phường Khánh Hội, TP. Hồ Chí Minh", "Ngô Thanh Vân", "Bạch Kim", "0971012345", 650 },
                    { 11, "405 Lê Văn Khương, Phường Thới An, TP. Hồ Chí Minh", "Trương Đình Trọng", "Chuẩn", "0982123456", 30 },
                    { 12, "123 Long Thuận, Phường Long Phước, TP. Hồ Chí Minh", "Lý Mỹ Lệ", "Bạc", "0904234567", 180 },
                    { 13, "67 Lũy Bán Bích, Phường Phú Thạnh, TP. Hồ Chí Minh", "Vũ Đức Thịnh", "Bạc", "0915345678", 290 },
                    { 14, "142 Phạm Thế Hiển, Phường Bình Đông, TP. Hồ Chí Minh", "Phan Bích Thủy", "Vàng", "0936456789", 480 },
                    { 15, "89 An Dương Vương, Phường Chợ Quán, TP. Hồ Chí Minh", "Dương Gia Huy", "Chuẩn", "0977567890", 0 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Nguyễn Quản Trị", true, "admin@123", "Admin", "admin" },
                    { 2, "Trần Cửa Hàng Trưởng", true, "manager@123", "Admin", "manager01" },
                    { 3, "Lê Thu Ngân 1", true, "cashier@123", "Cashier", "cashier01" },
                    { 4, "Phạm Thu Ngân 2", true, "cashier@123", "Cashier", "cashier02" },
                    { 5, "Hoàng Thu Ngân 3", true, "cashier@123", "Cashier", "cashier03" },
                    { 6, "Vũ Thu Ngân 4", true, "cashier@123", "Cashier", "cashier04" },
                    { 7, "Đỗ Thu Ngân 5", true, "cashier@123", "Cashier", "cashier05" },
                    { 8, "Ngô Thu Ngân 6", true, "cashier@123", "Cashier", "cashier06" },
                    { 9, "Bùi Thu Ngân 7", true, "cashier@123", "Cashier", "cashier07" },
                    { 10, "Đặng Thủ Kho 1", true, "wh@123", "Warehouse", "warehouse01" },
                    { 11, "Trương Thủ Kho 2", true, "wh@123", "Warehouse", "warehouse02" },
                    { 12, "Lý Kiểm Kê", true, "wh@123", "Warehouse", "warehouse03" },
                    { 13, "Mai Thu Ngân 8", true, "cashier@123", "Cashier", "cashier08" },
                    { 14, "Dương Thu Ngân 9", true, "cashier@123", "Cashier", "cashier09" },
                    { 15, "Hồ Nhân Viên Nghỉ Việc", false, "lock@123", "Cashier", "staff_lock" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 1, "cashier01", new DateTime(2026, 10, 1, 8, 30, 0, 0, DateTimeKind.Unspecified), 1, 57000m, "HD20261001-001", 5, 3 },
                    { 2, "cashier01", new DateTime(2026, 10, 1, 9, 15, 0, 0, DateTimeKind.Unspecified), 2, 145000m, "HD20261001-002", 14, 2 },
                    { 3, "cashier02", new DateTime(2026, 10, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), 3, 45000m, "HD20261001-003", 4, 10 },
                    { 4, "cashier02", new DateTime(2026, 10, 2, 8, 45, 0, 0, DateTimeKind.Unspecified), 4, 138000m, "HD20261002-001", 13, 4 },
                    { 5, "cashier03", new DateTime(2026, 10, 2, 11, 20, 0, 0, DateTimeKind.Unspecified), 5, 69000m, "HD20261002-002", 6, 2 },
                    { 6, "cashier03", new DateTime(2026, 10, 3, 14, 10, 0, 0, DateTimeKind.Unspecified), 6, 53500m, "HD20261003-001", 5, 3 },
                    { 7, "cashier04", new DateTime(2026, 10, 3, 16, 40, 0, 0, DateTimeKind.Unspecified), 7, 30000m, "HD20261003-002", 3, 5 },
                    { 8, "cashier04", new DateTime(2026, 10, 4, 9, 5, 0, 0, DateTimeKind.Unspecified), 8, 155000m, "HD20261004-001", 15, 2 },
                    { 9, "cashier05", new DateTime(2026, 10, 4, 13, 30, 0, 0, DateTimeKind.Unspecified), 9, 48500m, "HD20261004-002", 4, 4 },
                    { 10, "cashier05", new DateTime(2026, 10, 5, 10, 50, 0, 0, DateTimeKind.Unspecified), 10, 168000m, "HD20261005-001", 16, 6 },
                    { 11, "cashier06", new DateTime(2026, 10, 5, 17, 15, 0, 0, DateTimeKind.Unspecified), 11, 36000m, "HD20261005-002", 3, 8 },
                    { 12, "cashier06", new DateTime(2026, 10, 6, 8, 20, 0, 0, DateTimeKind.Unspecified), 12, 108000m, "HD20261006-001", 10, 2 },
                    { 13, "cashier07", new DateTime(2026, 10, 6, 15, 0, 0, 0, DateTimeKind.Unspecified), 13, 78000m, "HD20261006-002", 7, 3 },
                    { 14, "cashier07", new DateTime(2026, 10, 7, 12, 10, 0, 0, DateTimeKind.Unspecified), 14, 125000m, "HD20261007-001", 12, 1 },
                    { 15, "cashier01", new DateTime(2026, 10, 7, 18, 45, 0, 0, DateTimeKind.Unspecified), 15, 40000m, "HD20261007-002", 4, 4 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "893456789001", 1, 165000m, "Hạt Royal Canin Mini Adult Cho Chó Nhỏ 800g", 60 },
                    { 2, "893456789002", 1, 135000m, "Hạt Pedigree Vị Thịt Bò & Rau Củ 1.5kg", 45 },
                    { 3, "893456789003", 1, 38000m, "Hạt Ganador Cho Chó Con Vị Sữa 400g", 100 },
                    { 4, "893456789004", 2, 115000m, "Hạt Whiskas Vị Cá Biển Cho Mèo 1.2kg", 75 },
                    { 5, "893456789005", 2, 95000m, "Hạt Me-O Vị Cá Ngừ Cho Mèo 1.1kg", 90 },
                    { 6, "893456789006", 3, 14000m, "Pate Whiskas Gói 80g Vị Cá Ngừ", 250 },
                    { 7, "893456789007", 3, 32000m, "Pate Snappy Tom Lon 400g Cho Mèo", 140 },
                    { 8, "893456789008", 4, 42000m, "Súp Thưởng Ciao Churu Túi 4 Tuýp", 180 },
                    { 9, "893456789009", 4, 35000m, "Xương Gặm Sạch Răng Orgo Cho Chó 90g", 110 },
                    { 10, "893456789010", 5, 89000m, "Cát Vệ Sinh Đậu Nành Tofu 6L Hương Trà Xanh", 80 },
                    { 11, "893456789011", 5, 55000m, "Cát Đất Sét Vón Cục Meow Cat 5L", 120 },
                    { 12, "893456789012", 6, 98000m, "Sữa Tắm SOS Cho Chó Mèo Lông Trắng 530ml", 55 },
                    { 13, "893456789013", 6, 145000m, "Sữa Tắm Joyce & Dolls Dưỡng Lông Mềm Mượt 400ml", 40 },
                    { 14, "893456789014", 7, 160000m, "Nhỏ Gáy Trị Ve Rận Frontline Plus Cho Chó", 65 },
                    { 15, "893456789015", 7, 210000m, "Gel Dinh Dưỡng Virbac Nutri-Plus 120g", 35 },
                    { 16, "893456789016", 8, 85000m, "Dây Dắt Yếm Ngực Phản Quang Kèm Dây 1.5m", 70 },
                    { 17, "893456789017", 9, 25000m, "Cần Câu Mèo Gắn Lông Vũ & Chuông", 130 },
                    { 18, "893456789018", 10, 185000m, "Nệm Ngủ Tròn Nhung Mềm Cho Thú Cưng Size M", 30 },
                    { 19, "893456789019", 11, 75000m, "Bát Ăn Đôi Inox Chống Trượt Cho Chó Mèo", 85 },
                    { 20, "893456789020", 13, 65000m, "Lược Chải Lông Rụng Nút Bấm Tự Đẩy", 95 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 10000m, 1, 5, 1, 10000m },
                    { 2, 12500m, 1, 1, 1, 12500m },
                    { 3, 34500m, 1, 9, 1, 34500m },
                    { 4, 135000m, 2, 2, 1, 135000m },
                    { 5, 10000m, 2, 5, 1, 10000m },
                    { 6, 45000m, 3, 13, 10, 4500m },
                    { 7, 138000m, 4, 9, 4, 34500m },
                    { 8, 34500m, 5, 9, 1, 34500m },
                    { 9, 34500m, 5, 9, 1, 34500m },
                    { 10, 53500m, 6, 4, 1, 53500m },
                    { 11, 30000m, 7, 6, 5, 6000m },
                    { 12, 125000m, 8, 16, 1, 125000m },
                    { 13, 30000m, 8, 17, 1, 30000m },
                    { 14, 30000m, 9, 3, 2, 15000m },
                    { 15, 11000m, 9, 7, 1, 11000m },
                    { 16, 108000m, 10, 4, 2, 54000m },
                    { 17, 60000m, 10, 18, 2, 30000m },
                    { 18, 125000m, 14, 16, 1, 125000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_CategoryName",
                table: "Categories",
                column: "CategoryName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderCode",
                table: "Orders",
                column: "OrderCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
