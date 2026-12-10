using System.Linq.Expressions;
using SIMS.Domain.Interfaces;

namespace SIMS.Infrastructure.Repositories;

/// <summary>
/// <see cref="IUnitOfWork"/> for CSV storage. Repositories come from an <see cref="IRepositoryFactory"/>, so the
/// application services keep calling <c>Repository&lt;T&gt;()</c> and <c>CompleteAsync()</c> unchanged.
/// <para>
/// CSV repositories write to the file as soon as a change is made, so there is nothing left to commit.
/// <see cref="CompleteAsync"/> therefore returns the number of entity changes made since the previous call,
/// because the services treat a value greater than zero as "saved".
/// </para>
/// <para>
/// ASP.NET Core Identity users (<c>AppUser</c>) are not <c>BaseEntity</c> rows and remain in SQL Server. For
/// such types the unit of work delegates to the optional <c>fallback</c> unit of work.
/// </para>
/// </summary>
public class CsvUnitOfWork : IUnitOfWork
{
    private readonly IRepositoryFactory _factory;
    private readonly IUnitOfWork? _fallback;
    private readonly Dictionary<Type, object> _repositories = new();
    private int _pendingChanges;

    public CsvUnitOfWork(IRepositoryFactory factory, IUnitOfWork? fallback = null)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        _fallback = fallback;
    }

    public IGenericRepository<T> Repository<T>() where T : class
    {
        if (_repositories.TryGetValue(typeof(T), out var existing))
            return (IGenericRepository<T>)existing;

        IGenericRepository<T> repository;
        if (_factory.CanCreate<T>())
        {
            repository = new ChangeCountingRepository<T>(_factory.Create<T>(), n => Interlocked.Add(ref _pendingChanges, n));
        }
        else if (_fallback != null)
        {
            repository = _fallback.Repository<T>();
        }
        else
        {
            throw new NotSupportedException(
                $"{typeof(T).Name} cannot be stored in CSV and no fallback unit of work was supplied.");
        }

        _repositories[typeof(T)] = repository;
        return repository;
    }

    public async Task<int> CompleteAsync()
    {
        var csvChanges = Interlocked.Exchange(ref _pendingChanges, 0);
        var fallbackChanges = _fallback != null ? await _fallback.CompleteAsync() : 0;
        return csvChanges + fallbackChanges;
    }

    public void Dispose()
    {
        // The fallback (SQL) unit of work is owned and disposed by the DI container.
    }

    /// <summary>Counts mutating calls so that CompleteAsync can report how many changes were made.</summary>
    private sealed class ChangeCountingRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly IGenericRepository<T> _inner;
        private readonly Action<int> _onChange;

        public ChangeCountingRepository(IGenericRepository<T> inner, Action<int> onChange)
        {
            _inner = inner;
            _onChange = onChange;
        }

        public Task<T?> GetByIdAsync(Guid id) => _inner.GetByIdAsync(id);

        public Task<IEnumerable<T>> GetAllAsync() => _inner.GetAllAsync();

        public Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> expression) => _inner.FindAsync(expression);

        public Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, Expression<Func<T, bool>>? predicate = null)
            => _inner.GetPagedAsync(pageIndex, pageSize, predicate);

        public async Task AddAsync(T entity)
        {
            await _inner.AddAsync(entity);
            _onChange(1);
        }

        public async Task AddRangeAsync(IEnumerable<T> entities)
        {
            var list = entities.ToList();
            await _inner.AddRangeAsync(list);
            _onChange(list.Count);
        }

        public void Update(T entity)
        {
            _inner.Update(entity);
            _onChange(1);
        }

        public void Remove(T entity)
        {
            _inner.Remove(entity);
            _onChange(1);
        }

        public void RemoveRange(IEnumerable<T> entities)
        {
            var list = entities.ToList();
            _inner.RemoveRange(list);
            _onChange(list.Count);
        }
    }
}
