using System;
using System.Collections.Generic;
using System.Text;

namespace TimeTracker.Core.Sessions;

public class RunningSession
{
  public DateTimeOffset StartedAt { get; private set; }
  public DateTimeOffset? RunningSince { get; private set; }
  public TimeSpan Accumulated { get; private set; }

  private RunningSession() { }

  public static RunningSession Start(DateTimeOffset now)
      => new(now);

  private RunningSession(DateTimeOffset startedAt)
  {
    StartedAt = startedAt;
    RunningSince = startedAt;
    Accumulated = TimeSpan.Zero;
  }

  public void Pause(DateTimeOffset now)
  {
    Accumulated += now - RunningSince!.Value;
    RunningSince = null;
  }

  public void Resume(DateTimeOffset now)
  {
    RunningSince = now;
  }

  public TimeSpan CurrentDuration(DateTimeOffset now) =>
      RunningSince.HasValue
          ? Accumulated + (now - RunningSince.Value)
          : Accumulated;

  public TimeSession Stop(DateTimeOffset now)
  {
    var duration = CurrentDuration(now);

    return TimeSession.Create(
      Guid.Empty,
        StartedAt,
        now,
        duration
    );
  }
}

