namespace Bookora.DTOs
{
    public class BookDetailDto
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Isbn { get; set; }
        public string Description { get; set; }
        public int? PageCount { get; set; }
        public int? PublicationYear { get; set; }
        public decimal? Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public int StockQuantity { get; set; }
        public string CoverImageUrl { get; set; }
        public string BookFormat { get; set; }
        public string Dimensions { get; set; }
        public int SoldCount { get; set; }
        public string? PublisherName { get; set; }

        // Danh sách tác giả
        public List<AuthorDto> Authors { get; set; } = new();

        // public List<string> Categories { get; set; } = new();
        // public List<string> Images { get; set; } = new();
    }
}
