using System;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;

namespace ThucHanhTransaction_Tiet4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            string connString = @"Server=localhost\SQLEXPRESS;Database=MiniSupermarketDb;Trusted_Connection=True;TrustServerCertificate=True;";

            Console.WriteLine("=== THỬ NGHIỆM ĐIỀU KHIỂN SQLTRANSACTION (TIẾT 4) ===");

            int? stockBefore = GetStockQuantity(connString, 1);
            if (stockBefore.HasValue)
            {
                Console.WriteLine($"-> Tồn kho SP 1 TRƯỚC giao dịch: {stockBefore.Value}");
            }

            using (SqlConnection connection = new SqlConnection(connString))
            {
                try
                {
                    connection.Open();
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"[LỖI KẾT NỐI SQL]: {ex.Message}");
                    return;
                }

                // 1. Khởi tạo Transaction từ connection đã mở
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    Console.WriteLine("-> Bắt đầu phiên giao dịch...");

                    // 2. Thao tác 1: Trừ 5 đơn vị tồn kho của Sản phẩm ID = 1 (Hợp lệ)
                    string sqlStep1 = @"UPDATE Products
                                        SET StockQuantity = StockQuantity - @Qty
                                        WHERE ProductId = @Id";

                    using (SqlCommand cmd1 = new SqlCommand(sqlStep1, connection, transaction))
                    {
                        cmd1.Parameters.Add("@Qty", SqlDbType.Int).Value = 5;
                        cmd1.Parameters.Add("@Id", SqlDbType.Int).Value = 1;

                        int r1 = cmd1.ExecuteNonQuery();
                        Console.WriteLine($"-> Bước 1: Đã trừ 5 đơn vị tồn kho SP 1 trong transaction (Số dòng tác động: {r1}).");
                    }

                    // 3. Thao tác 2: Cố tình gây lỗi nghiệp vụ giả lập
                    Console.WriteLine("-> Bước 2: Chuẩn bị thực thi thao tác lỗi giả lập...");

                    bool isInventoryShortage = true; // Giả lập mặt hàng thứ 2 bị hết kho
                    if (isInventoryShortage)
                    {
                        throw new InvalidOperationException("Mặt hàng thứ hai đã hết tồn kho thực tế!");
                    }

                    // 4. Nếu chạy đến đây không có lỗi -> Xác nhận lưu vĩnh viễn
                    transaction.Commit();
                    Console.WriteLine("-> GIAO DỊCH COMMIT THÀNH CÔNG!");
                }
                catch (Exception ex)
                {
                    // 5. Khi bắt được lỗi -> Lập tức Rollback để hoàn tác toàn bộ Bước 1
                    Console.WriteLine($"\n[PHÁT SINH LỖI]: {ex.Message}");
                    try
                    {
                        transaction.Rollback();
                        Console.WriteLine("-> [HỆ THỐNG]: Đã kích hoạt transaction.Rollback()!");
                        Console.WriteLine("-> Toàn bộ thay đổi của Bước 1 đã được hoàn trả, tồn kho SP 1 không bị trừ!");
                    }
                    catch (Exception rollbackEx)
                    {
                        Console.WriteLine($"[LỖI NGHIÊM TRỌNG KHI ROLLBACK]: {rollbackEx.Message}");
                    }
                }
            }

            int? stockAfter = GetStockQuantity(connString, 1);
            if (stockAfter.HasValue)
            {
                Console.WriteLine($"-> Tồn kho SP 1 SAU giao dịch:   {stockAfter.Value}");
                if (stockBefore == stockAfter)
                {
                    Console.WriteLine("-> KẾT LUẬN: Dữ liệu nguyên vẹn 100% (Atomicity - chuẩn ACID).");
                }
            }

            Console.WriteLine("\n-> Nhấn phím bất kỳ để kết thúc Tiết 4...");
            Console.ReadKey();
        }

        private static int? GetStockQuantity(string connString, int productId)
        {
            using (SqlConnection connection = new SqlConnection(connString))
            {
                try
                {
                    string sql = "SELECT StockQuantity FROM Products WHERE ProductId = @Id";
                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = productId;
                        connection.Open();
                        object? result = cmd.ExecuteScalar();
                        return (result == null || result == DBNull.Value) ? null : Convert.ToInt32(result);
                    }
                }
                catch (SqlException)
                {
                    return null;
                }
            }
        }
    }
}
