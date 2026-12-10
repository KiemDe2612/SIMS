using System.Linq.Expressions;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;

namespace SIMS.Infrastructure.Repositories;

/// <summary>
/// Decorator pattern: wraps any <see cref="IGenericRepository{T}"/> and hides rows whose
/// <see cref="BaseEntity.IsDeleted"/> flag is set. EF Core achieves this with a global query filter, but
/// <see cref="CsvRepository{T}"/> returns every row, so without this decorator a soft-deleted entity would
/// still be visible (a Liskov Substitution gap between the two repositories).
/// Only the entity types that have a query filter in ApplicationDbContext (Student, Faculty, Course,
/// Department) are filtered, so the CSV repositories behave exactly like the EF ones; every other entity
/// type passes straight through.
/// Writes are passed through unchanged: setting IsDeleted and calling Update is the soft delete, while
/// Remove keeps its normal meaning (physical delete), exactly as with the EF repository.
/// </summary>
public class SoftDeleteRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    // Keep in sync with the HasQueryFilter calls in ApplicationDbContext.OnModelCreating.
    private static readonly HashSet<Type> FilteredTypes = new() { typeof(Student), typeof(Faculty), typeof(Course), typeof(Department) };

    private static readonly bool Filtered = FilteredTypes.Contains(typeof(T));

    private readonly IGenericRepository<T> _inner;

    public SoftDeleteRepository(IGenericRepository<T> inner)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner));
    }

    private static bool IsVisible(T entity) => !Filtered || !entity.IsDeleted;

    public async Task<T?> GetByIdAsync(Guid id)
    {
        var entity = await _inner.GetByIdAsync(id);
        return entity != null && !IsVisible(entity) ? null : entity;
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        var all = await _inner.GetAllAsync();
        return all.Where(IsVisible).ToList();
    }

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> expression)
    {
        var found = await _inner.FindAsync(expression);
        return found.Where(IsVisible).ToList();
    }

    public async Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, Expression<Func<T, bool>>? predicate = null)
    {
        if (!Filtered)
            return await _inner.GetPagedAsync(pageIndex, pageSize, predicate);

        // The inner repository pages before the soft-delete filter could run, so filter inside the predicate.
        Expression<Func<T, bool>> notDeleted = e => !e.IsDeleted;
        var combined = predicate == null ? notDeleted : AndAlso(predicate, notDeleted);
        return await _inner.GetPagedAsync(pageIndex, pageSize, combined);
    }

    public Task AddAsync(T entity) => _inner.AddAsync(entity);

    public Task AddRangeAsync(IEnumerable<T> entities) => _inner.AddRangeAsync(entities);

    public void Update(T entity) => _inner.Update(entity);

    public void Remove(T entity) => _inner.Remove(entity);

    public void RemoveRange(IEnumerable<T> entities) => _inner.RemoveRange(entities);

    private static Expression<Func<T, bool>> AndAlso(Expression<Func<T, bool>> left, Expression<Func<T, bool>> right)
    {
        var parameter = left.Parameters[0];
        var rightBody = new ReplaceParameter(right.Parameters[0], parameter).Visit(right.Body)!;
        return Expression.Lambda<Func<T, bool>>(Expression.AndAlso(left.Body, rightBody), parameter);
    }

    private sealed class ReplaceParameter : ExpressionVisitor
    {
        private readonly ParameterExpression _from;
        private readonly ParameterExpression _to;

        public ReplaceParameter(ParameterExpression from, ParameterExpression to)
        {
            _from = from;
            _to = to;
        }

        protected override Expression VisitParameter(ParameterExpression node) => node == _from ? _to : base.VisitParameter(node);
    }
}
