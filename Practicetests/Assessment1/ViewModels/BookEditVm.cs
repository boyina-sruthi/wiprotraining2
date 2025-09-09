using Assessment1.Models;
using System.ComponentModel.DataAnnotations;


namespace Assessment1.ViewModels;

public class BookEditVm
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(13)]
    public string? Isbn { get; set; }

    [Range(1500, 3000)]
    public int? PublishedYear { get; set; }

    [Required]
    public int AuthorId { get; set; }

    
    public List<int> GenreIds { get; set; } = new();

    
    public IEnumerable<Author> Authors { get; set; } = Enumerable.Empty<Author>();
    public IEnumerable<Genre> Genres { get; set; } = Enumerable.Empty<Genre>();
}
