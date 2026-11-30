using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Models;

namespace UrunSatisPortali.Data;

/// <summary>
/// Projedeki TEK repository. Generic olduğu için bütün tablolarda
/// (Category, Product, AppUser, Order, OrderItem) aynı sınıf kullanılır.
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    IQueryable<T> Query(params Expression<Func<T, object>>[] includes);
    Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null, params Expression<Func<T, object>>[] includes);
    Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes);
    Task<T?> FindAsync(Expression<Func<T, bool>> filter);
    Task<bool> AnyAsync(Expression<Func<T, bool>> filter);
    Task<int> CountAsync(Expression<Func<T, bool>>? filter = null);
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
    Task<int> SaveAsync();
}

public class Repository<T> : IRepository<T> where T : BaseEntity
{
    private readonly ShopContext _context;
    private readonly DbSet<T> _set;

    public Repository(ShopContext context)
    {
        _context = context;
        _set = context.Set<T>();
    }

    public IQueryable<T> Query(params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = _set;
        foreach (var include in includes)
            query = query.Include(include);
        return query;
    }

    public async Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null, params Expression<Func<T, object>>[] includes)
    {
        var query = Query(includes);
        if (filter != null)
            query = query.Where(filter);
        return await query.OrderByDescending(x => x.Id).ToListAsync();
    }

    public Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes)
        => Query(includes).FirstOrDefaultAsync(x => x.Id == id);

    public Task<T?> FindAsync(Expression<Func<T, bool>> filter)
        => _set.FirstOrDefaultAsync(filter);

    public Task<bool> AnyAsync(Expression<Func<T, bool>> filter)
        => _set.AnyAsync(filter);

    public Task<int> CountAsync(Expression<Func<T, bool>>? filter = null)
        => filter == null ? _set.CountAsync() : _set.CountAsync(filter);

    public async Task AddAsync(T entity) => await _set.AddAsync(entity);

    public void Update(T entity) => _set.Update(entity);

    public void Remove(T entity) => _set.Remove(entity);

    public Task<int> SaveAsync() => _context.SaveChangesAsync();
}
