using TimeTracker.Core.Projects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TimeTracker.Infrastructure;

public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
  public void Configure(EntityTypeBuilder<Project> builder)
  {
    builder.HasKey(p => p.ProjectId);

    builder.Property(p => p.Name)
      .HasMaxLength(100)
      .IsRequired();
    builder.Property(p => p.Description)
      .HasMaxLength(500);

    builder.Ignore(p => p.CurrentSession);

    builder.HasMany(p => p.TimeSessions)
      .WithOne()
      .HasForeignKey(ts => ts.ProjectId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
