using System;
using System.Collections.Generic;
using System.Text;
using TimeTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Design;

namespace TimeTracker.Infrastructure;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
  public AppDbContext CreateDbContext(string[] args)
  {
    var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
    optionsBuilder.UseSqlite("Data Source=TimeTracker.db");

    return new AppDbContext(optionsBuilder.Options);
  }
}
