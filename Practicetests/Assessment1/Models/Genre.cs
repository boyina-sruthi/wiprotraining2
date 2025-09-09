
using System.ComponentModel.DataAnnotations;
namespace Assessment1.Models
{
    public class Genre
    {
        public int Id { get; set; }

        [Required, StringLength(80)]
        public string Name { get; set; } = string.Empty;

        
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
