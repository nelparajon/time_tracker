using Microsoft.Extensions.DependencyInjection;
using TimeTracker.UseCases.Clients.Create;
using TimeTracker.UseCases.Projects.AssignClient;
using TimeTracker.UseCases.Projects.Create;
using TimeTracker.UseCases.Projects.List;
using TimeTracker.UseCases.Projects.StartSession;

namespace TimeTracker.UseCases;

public static class AddUseCasesServices
{
  public static IServiceCollection AddUseCases(this IServiceCollection services)
  {
    services.AddScoped<CreateClientHandler>();
    services.AddScoped<CreateProjectHandler>();
    services.AddScoped<AssignClientToProjectHandler>();
    services.AddScoped<StartProjectSessionHandler>();
    services.AddScoped<GetAllProjectsHandler>();

    return services;
  }
}

