using System.ComponentModel.DataAnnotations.Schema;

namespace Bookora.Models
{
    public class OrderDetail
    {
        public int OrderDetailId { get; set; }
        public int Quantity { get; set; }
        [Column(TypeName = "decimal(18,0)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        public decimal Discount { get; set; } = 0;

        [Column(TypeName = "decimal(18,0)")]
        public decimal TotalPrice { get; set; }
        public int OrderId { get; set; }
        public int BookId { get; set; }
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        [ForeignKey("BookId")]
        public virtual Book Book { get; set; }
    }
}