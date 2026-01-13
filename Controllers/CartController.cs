using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneStoreAPI.Data;   // SỬA: Dùng namespace thật
using PhoneStoreAPI.Models; // SỬA: Dùng namespace thật

[Route("api/[controller]")]
[ApiController]
public class CartController : ControllerBase
{
    // SỬA: Đổi ApplicationDbContext thành AppDbContext (theo tên file trong ảnh của bạn)
    private readonly AppDbContext _context;

    public CartController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetCart(string userId)
    {
        var items = await _context.CartItems
            .Include(c => c.Product)
            .Where(c => c.UserId == userId)
            .ToListAsync();
        return Ok(items);
    }

    [HttpPost("Add")]
    public async Task<IActionResult> AddToCart([FromBody] CartItem model)
    {
        // Quan trọng: Gán Product = null để tránh EF cố tình chèn mới vào bảng Products
        model.Product = null;

        var existingItem = await _context.CartItems
            .FirstOrDefaultAsync(c => c.UserId == model.UserId && c.ProductId == model.ProductId);

        if (existingItem != null)
        {
            existingItem.Quantity += model.Quantity;
        }
        else
        {
            // Đảm bảo Id của CartItem là 0 để DB tự tăng
            model.Id = 0;
            _context.CartItems.Add(model);
        }

        await _context.SaveChangesAsync();
        return Ok(new { message = "Added" });
    }

    [HttpDelete("Clear/{userId}")]
    public async Task<IActionResult> ClearCart(string userId)
    {
        var items = _context.CartItems.Where(c => c.UserId == userId);
        _context.CartItems.RemoveRange(items);
        await _context.SaveChangesAsync();
        return Ok();
    }
}