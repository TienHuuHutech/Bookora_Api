using System.ComponentModel.DataAnnotations.Schema;

namespace Bookora.Models
{
    public class Wishlist
    {
        public int WishlistId { get; set; }
        public DateTime AddedDate { get; set; } = DateTime.Now;
        public string UserId { get; set; }
        public int BookId { get; set; }
        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }

        [ForeignKey("BookId")]
        public virtual Book Book { get; set; }
    }
}