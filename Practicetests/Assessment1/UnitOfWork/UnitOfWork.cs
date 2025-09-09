using Assessment1.Data;
using Assessment1.Repositories.Interfaces;

namespace Assessment1.UnitOfWork
{
    public class UnitOfWork:IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        public IBookRepository Books { get; }
        public IAuthorRepository Authors { get; }
        public IGenreRepository Genres { get; }

        public UnitOfWork(ApplicationDbContext context, IBookRepository books, IAuthorRepository authors, IGenreRepository genres)
        {
            _context = context;
            Books = books;
            Authors = authors;
            Genres = genres;
        }

        public Task SaveAsync() => _context.SaveChangesAsync();
    }
}
