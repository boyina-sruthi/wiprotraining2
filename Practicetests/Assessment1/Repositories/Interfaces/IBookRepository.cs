
using Assessment1.Models;
namespace Assessment1.Repositories.Interfaces
{
    public interface IBookRepository:IGenericRepository<Book>
    {
        Task<(IEnumerable<Book> Items, int TotalCount)> GetPagedAsync(
        string? search, int? authorId, int page, int pageSize, string? sortBy, bool desc);
        Task UpdateGenresAsync(Book book, IEnumerable<int> genreIds);
    }
}
