using InvestmentPortfolio.Infrastructure.Config;
using InvestmentPortfolio.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace InvestmentPortfolio.API.Config;

public static class DatabaseConfig
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration config, IHostEnvironment env)
    {
        var solutionRoot = Path.GetFullPath(Path.Combine(env.ContentRootPath, ".."));
        var dbAbsolutePath = DatabasePathResolver.ResolveAbsolutePath(config, solutionRoot);
        Directory.CreateDirectory(Path.GetDirectoryName(dbAbsolutePath)!);

        var connString = DatabasePathResolver.BuildSqliteConnectionString(dbAbsolutePath);
        //services.AddDbContext<AppDbContext>(options => options.UseSqlite(connString));
        services.AddDbContext<AppDbContext>((sp, options) =>
        {
            options.UseSqlite(connString);
        }, ServiceLifetime.Scoped);

        return services;
    }
}
