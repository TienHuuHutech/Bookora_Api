using System.ComponentModel.DataAnnotations;

namespace Bookora.Models
{
    public class Author
    {
        public int AuthorId { get; set; }
        [Required]
        [StringLength(100)]
        public string AuthorName { get; set; }
        public virtual ICollection<BookAuthor> BookAuthors { get; set; }
    }
}
