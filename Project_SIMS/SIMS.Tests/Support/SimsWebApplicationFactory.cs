using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SIMS.Persistence.Data;

namespace SIMS.Tests.Support;

/// <summary>
/// Hosts the real SIMS.Web application for integration tests on a private in-memory SQLite database,
/// and authenticates requests through <see cref="TestAuthHandler"/>.
/// </summary>
public class SimsWebApplicationFactory : WebApplicationFactory<Program>
{
    // The connection must stay open: an in-memory SQLite database disappears when its connection closes.
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public SimsWebApplicationFactory()
    {
        _connection.Open();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Keep test output readable: EF would otherwise log every SQL statement.
        builder.ConfigureLogging(logging => logging.SetMinimumLevel(LogLevel.Warning));

        builder.ConfigureServices(services =>
        {
            foreach (var descriptor in services.Where(d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>)).ToList())
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<ApplicationDbContext>(options => options
                .UseSqlite(_connection)
                // The migrations target SQL Server; for SQLite create the schema from the model instead.
                .ReplaceService<IMigrator, EnsureCreatedMigrator>());

            services.AddAuthentication()
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.SchemeName, _ => { });

            // Only authentication is replaced; challenge/forbid stay on the Identity cookie scheme,
            // so anonymous users are redirected to the login page and forbidden users to AccessDenied.
            services.PostConfigure<AuthenticationOptions>(options =>
                options.DefaultAuthenticateScheme = TestAuthHandler.SchemeName);
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _connection.Dispose();
        }
    }

    /// <summary>Replaces EF migrations with EnsureCreated so the seed code in Program.cs works on SQLite.</summary>
    private sealed class EnsureCreatedMigrator : IMigrator
    {
        private readonly IDatabaseCreator _creator;

        public EnsureCreatedMigrator(IDatabaseCreator creator) => _creator = creator;

        public void Migrate(string? targetMigration = null) => _creator.EnsureCreated();

        public Task MigrateAsync(string? targetMigration = null, CancellationToken cancellationToken = default)
            => _creator.EnsureCreatedAsync(cancellationToken);

        public string GenerateScript(string? fromMigration = null, string? toMigration = null, MigrationsSqlGenerationOptions options = MigrationsSqlGenerationOptions.Default)
            => string.Empty;
    }
}
