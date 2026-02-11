using System;
using System.Collections.Generic;
using System.Text;
using TimeTracker.Core.Projects;

namespace TimeTracker.Core.Sessions;

public class TimeSession
{
  public Guid Id { get; private set; }

  public Guid ProjectId { get; private set; }

  public DateTimeOffset StartedAt { get; private set; }
  public DateTimeOffset EndedAt { get; private set; }
  public TimeSpan Duration { get; private set; }

  private TimeSession() { }

  internal static TimeSession Create(Guid projectId,
      DateTimeOffset startedAt,
      DateTimeOffset endedAt,
      TimeSpan duration)
  {
    return new TimeSession
    {
      Id = Guid.NewGuid(),
      ProjectId = projectId,
      StartedAt = startedAt,
      EndedAt = endedAt,
      Duration = duration
    };
  }
}
