using System.Reflection;
using FluentAssertions;
using SIMS.Domain.Entities;
using SIMS.Infrastructure.Repositories;

namespace SIMS.Tests;

/// <summary>
/// What happens to the stored data when a write is cancelled.
/// CsvRepository takes no CancellationToken, so a write cannot be cancelled through its API.
/// These tests raise the cancellation from the data being written: from the caller's batch (before the file
/// is touched) and from a property that is read while the rows are being serialized (inside the write).
/// </summary>
[Trait("Category", "Unit")]
public class CsvRepositoryInterruptedWriteTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "sims-csv-cancel-" + Guid.NewGuid().ToString("N"));
    private string FilePath => Path.Combine(_dir, "records.csv");
    private string TempFilePath => FilePath + ".tmp";

    public void Dispose()
    {
        if (Directory.Exists(_dir)) Directory.Delete(_dir, recursive: true);
    }

    [Fact]
    public async Task CancelledWhileReadingTheBatch_KeepsTheStoredFileUnchanged()
    {
        var repository = await RepositoryWithDataAsync();
        var before = await File.ReadAllBytesAsync(FilePath);
        using var cancellation = new CancellationTokenSource();
        var added = new Record { Name = "new-1" };

        IEnumerable<Record> Batch()
        {
            yield return added;
            cancellation.Cancel();
            cancellation.Token.ThrowIfCancellationRequested();
            yield return new Record { Name = "new-2" };
        }

        Func<Task> act = () => repository.AddRangeAsync(Batch());

        await act.Should().ThrowAsync<OperationCanceledException>();
        (await File.ReadAllBytesAsync(FilePath)).Should().Equal(before);
        (await new CsvRepository<Record>(FilePath).GetByIdAsync(added.Id)).Should().BeNull();
        (await repository.GetByIdAsync(added.Id)).Should().BeNull();
        File.Exists(TempFilePath).Should().BeFalse();
    }

    [Fact]
    public async Task CancelledDuringSerialization_KeepsTheStoredFileUnchanged()
    {
        var repository = await RepositoryWithDataAsync();
        var before = await File.ReadAllBytesAsync(FilePath);
        using var cancellation = new CancellationTokenSource();
        var added = CancellingRecord(cancellation);

        Func<Task> act = () => repository.AddAsync(added);

        // The property is read through reflection, so the cancellation arrives wrapped.
        (await act.Should().ThrowAsync<TargetInvocationException>())
            .WithInnerException<OperationCanceledException>();
        cancellation.IsCancellationRequested.Should().BeTrue();
        (await File.ReadAllBytesAsync(FilePath)).Should().Equal(before);
        (await new CsvRepository<Record>(FilePath).GetByIdAsync(added.Id)).Should().BeNull();
        File.Exists(TempFilePath).Should().BeFalse();
    }

    [Fact]
    public async Task CancelledDuringSerialization_TheNextWriteDoesNotStoreTheCancelledRecord()
    {
        var repository = await RepositoryWithDataAsync();
        using var cancellation = new CancellationTokenSource();
        var cancelled = CancellingRecord(cancellation);
        Func<Task> act = () => repository.AddAsync(cancelled);
        await act.Should().ThrowAsync<TargetInvocationException>();

        await repository.AddAsync(new Record { Name = "later" });

        (await new CsvRepository<Record>(FilePath).GetByIdAsync(cancelled.Id))
            .Should().BeNull("the cancelled write must not reach the file later");
    }

    [Fact]
    public async Task FailedUpdate_KeepsTheOldRecordInMemoryAndInTheFile()
    {
        var repository = await RepositoryWithDataAsync();
        var original = (await repository.GetAllAsync()).First();
        using var cancellation = new CancellationTokenSource();
        var replacement = CancellingRecord(cancellation);
        replacement.Id = original.Id;

        Action act = () => repository.Update(replacement);

        act.Should().Throw<TargetInvocationException>();
        (await repository.GetByIdAsync(original.Id)).Should().BeSameAs(original);
        (await new CsvRepository<Record>(FilePath).GetByIdAsync(original.Id))!.Name.Should().Be(original.Name);
    }

    [Fact]
    public async Task FailedRemove_KeepsTheRecordInMemoryAndInTheFile()
    {
        var repository = await RepositoryWithDataAsync();
        var records = (await repository.GetAllAsync()).ToList();
        // Another stored record fails while the file is being rewritten.
        records[1].OnRead = () => throw new OperationCanceledException();

        Action act = () => repository.Remove(records[0]);

        act.Should().Throw<TargetInvocationException>();
        (await repository.GetByIdAsync(records[0].Id)).Should().NotBeNull();
        records[1].OnRead = null;
        (await new CsvRepository<Record>(FilePath).GetByIdAsync(records[0].Id)).Should().NotBeNull();
    }

    private async Task<CsvRepository<Record>> RepositoryWithDataAsync()
    {
        var repository = new CsvRepository<Record>(FilePath);
        await repository.AddRangeAsync(Enumerable.Range(1, 3).Select(i => new Record { Name = $"existing-{i}" }));
        return repository;
    }

    /// <summary>A record that cancels the first time the repository reads it for writing.</summary>
    private static Record CancellingRecord(CancellationTokenSource cancellation)
    {
        var record = new Record { Name = "cancelled" };
        record.OnRead = () =>
        {
            record.OnRead = null;
            cancellation.Cancel();
            cancellation.Token.ThrowIfCancellationRequested();
        };
        return record;
    }

    public sealed class Record : BaseEntity
    {
        private string _name = string.Empty;

        /// <summary>Not a CSV column: only simple property types are stored.</summary>
        public Action? OnRead { get; set; }

        public string Name
        {
            get
            {
                OnRead?.Invoke();
                return _name;
            }
            set => _name = value;
        }
    }
}
