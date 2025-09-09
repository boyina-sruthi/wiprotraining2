using Assessment1.Data;
using Assessment1.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Assessment1.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<T> _db;

    public GenericRepository(ApplicationDbContext context)
    {
        _context = context;
        _db = _context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = _db;
        foreach (var include in includes) query = query.Include(include);

        // Assumes integer key named "Id"
        return await query.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);
    }

    public async Task<IEnumerable<T>> GetAllAsync(
        Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = _db.AsNoTracking();

        if (filter != null) query = query.Where(filter);
        foreach (var include in includes) query = query.Include(include);
        if (orderBy != null) query = orderBy(query);

        return await query.ToListAsync();
    }

    public async Task AddAsync(T entity) => await _db.AddAsync(entity);

    public void Update(T entity) => _db.Update(entity);

    public void Delete(T entity) => _db.Remove(entity);

    public Task<int> CountAsync(Expression<Func<T, bool>>? filter = null)
    {
        return filter == null ? _db.CountAsync() : _db.CountAsync(filter);
    }

    public Task SaveChangesAsync() => _context.SaveChangesAsync();
}
