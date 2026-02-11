using TimeTracker.Core.IRepositories;
using TimeTracker.Infrastructure.Data;
using TimeTracker.Infrastructure.Repositories;


namespace TimeTracker.Infrastructure;
public static class InfrastructureServiceExtensions
{
  public static IServiceCollection AddInfrastructureServices(
    this IServiceCollection services,
    ConfigurationManager config,
    ILogger logger)
  {
    // Try to get connection strings:
    // 1. "SqliteConnection" - fallback to SQLite
    string? connectionString = config.GetConnectionString("SqliteConnection");
    Guard.Against.Null(connectionString);

    services.AddDbContext<AppDbContext>((provider, options) =>
    {
      options.UseSqlite(connectionString);
    });

    services.AddScoped<IProjectRepository, RepositoryProject>();

    
    if (logger.IsEnabled(LogLevel.Information))
    {
      logger.Log(LogLevel.Information, default, "RepositoryProject services registered in Infrastructure", null, (state, ex) => state);
    }

    return services;
  }
}
