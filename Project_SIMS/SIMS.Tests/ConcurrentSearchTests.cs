using System.Diagnostics;
using System.Net;
using System.Text.RegularExpressions;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using SIMS.Domain.Constants;
using SIMS.Persistence.Data;
using SIMS.Tests.Support;
using Xunit.Abstractions;

namespace SIMS.Tests;

/// <summary>
/// Concurrent search through the real web application on the large data set (10,000 students, seed 12345):
/// 5 waves of 8 simultaneous signed-in requests. Accepted when the nearest-rank p95 is at most 2,500 ms.
/// </summary>
[Trait("Category", "Performance")]
[Collection(ConcurrentSearchCollection.Name)]
public class ConcurrentSearchTests : IClassFixture<ConcurrentSearchTests.LargeWebFixture>
{
    private const int Waves = 5;
    private const int RequestsPerWave = 8;
    private const double P95LimitMilliseconds = 2_500;
    private const string SearchedStudentId = "LD05000";

    private readonly LargeWebFixture _fixture;
    private readonly ITestOutputHelper _output;

    public ConcurrentSearchTests(LargeWebFixture fixture, ITestOutputHelper output)
    {
        _fixture = fixture;
        _output = output;
    }

    [Fact]
    public async Task StudentSearch_EightConcurrentRequests_FiveWaves_P95IsWithinLimit()
    {
        var adminId = await SeedLookup.GetUserIdAsync(_fixture.Factory, SeedLookup.AdminEmail);
        using var client = _fixture.Factory.CreateClientAs(AppRoles.Administrator, adminId);

        // Warm-up (not measured): compiles the views and the query before timing starts.
        await RunWaveAsync(client);

        var results = new List<SearchResult>();
        for (var wave = 0; wave < Waves; wave++)
        {
            results.AddRange(await RunWaveAsync(client));
        }

        results.Should().HaveCount(Waves * RequestsPerWave);
        foreach (var result in results)
        {
            result.Status.Should().Be(HttpStatusCode.OK);
            result.Html.Should().Contain("Showing 1–1 of 1").And.Contain(SearchedStudentId);
            Regex.Matches(result.Html, "class=\"code-badge\"").Should().ContainSingle("the search has exactly one result row");
        }

        // Nearest-rank percentile: the value at position ceil(0.95 * 40) = 38 of the ascending list.
        var sorted = results.Select(r => r.Milliseconds).OrderBy(ms => ms).ToList();
        var rank = (int)Math.Ceiling(0.95 * sorted.Count);
        var p95 = sorted[rank - 1];
        var max = sorted[^1];
        _output.WriteLine($"Concurrent search: {sorted.Count} requests, p95 (rank {rank}) = {p95:F1} ms, max = {max:F1} ms");
        PerformanceReport.Add("Concurrent search over HTTP: p95 (8 at a time, 40 requests)", p95, "nearest rank, element 38 of 40");
        PerformanceReport.Add("Concurrent search over HTTP: max (8 at a time, 40 requests)", max);

        rank.Should().Be(38);
        p95.Should().BeLessThanOrEqualTo(P95LimitMilliseconds);
    }

    private static async Task<SearchResult[]> RunWaveAsync(HttpClient client)
    {
        var requests = Enumerable.Range(0, RequestsPerWave).Select(_ => Task.Run(async () =>
        {
            var watch = Stopwatch.StartNew();
            using var response = await client.GetAsync($"/Students?q={SearchedStudentId}");
            var html = await response.Content.ReadAsStringAsync();
            watch.Stop();
            return new SearchResult(response.StatusCode, html, watch.Elapsed.TotalMilliseconds);
        }));
        return await Task.WhenAll(requests);
    }

    private sealed record SearchResult(HttpStatusCode Status, string Html, double Milliseconds);

    /// <summary>Starts the application once and fills it with the large data set.</summary>
    public sealed class LargeWebFixture : IAsyncLifetime
    {
        private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"sims-concurrent-{Guid.NewGuid():N}.db");

        public FileDatabaseFactory Factory { get; private set; } = null!;

        public async Task InitializeAsync()
        {
            Factory = new FileDatabaseFactory($"DataSource={_databasePath}");
            using var scope = Factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await LargeDatasetSeeder.SeedAsync(db, new LargeDatasetOptions());
            (await db.Students.CountAsync(s => s.StudentId.StartsWith(LargeDatasetSeeder.StudentIdPrefix))).Should().Be(10_000);
        }

        public async Task DisposeAsync()
        {
            await Factory.DisposeAsync();
            SqliteConnection.ClearAllPools();
            if (File.Exists(_databasePath)) File.Delete(_databasePath);
        }
    }

    /// <summary>
    /// The usual integration-test host, but on a SQLite file instead of one shared in-memory connection:
    /// a single SqliteConnection must not be used by several requests at the same time.
    /// </summary>
    public sealed class FileDatabaseFactory : SimsWebApplicationFactory
    {
        private readonly string _connectionString;

        public FileDatabaseFactory(string connectionString) => _connectionString = connectionString;

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            builder.ConfigureServices(services =>
            {
                foreach (var descriptor in services.Where(d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>)).ToList())
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<ApplicationDbContext>(options => options
                    .UseSqlite(_connectionString)
                    .ReplaceService<IMigrator, CreateSchemaMigrator>());
            });
        }
    }

    /// <summary>Same idea as the migrator inside SimsWebApplicationFactory (private there): build the schema from the model.</summary>
    private sealed class CreateSchemaMigrator : IMigrator
    {
        private readonly IDatabaseCreator _creator;

        public CreateSchemaMigrator(IDatabaseCreator creator) => _creator = creator;

        public void Migrate(string? targetMigration = null) => _creator.EnsureCreated();

        public Task MigrateAsync(string? targetMigration = null, CancellationToken cancellationToken = default)
            => _creator.EnsureCreatedAsync(cancellationToken);

        public string GenerateScript(string? fromMigration = null, string? toMigration = null, MigrationsSqlGenerationOptions options = MigrationsSqlGenerationOptions.Default)
            => string.Empty;
    }
}

/// <summary>Runs the timing test on its own, so other test classes do not distort the measurement.</summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public class ConcurrentSearchCollection
{
    public const string Name = "ConcurrentSearch";
}
