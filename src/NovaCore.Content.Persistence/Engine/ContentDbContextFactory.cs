using Microsoft.EntityFrameworkCore.Design;

namespace NovaCore.Content.Persistence.Engine;

/// <summary>
/// Builds the context for EF design-time tools.
/// </summary>
public sealed class ContentDbContextFactory : IDesignTimeDbContextFactory<ContentDbContext>
{
    /// <summary>
    /// Creates a context without the application host.
    /// </summary>
    /// <param name="args">Tool arguments</param>
    /// <returns>The context</returns>
    public ContentDbContext CreateDbContext(string[] args)
    {
        // Scaffolding never connects, so a placeholder is enough when the variable is unset
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Host=localhost;Database=content";

        var options = new DbContextOptionsBuilder<ContentDbContext>()
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention()
            .Options;

        return new ContentDbContext(options);
    }
}
