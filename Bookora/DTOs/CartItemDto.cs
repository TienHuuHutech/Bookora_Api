namespace Bookora.DTOs
{
    public class CartItemDto
    {
        public int CartId { get; set; }
        public int BookId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string BookTitle { get; set; } = string.Empty;
        public string BookCover { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public int Quantity { get; set; }
    }

    public class CartCreateDto
    {
        public int BookId { get; set; }
        public int Quantity { get; set; }
    }
}
