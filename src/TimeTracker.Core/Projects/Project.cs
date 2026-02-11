using System;
using System.Collections.Generic;
using System.Text;
using TimeTracker.Core.Sessions;


namespace TimeTracker.Core.Projects;

public class Project : IAggregateRoot
{
  public Guid ProjectId { get; private set; }

  public string Name { get; private set; } = null!;

  public string Description { get; private set; } = "";

  public Guid ClientId { get; private set; }

  public RunningSession? CurrentSession { get; private set; }

  private readonly List<TimeSession> _sessions = new();
  public IReadOnlyCollection<TimeSession> TimeSessions => _sessions;

  private Project() { } //EF Core requires a parameterless constructor

  public Project(Guid projectId, string name, string description)
  {
    ProjectId = projectId;
    Name = name;
    Description = description;
  }

  public void StartSession(DateTimeOffset now)
  {
    if (CurrentSession != null)
      throw new InvalidOperationException();

    CurrentSession = RunningSession.Start(now);
  }

  public void Pause(DateTimeOffset now)
  {
    if (CurrentSession is null)
      throw new InvalidOperationException("Cannot pause because there is no active session.");

    CurrentSession.Pause(now);
  }


  public void Resume(DateTimeOffset now)
{
    if (CurrentSession is null)
        throw new InvalidOperationException();
    CurrentSession.Resume(now);
}

  public void Stop(DateTimeOffset now)
  {
    if (CurrentSession is null)
      throw new InvalidOperationException();

    _sessions.Add(CurrentSession.Stop(now));
    CurrentSession = null;
  }
}
