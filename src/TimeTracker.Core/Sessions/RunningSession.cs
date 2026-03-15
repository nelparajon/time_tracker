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

  public static RunningSession Start(DateTimeOffset now) => new(now);

  private RunningSession(DateTimeOffset startedAt)
  {
    StartedAt = startedAt;
    RunningSince = startedAt;
    Accumulated = TimeSpan.Zero;
  }

  public void Pause(DateTimeOffset now)
  {
    if (RunningSince is null)
      throw new InvalidOperationException("La sesión ya está pausada.");

    Accumulated += now - RunningSince.Value;
    RunningSince = null;
  }

  public void Resume(DateTimeOffset now)
  {
    if (RunningSince.HasValue)
      throw new InvalidOperationException("La sesión ya está en marcha.");

    RunningSince = now;
  }

  public TimeSpan CurrentDuration(DateTimeOffset now) =>
    RunningSince.HasValue
      ? Accumulated + (now - RunningSince.Value)
      : Accumulated;

  public TimeSession Stop(DateTimeOffset now, Guid projectId)
  {
    var duration = CurrentDuration(now);
    return TimeSession.Create(projectId, StartedAt, now, duration);
  }
}

