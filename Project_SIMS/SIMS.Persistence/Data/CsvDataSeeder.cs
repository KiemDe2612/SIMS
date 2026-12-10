using Microsoft.EntityFrameworkCore;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;

namespace SIMS.Persistence.Data;

/// <summary>
/// First-run helper for <c>Storage:Provider = Csv</c>. <see cref="DbInitializer"/> and the large data set seeder write
/// the demo data to SQL Server through EF, so a CSV folder would start empty. This copies each domain table that is
/// still empty in CSV from the SQL database, so the CSV storage starts with the same data. Identity users stay in SQL.
/// A table that already has rows in CSV is left alone, so the copy never overwrites changes made in CSV mode.
/// </summary>
public static class CsvDataSeeder
{
    /// <returns>The number of rows copied for each entity type that was empty in CSV.</returns>
    public static async Task<IReadOnlyDictionary<string, int>> CopyFromSqlAsync(ApplicationDbContext context, IRepositoryFactory csv)
    {
        var copied = new Dictionary<string, int>();

        // Parents before children, so the files read like the database tables.
        await Copy(context.Departments);
        await Copy(context.Faculties);
        await Copy(context.Semesters);
        await Copy(context.Courses);
        await Copy(context.Students);
        await Copy(context.Enrollments);
        await Copy(context.AcademicRecords);
        await Copy(context.AuditLogs);
        return copied;

        async Task Copy<T>(DbSet<T> table) where T : BaseEntity
        {
            var target = csv.Create<T>();
            if ((await target.GetAllAsync()).Any()) return;

            // Soft-deleted rows are copied too: the CSV decorator hides them exactly like the EF query filter does.
            var rows = await table.IgnoreQueryFilters().AsNoTracking().ToListAsync();
            if (rows.Count == 0) return;

            await target.AddRangeAsync(rows);
            copied[typeof(T).Name] = rows.Count;
        }
    }
}
