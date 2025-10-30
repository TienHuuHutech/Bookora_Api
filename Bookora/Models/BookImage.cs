using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookora.Models
{
    public class BookImage
    {
        public int BookImageId { get; set; }
        [Required]
        [StringLength(500)]
        public string ImageUrl { get; set; }
        [ForeignKey("BookId")]
        public virtual Book Book { get; set; }
    }
}