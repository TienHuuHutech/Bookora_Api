using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookora.Models
{
    public class Book
    {
        public int BookId { get; set; }
        [Required]
        [StringLength(300)]
        public string Title { get; set; }
        [StringLength(50)]
        public string ISBN { get; set; }
        public string Description { get; set; }
        public int? PageCount { get; set; }
        public int? PublicationYear { get; set; }
        [Column(TypeName = "decimal(18,0)")]
        public decimal Price { get; set; }
        [Column(TypeName = "decimal(18,0)")]
        public decimal? DiscountPrice { get; set; }
        public int StockQuantity { get; set; }
        [StringLength(500)]
        public string CoverImageUrl { get; set; }
        [StringLength(50)]
        public string? BookFormat { get; set; } // Bìa cứng, bìa mềm, ebook
        [StringLength(100)]
        public string Dimensions { get; set; } // Kích thước sách
        public int SoldCount { get; set; } = 0;
        public int? PublisherId { get; set; }
        [ForeignKey("PublisherId")]
        public virtual Publisher Publisher { get; set; }
        public virtual ICollection<BookAuthor> BookAuthors { get; set; }
        public virtual ICollection<BookCategory> BookCategories { get; set; }
        public virtual ICollection<BookImage> BookImages { get; set; }
        public virtual ICollection<Review> Reviews { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
        public virtual ICollection<Cart> Carts { get; set; }
        public virtual ICollection<Wishlist> Wishlists { get; set; }
    }
}
