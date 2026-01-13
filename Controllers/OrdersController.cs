using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneStoreAPI.Data;
using PhoneStoreAPI.Models;

namespace PhoneStoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<Order>> CreateOrder(Order order)
        {
            if (order == null || order.Items == null || order.Items.Count == 0)
            {
                return BadRequest("Dữ liệu đơn hàng không hợp lệ.");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                order.Id = 0;
                order.OrderDate = DateTime.Now;
                order.Status = "Pending";

                foreach (var item in order.Items)
                {
                    item.Id = 0;
                    item.Product = null;

                    var dbProduct = await _context.Products.FindAsync(item.ProductId);

                    if (dbProduct == null)
                    {
                        await transaction.RollbackAsync();
                        return BadRequest($"Sản phẩm ID {item.ProductId} không tồn tại.");
                    }

                    if (dbProduct.Stock < item.Quantity)
                    {
                        await transaction.RollbackAsync();
                        return BadRequest($"Sản phẩm '{dbProduct.Name}' không đủ hàng.");
                    }

                    dbProduct.Stock -= item.Quantity;
                    _context.Entry(dbProduct).State = EntityState.Modified;
                }

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                var createdOrder = await _context.Orders
                    .Include(o => o.Items)
                    .ThenInclude(i => i.Product)
                    .FirstOrDefaultAsync(o => o.Id == order.Id);

                return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, createdOrder);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, "Lỗi Server: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            return await _context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();
            return order;
        }

        // CẬP NHẬT: LOGIC HOÀN KHO KHI HỦY ĐƠN
        [HttpPut("update-status/{id}")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] OrderStatusUpdateModel model)
        {
            // Load đơn hàng kèm theo danh sách sản phẩm (Items) để tính toán hoàn kho
            var order = await _context.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound(new { message = "Không tìm thấy đơn hàng" });
            }

            // Nếu trạng thái mới là "Cancelled" (Hủy) và trạng thái hiện tại chưa phải là Hủy
            if (model.Status.ToLower() == "cancelled" && order.Status.ToLower() != "cancelled")
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    foreach (var item in order.Items)
                    {
                        var product = await _context.Products.FindAsync(item.ProductId);
                        if (product != null)
                        {
                            // HOÀN LẠI SỐ LƯỢNG VÀO KHO
                            product.Stock += item.Quantity;
                            _context.Entry(product).State = EntityState.Modified;
                        }
                    }
                    order.Status = "Cancelled";
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return Ok(new { message = "Đã hủy đơn hàng và hoàn trả số lượng vào kho", status = order.Status });
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    return StatusCode(500, "Lỗi hoàn kho: " + ex.Message);
                }
            }

            // Các trạng thái khác (Completed, v.v.) thì chỉ cập nhật status
            order.Status = model.Status;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Cập nhật thành công", status = order.Status });
        }
    }

    public class OrderStatusUpdateModel
    {
        public string Status { get; set; } = string.Empty;
    }
}