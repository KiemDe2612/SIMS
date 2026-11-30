using System.Linq.Expressions;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;

namespace SIMS.Infrastructure.Repositories;

/// <summary>
/// Decorator pattern: wraps any <see cref="IGenericRepository{T}"/> and hides rows whose
/// <see cref="BaseEntity.IsDeleted"/> flag is set. EF Core achieves this with a global query filter, but
/// <see cref="CsvRepository{T}"/> returns every row, so without this decorator a soft-deleted entity would
/// still be visible (a Liskov Substitution gap between the two repositories).
/// Writes are passed through unchanged: setting IsDeleted and calling Update is the soft delete, while
/// Remove keeps its normal meaning (physical delete), exactly as with the EF repository.
/// </summary>
public class SoftDeleteRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    private readonly IGenericRepository<T> _inner;

    public SoftDeleteRepository(IGenericRepository<T> inner)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner));
    }

    public async Task<T?> GetByIdAsync(Guid id)
    {
        var entity = await _inner.GetByIdAsync(id);
        return entity != null && entity.IsDeleted ? null : entity;
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        var all = await _inner.GetAllAsync();
        return all.Where(e => !e.IsDeleted).ToList();
    }

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> expression)
    {
        var found = await _inner.FindAsync(expression);
        return found.Where(e => !e.IsDeleted).ToList();
    }

    public Task AddAsync(T entity) => _inner.AddAsync(entity);

    public Task AddRangeAsync(IEnumerable<T> entities) => _inner.AddRangeAsync(entities);

    public void Update(T entity) => _inner.Update(entity);

    public void Remove(T entity) => _inner.Remove(entity);

    public void RemoveRange(IEnumerable<T> entities) => _inner.RemoveRange(entities);
}
