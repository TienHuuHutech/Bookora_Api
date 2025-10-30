using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookora.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        [Column(TypeName = "decimal(18,0)")]
        public decimal TotalAmount { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        public decimal DiscountAmount { get; set; } = 0;

        [Column(TypeName = "decimal(18,0)")]
        public decimal ShippingFee { get; set; } = 0;

        [Column(TypeName = "decimal(18,0)")]
        public decimal FinalAmount { get; set; }
        [Required]
        [StringLength(50)]
        public string OrderStatus { get; set; }  // Pending, Confirmed, Shipping, Delivered, Cancelled

        [StringLength(50)]
        public string PaymentMethod { get; set; } // COD, Bank Transfer, Credit Card, E-wallet

        [StringLength(50)]
        public string PaymentStatus { get; set; } // Unpaid, Paid, Refunded
        [Required]
        [StringLength(100)]
        public string RecipientName { get; set; }

        [Required]
        [StringLength(20)]
        public string RecipientPhone { get; set; }

        [Required]
        [StringLength(300)]
        public string ShippingAddress { get; set; }
        [StringLength(500)]
        public string? Note { get; set; }

        public DateTime? ShippedDate { get; set; }

        public DateTime? DeliveredDate { get; set; }

        public DateTime? CancelledDate { get; set; }

        [StringLength(500)]
        public string CancellationReason { get; set; }
        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
    }
}
