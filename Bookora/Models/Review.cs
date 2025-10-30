using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookora.Models
{
    public class Review
    {
        public int ReviewId { get; set; }
        [Range(1, 5)]
        public int Rating { get; set; }

        [StringLength(100)]
        public string Title { get; set; }

        [StringLength(2000)]
        public string Comment { get; set; }
        public DateTime ReviewDate { get; set; } = DateTime.Now;
        public int BookId { get; set; }
        public string UserId { get; set; }
        [ForeignKey("BookId")]
        public virtual Book Book { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }
    }
}