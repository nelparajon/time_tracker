using TimeTracker.Core.Clients;
using TimeTracker.Core.Projects;
using TimeTracker.Core.Sessions;

namespace TimeTracker.Infrastructure.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
  public DbSet<Client> Clients => Set<Client>();
  public DbSet<Project> Projects => Set<Project>();
  public DbSet<TimeSession> TimeSessions => Set<TimeSession>();


  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);
    modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
  }

  public override int SaveChanges() =>
        SaveChangesAsync().GetAwaiter().GetResult();
}
