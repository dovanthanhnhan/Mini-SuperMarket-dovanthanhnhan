namespace MiniSupermarket.API.Models
{
    // DTO biểu diễn từng dòng sản phẩm trong giỏ hàng
    public class CartItemCheckoutDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    // DTO nhận yêu cầu thanh toán tổng thể từ máy POS
    // (Đặt tên PosCheckoutRequestDto để tránh trùng tên với CheckoutRequestDto trong OrdersController.cs và tránh lỗi Swagger SchemaId)
    public class PosCheckoutRequestDto
    {
        // Tài khoản thu ngân đang đứng ca trực
        public string CashierUsername { get; set; } = string.Empty;

        // Mã định danh khách hàng (nếu là khách vãng lai, truyền CustomerId = 15)
        public int CustomerId { get; set; }

        // Danh sách các món hàng cần thanh toán
        public List<CartItemCheckoutDto> Items { get; set; } = new();
    }
}
