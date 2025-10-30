namespace Bookora.DTOs
{
    public class OrderDto
    {
        public int OrderId { get; set; }
        public string RecipientName { get; set; } = string.Empty;
        public string RecipientPhone { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = "COD";
        public string OrderStatus { get; set; } = "Pending";
        public decimal FinalAmount { get; set; }
        public List<OrderDetailDto> OrderDetails { get; set; } = new();
    }

    public class OrderDetailDto
    {
        public int BookId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public string BookCover { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }        // Giá gốc
        public decimal DiscountPrice { get; set; } // Nếu có giảm giá
    }
}
