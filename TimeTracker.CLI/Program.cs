using System;
using System.Threading;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TimeTracker.Core.Clients;
using TimeTracker.Core.Projects;
using TimeTracker.Infrastructure;
using TimeTracker.Infrastructure.Data;
using TimeTracker.Infrastructure.Repositories;
using TimeTracker.UseCases;
using TimeTracker.UseCases.Clients.Create;
using static Microsoft.AspNetCore.Hosting.Internal.HostingApplication;

var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory + "timetracker.db");
var dbOtherPath = Path.Combine(AppContext.BaseDirectory, "timetracker.db"); 
Console.WriteLine($"Database path: {dbPath}");
Console.WriteLine($"Database other path: {dbOtherPath}");

Console.WriteLine(File.Exists("appsettings.json"));
Console.WriteLine(Directory.GetCurrentDirectory());

var host = Host.CreateDefaultBuilder(args)
  .ConfigureLogging(logging =>
  {
    logging.ClearProviders();
    logging.AddConsole();
  })

  .ConfigureServices((context, services) =>
  {
    services.AddInfrastructureServices(context.Configuration);
    services.AddUseCases();
  })
  .Build();

using var scope = host.Services.CreateScope();
var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

context.Database.Migrate();

var project = new Project(
  new ProjectName("Project 1"),
  "Description for Project 1"
);

ProjectRepository projectRepo = new ProjectRepository(context);
await projectRepo.AddAsync(project, CancellationToken.None);

context.SaveChanges();

foreach (var m in context.Database.GetAppliedMigrations())
{
  Console.WriteLine($"Applied: {m}");
}

