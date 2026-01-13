using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

// SỬA: Đổi thành PhoneStoreAPI.Models cho đúng project của bạn
namespace PhoneStoreAPI.Models
{
    public class CartItem
    {
        [Key]
        public int Id { get; set; }

        public string UserId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        [ForeignKey("ProductId")]
        // Đảm bảo class Product của bạn tên là 'Product' (khớp với file Product.cs)
        public virtual Product Product { get; set; }
    }
}