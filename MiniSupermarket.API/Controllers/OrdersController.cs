using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context)
        {
            _context = context;
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
                return BadRequest(new { message = "Giỏ hàng đang trống!" });

            Customer? customer = null;
            if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
            {
                customer = await _context.Customers
                    .FirstOrDefaultAsync(c => c.PhoneNumber == request.CustomerPhone.Trim());
            }

            if (customer == null)
            {
                customer = await _context.Customers.OrderBy(c => c.CustomerId).FirstOrDefaultAsync();
                if (customer == null)
                    return BadRequest(new { message = "Chưa có dữ liệu khách hàng trong hệ thống!" });
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                decimal finalAmount = request.Items.Sum(i => i.UnitPrice * i.Quantity);
                int totalItems = request.Items.Sum(i => i.Quantity);
                int rewardPoints = (int)(finalAmount / 10000m);

                var order = new Order
                {
                    OrderCode = $"HD{DateTime.Now:yyyyMMdd-HHmmss}",
                    CreatedDate = DateTime.Now,
                    CustomerId = customer.CustomerId,
                    CashierUsername = string.IsNullOrWhiteSpace(request.CashierUsername) ? "cashier" : request.CashierUsername,
                    TotalItems = totalItems,
                    FinalAmount = finalAmount,
                    RewardPoints = rewardPoints
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                foreach (var item in request.Items)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product != null && product.StockQuantity >= item.Quantity)
                    {
                        product.StockQuantity -= item.Quantity;
                    }

                    _context.OrderDetails.Add(new OrderDetail
                    {
                        OrderId = order.OrderId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        LineTotal = item.UnitPrice * item.Quantity
                    });
                }

                if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
                {
                    customer.RewardPoints += rewardPoints;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    success = true,
                    orderCode = order.OrderCode,
                    finalAmount = order.FinalAmount,
                    rewardPoints = order.RewardPoints
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "Lỗi thanh toán: " + ex.Message });
            }
        }
    }

    public class CheckoutRequestDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public List<CheckoutItemDto> Items { get; set; } = new();
    }

    public class CheckoutItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
