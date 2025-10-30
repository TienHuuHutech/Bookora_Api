using System.ComponentModel.DataAnnotations.Schema;

namespace Bookora.Models
{
    public class BookCategory
    {
        public int BookCategoryId { get; set; }

        public int BookId { get; set; }
        public int CategoryId { get; set; }
        [ForeignKey("BookId")]
        public virtual Book Book { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }
    }
}