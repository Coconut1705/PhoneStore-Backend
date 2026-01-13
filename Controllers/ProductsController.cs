using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneStoreAPI.Data;
using PhoneStoreAPI.Models;

namespace PhoneStoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        // 1. TẤT CẢ MỌI NGƯỜI (User/Customer) đều xem được danh sách sản phẩm
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            return await _context.Products.ToListAsync();
        }

        // 2. CHỈ ADMIN mới có quyền thêm sản phẩm mới
        [HttpPost]
        [Authorize(Roles = "Admin")] // Chặn các Role khác ở đây
        public async Task<ActionResult<Product>> PostProduct(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Thêm sản phẩm thành công!", productId = product.Id });
        }

        // 3. CHỈ ADMIN mới có quyền xóa sản phẩm
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã xóa sản phẩm" });
        }

        // 4. CẬP NHẬT SẢN PHẨM (Admin sửa toàn bộ, User sửa kho)
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,User")] // Cho phép cả 2 Role gọi API này
        public async Task<IActionResult> PutProduct(int id, Product product)
        {
            if (id != product.Id) return BadRequest();

            // Đánh dấu sản phẩm là đã bị thay đổi
            _context.Entry(product).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Products.Any(e => e.Id == id)) return NotFound();
                else throw;
            }

            return Ok(new { message = "Cập nhật sản phẩm thành công!" });
        }
    }
}