using System.ComponentModel.DataAnnotations;
namespace Assessment1.Models
{
    public class Author
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Biography { get; set; }

        
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
