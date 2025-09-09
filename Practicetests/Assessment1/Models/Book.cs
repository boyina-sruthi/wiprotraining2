
using System.ComponentModel.DataAnnotations;
namespace Assessment1.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(13)]
        public string? Isbn { get; set; }

        [Range(1500, 3000)]
        public int? PublishedYear { get; set; }

        // FK: Author (1-N)
        [Required]
        public int AuthorId { get; set; }
        public Author? Author { get; set; }

        // N-N with Genres
        public ICollection<Genre> Genres { get; set; } = new List<Genre>();
    }
}
