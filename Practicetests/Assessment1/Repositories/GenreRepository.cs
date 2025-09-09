using Assessment1.Data;
using Assessment1.Models;
using Assessment1.Repositories.Interfaces;


namespace Assessment1.Repositories;

public class GenreRepository :GenericRepository<Genre>,IGenreRepository
{
    public GenreRepository(ApplicationDbContext context) : base(context) { }
}
