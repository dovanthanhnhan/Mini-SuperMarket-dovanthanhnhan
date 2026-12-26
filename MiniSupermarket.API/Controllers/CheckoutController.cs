using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;
using System.Data;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CheckoutController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public CheckoutController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================================================================
        // POST: api/checkout
        // Chức năng: Thanh toán hóa đơn, trừ tồn kho và tích điểm trong 1 Transaction
        // =========================================================================
        [HttpPost]
        public IActionResult ProcessCheckout([FromBody] PosCheckoutRequestDto request)
        {
            if (request == null || request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { message = "Giỏ hàng rỗng, không thể tiến hành thanh toán!" });
            }

            if (string.IsNullOrWhiteSpace(request.CashierUsername))
            {
                return BadRequest(new { message = "Thiếu thông tin tài khoản thu ngân lập hóa đơn!" });
            }

            if (request.Items.Any(i => i.Quantity <= 0 || i.UnitPrice < 0))
            {
                return BadRequest(new { message = "Số lượng phải > 0 và đơn giá không được âm!" });
            }

            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Khởi tạo Transaction (bảo vệ chuẩn ACID cho toàn bộ chuỗi thao tác)
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    decimal finalAmount = request.Items.Sum(i => i.Quantity * i.UnitPrice);
                    int totalItems = request.Items.Sum(i => i.Quantity);

                    // Quy tắc tích điểm siêu thị: Cứ mỗi 10.000đ được tặng 1 điểm thưởng
                    int rewardPoints = (int)(finalAmount / 10000m);

                    // Sinh mã hóa đơn: HD-YYYYMMDD-XXXX
                    string orderCode = $"HD-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}";

                    // BƯỚC 1: TẠO HÓA ĐƠN TỔNG TRONG BẢNG Orders
                    string insertOrderSql = @"
                        INSERT INTO Orders (OrderCode, CreatedDate, CashierUsername, CustomerId, TotalItems, FinalAmount, RewardPoints)
                        OUTPUT INSERTED.OrderId
                        VALUES (@OrderCode, GETDATE(), @CashierUsername, @CustomerId, @TotalItems, @FinalAmount, @RewardPoints)";

                    int orderId;
                    using (SqlCommand cmdOrder = new SqlCommand(insertOrderSql, connection, transaction))
                    {
                        cmdOrder.Parameters.Add("@OrderCode", SqlDbType.NVarChar, 30).Value = orderCode;
                        cmdOrder.Parameters.Add("@CashierUsername", SqlDbType.NVarChar, 50).Value = request.CashierUsername.Trim();
                        cmdOrder.Parameters.Add("@CustomerId", SqlDbType.Int).Value = request.CustomerId;
                        cmdOrder.Parameters.Add("@TotalItems", SqlDbType.Int).Value = totalItems;

                        var amountParam = cmdOrder.Parameters.Add("@FinalAmount", SqlDbType.Decimal);
                        amountParam.Precision = 18;
                        amountParam.Scale = 2;
                        amountParam.Value = finalAmount;

                        cmdOrder.Parameters.Add("@RewardPoints", SqlDbType.Int).Value = rewardPoints;

                        orderId = Convert.ToInt32(cmdOrder.ExecuteScalar());
                    }

                    // BƯỚC 2 & 3: KIỂM TRA TỒN KHO, LƯU CHI TIẾT VÀ TRỪ TỒN KHO
                    foreach (var item in request.Items)
                    {
                        string checkStockSql = "SELECT StockQuantity, ProductName FROM Products WHERE ProductId = @ProductId";
                        int currentStock;
                        string productName;

                        using (SqlCommand cmdCheck = new SqlCommand(checkStockSql, connection, transaction))
                        {
                            cmdCheck.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;

                            using (SqlDataReader reader = cmdCheck.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    throw new InvalidOperationException($"Không tìm thấy sản phẩm có ID: {item.ProductId}");
                                }

                                currentStock = Convert.ToInt32(reader["StockQuantity"]);
                                productName = reader["ProductName"] == DBNull.Value
                                    ? string.Empty
                                    : reader["ProductName"].ToString()!;
                            }
                        }

                        // Nếu số lượng mua vượt quá tồn kho -> ném lỗi để Rollback toàn bộ
                        if (currentStock < item.Quantity)
                        {
                            throw new InvalidOperationException(
                                $"Sản phẩm '{productName}' (ID: {item.ProductId}) không đủ tồn kho! " +
                                $"(Tồn kho thực tế: {currentStock}, Số lượng yêu cầu mua: {item.Quantity})");
                        }

                        string insertDetailSql = @"
                            INSERT INTO OrderDetails (OrderId, ProductId, Quantity, UnitPrice, LineTotal)
                            VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice, @LineTotal)";

                        using (SqlCommand cmdDetail = new SqlCommand(insertDetailSql, connection, transaction))
                        {
                            cmdDetail.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                            cmdDetail.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                            cmdDetail.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;

                            var priceParam = cmdDetail.Parameters.Add("@UnitPrice", SqlDbType.Decimal);
                            priceParam.Precision = 18;
                            priceParam.Scale = 2;
                            priceParam.Value = item.UnitPrice;

                            var lineTotalParam = cmdDetail.Parameters.Add("@LineTotal", SqlDbType.Decimal);
                            lineTotalParam.Precision = 18;
                            lineTotalParam.Scale = 2;
                            lineTotalParam.Value = item.Quantity * item.UnitPrice;

                            cmdDetail.ExecuteNonQuery();
                        }

                        string updateStockSql = @"
                            UPDATE Products
                            SET StockQuantity = StockQuantity - @Qty
                            WHERE ProductId = @ProductId";

                        using (SqlCommand cmdStock = new SqlCommand(updateStockSql, connection, transaction))
                        {
                            cmdStock.Parameters.Add("@Qty", SqlDbType.Int).Value = item.Quantity;
                            cmdStock.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                            cmdStock.ExecuteNonQuery();
                        }
                    }

                    // BƯỚC 4: CỘNG ĐIỂM TÍCH LŨY CHO KHÁCH HÀNG TRONG BẢNG Customers
                    if (rewardPoints > 0)
                    {
                        string updatePointsSql = @"
                            UPDATE Customers
                            SET RewardPoints = RewardPoints + @Points
                            WHERE CustomerId = @CustomerId";

                        using (SqlCommand cmdCustomer = new SqlCommand(updatePointsSql, connection, transaction))
                        {
                            cmdCustomer.Parameters.Add("@Points", SqlDbType.Int).Value = rewardPoints;
                            cmdCustomer.Parameters.Add("@CustomerId", SqlDbType.Int).Value = request.CustomerId;
                            cmdCustomer.ExecuteNonQuery();
                        }
                    }

                    // BƯỚC 5: XÁC NHẬN LƯU VĨNH VIỄN (COMMIT)
                    transaction.Commit();

                    return Ok(new
                    {
                        success = true,
                        message = "Thanh toán hóa đơn POS thành công!",
                        orderId = orderId,
                        orderCode = orderCode,
                        totalItems = totalItems,
                        finalAmount = finalAmount,
                        rewardPointsAdded = rewardPoints
                    });
                }
                catch (Exception ex)
                {
                    // BƯỚC 6: HOÀN TÁC TOÀN BỘ DỮ LIỆU KHI CÓ LỖI (ROLLBACK)
                    try
                    {
                        transaction.Rollback();
                    }
                    catch (Exception rollbackEx)
                    {
                        return StatusCode(500, new
                        {
                            success = false,
                            message = "Lỗi nghiêm trọng khi thực thi Rollback: " + rollbackEx.Message
                        });
                    }

                    return BadRequest(new
                    {
                        success = false,
                        message = "Giao dịch thanh toán bị hủy và đã được Rollback an toàn!",
                        errorDetail = ex.Message
                    });
                }
            }
        }

        // =========================================================================
        // BÀI TẬP MỞ RỘNG - DELETE: api/checkout/cancel/{orderId}
        // Chức năng: Hủy đơn hàng, hoàn trả tồn kho & trừ lại điểm thưởng trong Transaction
        // =========================================================================
        [HttpDelete("cancel/{orderId}")]
        public IActionResult CancelOrder(int orderId)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    // 1. Kiểm tra hóa đơn và lấy thông tin khách hàng, điểm thưởng
                    string getOrderSql = "SELECT CustomerId, RewardPoints FROM Orders WHERE OrderId = @OrderId";
                    int customerId;
                    int pointsToDeduct;

                    using (SqlCommand cmdGet = new SqlCommand(getOrderSql, connection, transaction))
                    {
                        cmdGet.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;

                        using (SqlDataReader reader = cmdGet.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                throw new InvalidOperationException($"Không tìm thấy hóa đơn ID = {orderId} để hủy!");
                            }

                            customerId = Convert.ToInt32(reader["CustomerId"]);
                            pointsToDeduct = Convert.ToInt32(reader["RewardPoints"]);
                        }
                    }

                    // 2. Lấy danh sách sản phẩm đã mua để hoàn trả kho
                    var itemsToRestore = new List<(int ProductId, int Quantity)>();
                    string getDetailsSql = "SELECT ProductId, Quantity FROM OrderDetails WHERE OrderId = @OrderId";

                    using (SqlCommand cmdDetails = new SqlCommand(getDetailsSql, connection, transaction))
                    {
                        cmdDetails.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;

                        using (SqlDataReader reader = cmdDetails.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                itemsToRestore.Add((
                                    Convert.ToInt32(reader["ProductId"]),
                                    Convert.ToInt32(reader["Quantity"])
                                ));
                            }
                        }
                    }

                    // 3. Hoàn trả tồn kho trong bảng Products
                    foreach (var item in itemsToRestore)
                    {
                        string restoreStockSql = @"
                            UPDATE Products
                            SET StockQuantity = StockQuantity + @Qty
                            WHERE ProductId = @ProductId";

                        using (SqlCommand cmdRestore = new SqlCommand(restoreStockSql, connection, transaction))
                        {
                            cmdRestore.Parameters.Add("@Qty", SqlDbType.Int).Value = item.Quantity;
                            cmdRestore.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                            cmdRestore.ExecuteNonQuery();
                        }
                    }

                    // 4. Khấu trừ điểm thưởng đã tích của khách hàng (không để âm)
                    if (pointsToDeduct > 0)
                    {
                        string deductPointsSql = @"
                            UPDATE Customers
                            SET RewardPoints = CASE
                                WHEN RewardPoints >= @Pts THEN RewardPoints - @Pts
                                ELSE 0
                            END
                            WHERE CustomerId = @CustomerId";

                        using (SqlCommand cmdDeduct = new SqlCommand(deductPointsSql, connection, transaction))
                        {
                            cmdDeduct.Parameters.Add("@Pts", SqlDbType.Int).Value = pointsToDeduct;
                            cmdDeduct.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
                            cmdDeduct.ExecuteNonQuery();
                        }
                    }

                    // 5. Xóa chi tiết hóa đơn trước (tránh vi phạm khóa ngoại)
                    string deleteDetailsSql = "DELETE FROM OrderDetails WHERE OrderId = @OrderId";
                    using (SqlCommand cmdDelDetails = new SqlCommand(deleteDetailsSql, connection, transaction))
                    {
                        cmdDelDetails.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                        cmdDelDetails.ExecuteNonQuery();
                    }

                    // 6. Xóa hóa đơn tổng trong bảng Orders
                    string deleteOrderSql = "DELETE FROM Orders WHERE OrderId = @OrderId";
                    using (SqlCommand cmdDelOrder = new SqlCommand(deleteOrderSql, connection, transaction))
                    {
                        cmdDelOrder.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                        cmdDelOrder.ExecuteNonQuery();
                    }

                    // 7. Xác nhận lưu vĩnh viễn (Commit)
                    transaction.Commit();

                    return Ok(new
                    {
                        success = true,
                        message = $"Đã hủy thành công hóa đơn #{orderId} và hoàn trả toàn bộ tồn kho vào CSDL!"
                    });
                }
                catch (Exception ex)
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch (Exception rollbackEx)
                    {
                        return StatusCode(500, new
                        {
                            success = false,
                            message = "Lỗi nghiêm trọng khi thực thi Rollback: " + rollbackEx.Message
                        });
                    }

                    return BadRequest(new
                    {
                        success = false,
                        message = "Hủy hóa đơn thất bại, giao dịch đã được Rollback!",
                        errorDetail = ex.Message
                    });
                }
            }
        }
    }
}
