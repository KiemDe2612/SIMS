using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;
using SIMS.Infrastructure.Repositories;
using SIMS.Persistence.Data;
using SIMS.Persistence.Repositories;

namespace SIMS.Tests;

/// <summary>
/// Starts the real ASP.NET Core pipeline (routing, authorization, dependency injection) in memory.
/// The SQL Server DbContext is replaced by the EF in-memory provider so no database is needed.
/// </summary>
public class SimsWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        var databaseName = "sims-integration-" + Guid.NewGuid().ToString("N");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase(databaseName));
        });
    }
}

public class WebApplicationIntegrationTests : IDisposable
{
    private readonly string _csvDirectory = Path.Combine(Path.GetTempPath(), "sims-int-csv-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_csvDirectory)) Directory.Delete(_csvDirectory, recursive: true);
    }

    private static WebApplicationFactoryClientOptions NoRedirect => new() { AllowAutoRedirect = false };

    private WebApplicationFactory<Program> CreateCsvFactory() =>
        new SimsWebApplicationFactory().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("Storage:Provider", "Csv");
            builder.UseSetting("Storage:CsvDirectory", _csvDirectory);
        });

    [Fact]
    public async Task HomePage_DoesNotReturnAServerError()
    {
        using var factory = new SimsWebApplicationFactory();
        using var client = factory.CreateClient(NoRedirect);

        var response = await client.GetAsync("/");

        ((int)response.StatusCode).Should().BeLessThan(500);
    }

    [Fact]
    public async Task AdministratorPage_RedirectsAnonymousUsersToLogin()
    {
        using var factory = new SimsWebApplicationFactory();
        using var client = factory.CreateClient(NoRedirect);

        var response = await client.GetAsync("/Students");

        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location!.ToString().Should().Contain("Login");
    }

    [Fact]
    public void DefaultConfiguration_UsesTheSqlUnitOfWork()
    {
        using var factory = new SimsWebApplicationFactory();
        using var scope = factory.Services.CreateScope();

        scope.ServiceProvider.GetRequiredService<IUnitOfWork>().Should().BeOfType<UnitOfWork>();
    }

    [Fact]
    public void CsvConfiguration_UsesTheCsvUnitOfWork()
    {
        using var factory = CreateCsvFactory();
        using var scope = factory.Services.CreateScope();

        scope.ServiceProvider.GetRequiredService<IUnitOfWork>().Should().BeOfType<CsvUnitOfWork>();
        scope.ServiceProvider.GetRequiredService<IRepositoryFactory>().Should().BeOfType<CsvRepositoryFactory>();
    }

    [Fact]
    public async Task CsvConfiguration_SavesDomainDataToACsvFile()
    {
        using var factory = CreateCsvFactory();
        using var scope = factory.Services.CreateScope();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        await unitOfWork.Repository<Course>().AddAsync(new Course { Code = "PRN211", Title = "Applied Programming", Credits = 3 });
        var saved = await unitOfWork.CompleteAsync();

        saved.Should().BeGreaterThan(0);
        var file = Path.Combine(_csvDirectory, "Course.csv");
        File.Exists(file).Should().BeTrue();
        (await File.ReadAllTextAsync(file)).Should().Contain("PRN211");
    }
}
