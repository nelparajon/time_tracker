using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using TimeTracker.Infrastructure.Data;
using TimeTracker.Infrastructure.Data.Queries;
using TimeTracker.Core.IRepositories;
using TimeTracker.Infrastructure.Repositories;

namespace TimeTracker.Infrastructure;

public static class InfrastructureServiceExtensions
{
  public static IServiceCollection AddInfrastructureServices(
    this IServiceCollection services,
    IConfiguration configuration)
  {
    var connectionString = configuration.GetConnectionString("Sqlite")
      ?? throw new InvalidOperationException("La cadena de conexión 'Sqlite' no está configurada.");

    services.AddDbContext<AppDbContext>((provider, options) =>
    {
      options.UseSqlite(connectionString);
    });

    services.AddScoped<IProjectRepository, ProjectRepository>();
    services.AddScoped<IClientRepository, ClientRepository>();
    services.AddScoped<IClientsQueryRepositories, ClientsQuery>();

    return services;
  }
}
