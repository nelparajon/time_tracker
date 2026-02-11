using System;
using System.Collections.Generic;
using System.Text;
using TimeTracker.Core.Clients;

namespace TimeTracker.Infrastructure;

public class ClientConfiguration : IEntityTypeConfiguration<Client>
{
  public void Configure(EntityTypeBuilder<Client> builder)
  {

    builder.HasKey(c => c.Id);
    builder.Property(c => c.ClientName)
      .HasMaxLength(100)
      .IsRequired();

    builder.HasMany(c => c.Projects)
      .WithOne()
      .HasForeignKey(p => p.ClientId)
      .OnDelete(DeleteBehavior.Cascade);
  
  }
}
