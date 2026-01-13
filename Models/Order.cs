using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhoneStoreAPI.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        public string UserId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string PaymentMethod { get; set; }
        public double TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } // Ví dụ: "Pending"

        // Quan hệ: 1 Đơn hàng có nhiều Sản phẩm bên trong
        public List<OrderItem> Items { get; set; }
    }
}