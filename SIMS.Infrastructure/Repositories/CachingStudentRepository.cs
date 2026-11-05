using System.Collections.Concurrent;
using System.Linq.Expressions;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;

namespace SIMS.Infrastructure.Repositories;

/// <summary>
/// Decorator pattern: bọc IGenericRepository&lt;Student&gt; để thêm bộ đệm (cache) trong bộ nhớ cho GetByIdAsync.
/// Ghi chú: Cache được lưu ở static/singleton level kèm cơ chế invalidation rõ ràng khi Add/Update/Remove,
/// vì cache scoped theo từng request sẽ không có tác dụng giữa các request độc lập.
/// </summary>
public class CachingStudentRepository : IGenericRepository<Student>
{
    private readonly IGenericRepository<Student> _inner;
    private readonly TimeSpan _cacheDuration;

    // Cache dùng chung (thread-safe) với thời gian sống ngắn
    private static readonly ConcurrentDictionary<Guid, (Student Student, DateTime Expiry)> _cache = new();

    public CachingStudentRepository(IGenericRepository<Student> inner, TimeSpan? cacheDuration = null)
    {
        _inner = inner;
        _cacheDuration = cacheDuration ?? TimeSpan.FromMinutes(5);
    }

    public async Task<Student?> GetByIdAsync(Guid id)
    {
        if (_cache.TryGetValue(id, out var entry))
        {
            if (DateTime.UtcNow <= entry.Expiry)
            {
                return entry.Student;
            }
            _cache.TryRemove(id, out _);
        }

        var student = await _inner.GetByIdAsync(id);
        if (student != null)
        {
            _cache[id] = (student, DateTime.UtcNow.Add(_cacheDuration));
        }

        return student;
    }

    public async Task<IEnumerable<Student>> GetAllAsync()
    {
        return await _inner.GetAllAsync();
    }

    public async Task<IEnumerable<Student>> FindAsync(Expression<Func<Student, bool>> expression)
    {
        return await _inner.FindAsync(expression);
    }

    public async Task AddAsync(Student entity)
    {
        await _inner.AddAsync(entity);
        Invalidate(entity.Id);
    }

    public async Task AddRangeAsync(IEnumerable<Student> entities)
    {
        await _inner.AddRangeAsync(entities);
        foreach (var entity in entities)
        {
            Invalidate(entity.Id);
        }
    }

    public void Update(Student entity)
    {
        _inner.Update(entity);
        Invalidate(entity.Id);
    }

    public void Remove(Student entity)
    {
        _inner.Remove(entity);
        Invalidate(entity.Id);
    }

    public void RemoveRange(IEnumerable<Student> entities)
    {
        _inner.RemoveRange(entities);
        foreach (var entity in entities)
        {
            Invalidate(entity.Id);
        }
    }

    public static void Invalidate(Guid id)
    {
        _cache.TryRemove(id, out _);
    }

    public static void ClearCache()
    {
        _cache.Clear();
    }
}

