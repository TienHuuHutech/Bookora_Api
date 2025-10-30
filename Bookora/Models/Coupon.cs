using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookora.Models
{
    public class Coupon
    {
        public int CouponId { get; set; }

        [Required]
        [StringLength(50)]
        public string CouponCode { get; set; }

        [Required]
        [StringLength(200)]
        public string Description { get; set; }

        [StringLength(20)]
        public string DiscountType { get; set; } // Percentage, FixedAmount

        [Column(TypeName = "decimal(18,0)")]
        public decimal DiscountValue { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        public decimal? MinimumOrderAmount { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        public decimal? MaximumDiscountAmount { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int? UsageLimit { get; set; }
        public int UsedCount { get; set; } = 0;

        public bool IsActive { get; set; } = true;
    }
}
