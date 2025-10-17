namespace InvestmentPortfolio.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        // Allow env override (useful in CI)
        var envOverride = Environment.GetEnvironmentVariable("DB_PATH");
        string dbPath;

        if (!string.IsNullOrWhiteSpace(envOverride))
        {
            dbPath = Path.GetFullPath(envOverride);
        }
        else
        {
            var solutionRoot = FindSolutionRoot() 
                               ?? throw new InvalidOperationException("Solution root not found.");
            // Keep this in sync with appsettings.json
            var relativeDbPath = "db/portfolio.db";
            dbPath = Path.GetFullPath(Path.Combine(solutionRoot, relativeDbPath));
        }

        Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlite($"Data Source={dbPath}");

        return new AppDbContext(optionsBuilder.Options);
    }

    private static string? FindSolutionRoot()
    {
        // Start from current directory and walk up looking for the .sln
        var current = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (current != null)
        {
            if (current.GetFiles("InvestmentPortfolio.sln").Any())
                return current.FullName;

            current = current.Parent;
        }
        return null;
    }
}