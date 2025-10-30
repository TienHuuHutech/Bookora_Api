using System.ComponentModel.DataAnnotations;

namespace Bookora.DTOs
{
    public class OrderCreateDto
    {
        [Required] public string RecipientName { get; set; }
        [Required] public string RecipientPhone { get; set; }
        [Required] public string ShippingAddress { get; set; }
        public string? Note { get; set; }
        public string PaymentMethod { get; set; } = "COD"; // mặc định COD
    }
}
