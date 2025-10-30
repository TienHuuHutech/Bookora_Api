namespace Bookora.DTOs
{
    public class BookDto
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public string CoverImageUrl { get; set; }
        public int SoldCount { get; set; } = 0;
    }
}
