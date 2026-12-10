using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;
using SIMS.Persistence.Data;
using SIMS.Persistence.Queries;
using SIMS.Persistence.Repositories;
using SIMS.Application.Interfaces;
using SIMS.Application.Services;
using SIMS.Application.Services.Grading;
using SIMS.Application.Services.Import;
using SIMS.Application.Services.Observers;
using SIMS.Application.Services.Queries;
using SIMS.Application.Services.Strategies;
using SIMS.Infrastructure.Repositories;
using SIMS.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Identity
builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultUI()
    .AddDefaultTokenProviders();

// Memory Cache
builder.Services.AddMemoryCache();

// Add DI for Repositories and Unit of Work
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<GenericRepository<Student>>();
builder.Services.AddScoped<IGenericRepository<Student>>(sp =>
{
    var inner = sp.GetRequiredService<GenericRepository<Student>>();
    var cache = sp.GetRequiredService<IMemoryCache>();
    return new CachingStudentRepository(inner, cache);
});

// Storage:Provider selects where the domain data (students, courses, enrolments...) lives:
//   "SqlServer" (default) - EF Core repositories
//   "Csv"                 - one CSV file per entity in Storage:CsvDirectory (Identity users stay in SQL Server)
var storage = builder.Configuration.GetSection("Storage");
var useCsvStorage = string.Equals(storage["Provider"] ?? "SqlServer", "Csv", StringComparison.OrdinalIgnoreCase);

if (useCsvStorage)
{
    var csvDirectory = Path.GetFullPath(storage["CsvDirectory"] ?? "App_Data/csv", builder.Environment.ContentRootPath);

    // One factory (and therefore one repository per file) for the whole application.
    builder.Services.AddSingleton<IRepositoryFactory>(new CsvRepositoryFactory(csvDirectory));
    builder.Services.AddScoped<UnitOfWork>();
    builder.Services.AddScoped<IUnitOfWork>(sp => new CsvUnitOfWork(
        sp.GetRequiredService<IRepositoryFactory>(),
        sp.GetRequiredService<UnitOfWork>()));
}
else
{
    builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
}

// Add DI for Services
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<IFacultyService, FacultyService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<IStudentPortalService, StudentPortalService>();
builder.Services.AddScoped<IExportService, ExportService>();
// The last registration wins when a single IGpaCalculationStrategy is injected (TranscriptService), so TenPointStrategy stays last.
// Report pages receive all of them through IEnumerable<IGpaCalculationStrategy>.
builder.Services.AddScoped<IGpaCalculationStrategy, FourPointStrategy>();
builder.Services.AddScoped<IGpaCalculationStrategy, LetterGradeStrategy>();
builder.Services.AddScoped<IGpaCalculationStrategy, TenPointStrategy>();
builder.Services.AddScoped<ITranscriptService, TranscriptService>();
builder.Services.AddScoped<IUserFactory, UserFactory>();
builder.Services.AddScoped<IStudentImportService, StudentImportService>();
builder.Services.AddScoped<IAcademicStatisticsService, AcademicStatisticsService>();
builder.Services.AddScoped<IGradeImportService, GradeImportService>();
builder.Services.AddScoped<IGradeObserver, AuditLogGradeObserver>();
if (useCsvStorage)
{
    // The SQL query services read ApplicationDbContext directly, so CSV mode needs versions that use the repositories.
    builder.Services.AddScoped<IStudentQueryService, RepositoryStudentQueryService>();
    builder.Services.AddScoped<ICourseQueryService, RepositoryCourseQueryService>();
}
else
{
    builder.Services.AddScoped<IStudentQueryService, StudentQueryService>();
    builder.Services.AddScoped<ICourseQueryService, CourseQueryService>();
}

// Add Observer Pattern for Enrollments
builder.Services.AddScoped<IEnrollmentObserver, AuditLogEnrollmentObserver>();
builder.Services.AddScoped<IEnrollmentObserver, NotificationEnrollmentObserver>();
builder.Services.AddScoped<IEnrollmentSubject, EnrollmentSubject>();

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

// Seed data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        await DbInitializer.SeedUsersAndRolesAsync(services);

        // Optional: generate a large data set for paging/performance demos (see README).
        if (builder.Configuration.GetValue<bool>("Seed:LargeDataset:Enabled"))
        {
            var seedOptions = new LargeDatasetOptions(
                builder.Configuration.GetValue("Seed:LargeDataset:Students", 10_000),
                builder.Configuration.GetValue("Seed:LargeDataset:Courses", 500),
                builder.Configuration.GetValue("Seed:LargeDataset:EnrollmentsPerStudent", 10));
            await LargeDatasetSeeder.SeedAsync(services.GetRequiredService<ApplicationDbContext>(), seedOptions);
        }

        // CSV mode: the seed above went to SQL Server, so copy it into the (still empty) CSV files.
        if (useCsvStorage)
        {
            var copied = await CsvDataSeeder.CopyFromSqlAsync(
                services.GetRequiredService<ApplicationDbContext>(),
                services.GetRequiredService<IRepositoryFactory>());
            services.GetRequiredService<ILogger<Program>>().LogInformation(
                "CSV storage ready. Copied from SQL: {Copied}",
                copied.Count == 0 ? "nothing (CSV files already had data)" : string.Join(", ", copied.Select(kv => $"{kv.Key}={kv.Value}")));
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred seeding the DB.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
// The UI is English only. Dates and numbers always use en-GB (dd/MM/yyyy, decimal point),
// whatever the server's or the browser's language is.
var uiCulture = CultureInfo.GetCultureInfo("en-GB");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(uiCulture),
    SupportedCultures = [uiCulture],
    SupportedUICultures = [uiCulture]
});
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.UseStaticFiles();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();

// Exposes the generated Program class so integration tests can use WebApplicationFactory<Program>.
public partial class Program { }
