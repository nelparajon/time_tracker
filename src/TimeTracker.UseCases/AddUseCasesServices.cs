using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using TimeTracker.UseCases.Clients.Create;
using TimeTracker.UseCases.Projects.AssignClient;
using TimeTracker.UseCases.Projects.Create;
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

    return services;
  }

}
