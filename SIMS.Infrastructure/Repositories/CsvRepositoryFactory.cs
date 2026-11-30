using System.Collections.Concurrent;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;

namespace SIMS.Infrastructure.Repositories;

/// <summary>
/// Creational pattern (Factory): builds one file-backed repository per entity type
/// (<c>{directory}/{EntityName}.csv</c>) and wraps it in <see cref="SoftDeleteRepository{T}"/> so that it
/// behaves like the EF repository. Register it as a singleton: <see cref="CsvRepository{T}"/> keeps the file
/// contents in memory, so two instances over the same file would overwrite each other's changes.
/// </summary>
public class CsvRepositoryFactory : IRepositoryFactory
{
    private readonly string _directory;
    private readonly ConcurrentDictionary<Type, object> _repositories = new();

    public CsvRepositoryFactory(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        _directory = directory;
    }

    public bool CanCreate<T>() where T : class => typeof(BaseEntity).IsAssignableFrom(typeof(T));

    public IGenericRepository<T> Create<T>() where T : class
    {
        if (!CanCreate<T>())
            throw new NotSupportedException(
                $"{typeof(T).Name} does not derive from BaseEntity, so it cannot be stored in a CSV file.");

        return (IGenericRepository<T>)_repositories.GetOrAdd(typeof(T), Build);
    }

    private object Build(Type entityType)
    {
        var path = Path.Combine(_directory, entityType.Name + ".csv");
        var csv = Activator.CreateInstance(typeof(CsvRepository<>).MakeGenericType(entityType), path)!;
        return Activator.CreateInstance(typeof(SoftDeleteRepository<>).MakeGenericType(entityType), csv)!;
    }
}
