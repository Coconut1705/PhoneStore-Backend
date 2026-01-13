using Microsoft.AspNetCore.Identity.EntityFrameworkCore; // Cần import cái này
using Microsoft.EntityFrameworkCore;
using PhoneStoreAPI.Models;
using PhoneStoreAPI.Models;

namespace PhoneStoreAPI.Data
{
    // [QUAN TRỌNG] Phải kế thừa IdentityDbContext<ApplicationUser>
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // [BẮT BUỘC] Dòng này để khởi tạo các bảng Identity (User/Role)
            base.OnModelCreating(modelBuilder);

            // Cấu hình giá tiền
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");
        }
    }
}