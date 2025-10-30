using System.ComponentModel.DataAnnotations;

namespace Bookora.Models
{
    public class Publisher
    {
        public int PublisherId { get; set; }
        [Required]
        [StringLength(200)]
        public string PublisherName { get; set; }
        public virtual ICollection<Book> Books { get; set; }
    }
}
