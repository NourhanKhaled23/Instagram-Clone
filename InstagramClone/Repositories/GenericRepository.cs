using System.Linq.Expressions;
using InstagramClone.Data;
using Microsoft.EntityFrameworkCore;

namespace InstagramClone.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    public GenericRepository(ApplicationDbContext context) { }

    public Task<T?> GetByIdAsync(int id) => Task.FromResult<T?>(null);
    public Task<T?> GetByIdAsync(string id) => Task.FromResult<T?>(null);
    public Task<IEnumerable<T>> GetAllAsync() => Task.FromResult<IEnumerable<T>>(new List<T>());
    public Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate, string[]? includes = null) => Task.FromResult<IEnumerable<T>>(new List<T>());
    public Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, string[]? includes = null) => Task.FromResult<T?>(null);
    public Task AddAsync(T entity) => Task.CompletedTask;
    public void Update(T entity) { }
    public void Remove(T entity) { }
    public Task<int> CountAsync(Expression<Func<T, bool>> predicate) => Task.FromResult(0);
}
