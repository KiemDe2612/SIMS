using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;
using SIMS.Persistence.Data;
using SIMS.Persistence.Repositories;
using SIMS.Infrastructure.Repositories;
using SIMS.Application.Interfaces;
using SIMS.Application.Services;

var builder = WebApplication.CreateBuilder(args);

// Add Database (ASP.NET Core Identity always uses SQL Server)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Identity
builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultUI()
    .AddDefaultTokenProviders();

// Add DI for Repositories and Unit of Work.
// Storage:Provider selects where the domain data (students, courses, enrolments...) lives:
//   "SqlServer" (default) - EF Core repositories
//   "Csv"                 - one CSV file per entity in Storage:CsvDirectory (Identity users stay in SQL Server)
var storage = builder.Configuration.GetSection("Storage");
var storageProvider = storage["Provider"] ?? "SqlServer";

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
if (string.Equals(storageProvider, "Csv", StringComparison.OrdinalIgnoreCase))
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
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.UseStaticFiles();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();

// Makes the entry point visible to WebApplicationFactory<Program> in the integration tests.
public partial class Program { }
