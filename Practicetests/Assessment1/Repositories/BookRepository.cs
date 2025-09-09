using Assessment1.Data;
using Assessment1.Models;
using Assessment1.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Assessment1.Repositories
{
    public class BookRepository : GenericRepository<Book>, IBookRepository
    {
        
        public BookRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<(IEnumerable<Book> Items, int TotalCount)> GetPagedAsync(
            string? search, int? authorId, int page, int pageSize, string? sortBy, bool desc)
        {
            IQueryable<Book> q = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genres)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(b => b.Title.Contains(search) ||
                                 (b.Isbn != null && b.Isbn.Contains(search)));

            if (authorId.HasValue)
                q = q.Where(b => b.AuthorId == authorId.Value);

            
            q = (sortBy, desc) switch
            {
                ("title", true) => q.OrderByDescending(b => b.Title),
                ("title", false) => q.OrderBy(b => b.Title),
                ("year", true) => q.OrderByDescending(b => b.PublishedYear),
                ("year", false) => q.OrderBy(b => b.PublishedYear),
                ("author", true) => q.OrderByDescending(b => b.Author!.Name),
                ("author", false) => q.OrderBy(b => b.Author!.Name),
                _ => q.OrderBy(b => b.Id) // default
            };

            var total = await q.CountAsync();
            var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            return (items, total);
        }

        public async Task UpdateGenresAsync(Book book, IEnumerable<int> genreIds)
        {
            // Load current genres
            await _context.Entry(book).Collection(b => b.Genres).LoadAsync();
            var current = book.Genres.Select(g => g.Id).ToHashSet();
            var desired = genreIds.ToHashSet();

            // Remove
            foreach (var toRemove in current.Except(desired))
            {
                var g = await _context.Genres.FindAsync(toRemove);
                if (g != null) book.Genres.Remove(g);
            }

            // Add
            foreach (var toAdd in desired.Except(current))
            {
                var g = await _context.Genres.FindAsync(toAdd);
                if (g != null) book.Genres.Add(g);
            }
        }
    }
}
