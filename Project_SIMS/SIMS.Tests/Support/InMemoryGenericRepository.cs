using System.Linq.Expressions;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;

namespace SIMS.Tests.Support;

/// <summary>
/// List-backed repository for fast unit tests (no database, no mocking setup).
/// Like the EF repositories it hides soft-deleted entities from every read.
/// </summary>
public class InMemoryGenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly List<T> _items = new();

    public IReadOnlyList<T> Items => _items;

    private static bool IsVisible(T entity) => entity is not BaseEntity baseEntity || !baseEntity.IsDeleted;

    private IEnumerable<T> Visible() => _items.Where(IsVisible);

    public Task<T?> GetByIdAsync(Guid id) =>
        Task.FromResult(Visible().FirstOrDefault(e => e is BaseEntity b && b.Id == id));

    public Task<IEnumerable<T>> GetAllAsync() => Task.FromResult<IEnumerable<T>>(Visible().ToList());

    public Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> expression) =>
        Task.FromResult<IEnumerable<T>>(Visible().Where(expression.Compile()).ToList());

    public Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, Expression<Func<T, bool>>? predicate = null)
    {
        var query = predicate == null ? Visible() : Visible().Where(predicate.Compile());
        var matching = query.ToList();
        var page = matching.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
        return Task.FromResult<(IEnumerable<T>, int)>((page, matching.Count));
    }

    public Task AddAsync(T entity)
    {
        _items.Add(entity);
        return Task.CompletedTask;
    }

    public Task AddRangeAsync(IEnumerable<T> entities)
    {
        _items.AddRange(entities);
        return Task.CompletedTask;
    }

    public void Update(T entity)
    {
        // Entities are held by reference, so changes are already visible; nothing to do.
    }

    public void Remove(T entity) => _items.Remove(entity);

    public void RemoveRange(IEnumerable<T> entities)
    {
        foreach (var entity in entities.ToList())
        {
            _items.Remove(entity);
        }
    }
}

/// <summary>Unit of work that hands out one <see cref="InMemoryGenericRepository{T}"/> per entity type.</summary>
public class FakeUnitOfWork : IUnitOfWork
{
    private readonly Dictionary<Type, object> _repositories = new();

    public int CompleteCallCount { get; private set; }

    public IGenericRepository<T> Repository<T>() where T : class => InMemory<T>();

    /// <summary>Same as <see cref="Repository{T}"/> but typed, so tests can inspect <c>Items</c>.</summary>
    public InMemoryGenericRepository<T> InMemory<T>() where T : class
    {
        if (!_repositories.TryGetValue(typeof(T), out var repository))
        {
            repository = new InMemoryGenericRepository<T>();
            _repositories[typeof(T)] = repository;
        }
        return (InMemoryGenericRepository<T>)repository;
    }

    public Task<int> CompleteAsync()
    {
        CompleteCallCount++;
        return Task.FromResult(0);
    }

    public void Dispose()
    {
    }
}
