namespace SIMS.Domain.Interfaces;

/// <summary>
/// Abstract factory for repositories. It lets the composition root choose the storage technology
/// (for example CSV files) without the application services knowing which class is created.
/// </summary>
public interface IRepositoryFactory
{
    /// <summary>True when this factory can create a repository for <typeparamref name="T"/>.</summary>
    bool CanCreate<T>() where T : class;

    /// <summary>Creates (or returns the shared) repository for <typeparamref name="T"/>.</summary>
    IGenericRepository<T> Create<T>() where T : class;
}
