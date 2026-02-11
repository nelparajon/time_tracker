using System;
using System.Collections.Generic;
using System.Text;
using TimeTracker.Core.Sessions;

namespace TimeTracker.Infrastructure;

public class TimeSessionConfiguration : IEntityTypeConfiguration<TimeSession>
{
  public void Configure(EntityTypeBuilder<TimeSession> builder)
  {
    builder.HasKey(ts => ts.Id);
    builder.Property(ts => ts.ProjectId)
       .IsRequired();
    builder.Property(ts => ts.StartedAt)
      .IsRequired();
    builder.Property(ts => ts.EndedAt)
      .IsRequired();
    builder.Property(ts => ts.Duration)
      .IsRequired();
   
  }

}
