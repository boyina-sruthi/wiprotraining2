using Assessment1.Repositories.Interfaces;
namespace Assessment1.UnitOfWork
{
    public interface IUnitOfWork
    {
        IBookRepository Books { get; }
        IAuthorRepository Authors { get; }
        IGenreRepository Genres { get; }
        Task SaveAsync();
    }
}
