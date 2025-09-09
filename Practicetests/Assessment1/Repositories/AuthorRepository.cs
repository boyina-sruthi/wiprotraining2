
using Assessment1.Data;
using Assessment1.Models;
using Assessment1.Repositories.Interfaces;

namespace Assessment1.Repositories;

public class AuthorRepository: GenericRepository<Author>,IAuthorRepository
{
    public AuthorRepository(ApplicationDbContext context) : base(context) { }
}
