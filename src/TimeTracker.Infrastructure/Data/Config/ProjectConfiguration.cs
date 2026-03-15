using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeTracker.Core.Projects;

namespace TimeTracker.Infrastructure.Data.Config;

public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
  public void Configure(EntityTypeBuilder<Project> builder)
  {
    builder.HasKey(p => p.ProjectId);

    // ProjectName como Owned Value Object → columna "Name"
    builder.OwnsOne(p => p.Name, name =>
    {
      name.Property(n => n.Value)
          .HasColumnName("Name")
          .HasMaxLength(ProjectName.MaxLength)
          .IsRequired();
    });

    builder.Property(p => p.Description)
           .HasMaxLength(500);

    // ClientId nullable: Project puede existir sin Client
    builder.Property(p => p.ClientId)
           .IsRequired(false);

    builder.HasOne<TimeTracker.Core.Clients.Client>()
           .WithMany()
           .HasForeignKey(p => p.ClientId)
           .IsRequired(false)
           .OnDelete(DeleteBehavior.SetNull);

    // RunningSession como Owned Entity (estado en memoria persistido)
    builder.OwnsOne(p => p.CurrentSession, session =>
    {
      session.Property(s => s.StartedAt).HasColumnName("Session_StartedAt");
      session.Property(s => s.RunningSince).HasColumnName("Session_RunningSince");
      session.Property(s => s.Accumulated).HasColumnName("Session_Accumulated");
    });

    builder.HasMany(p => p.TimeSessions)
           .WithOne()
           .HasForeignKey(ts => ts.ProjectId)
           .OnDelete(DeleteBehavior.Cascade);
  }
}
