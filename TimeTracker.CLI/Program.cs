using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;

internal class Program
{
  private static async Task Main(string[] args)
  {
    var builder = Host.CreateDefaultBuilder(args);

    var host = builder.Build();

    host.Services.CreateScope().ServiceProvider.GetRequiredService<ILogger<Program>>().LogInformation("TimeTracker CLI started.");

    await host.RunAsync();
  }
}
