using System;
using System.Collections.Generic;
using System.Text;
using TimeTracker.Core.Sessions;


namespace TimeTracker.Core.Projects;

public class Project : IAggregateRoot
{
  public Guid ProjectId { get; private set; }
  public ProjectName Name { get; private set; } = null!;
  public string? Description { get; private set; }
  public Guid? ClientId { get; private set; }       // nullable: proyecto sin cliente

  public RunningSession? CurrentSession { get; private set; }

  private readonly List<TimeSession> _sessions = new();
  public IReadOnlyCollection<TimeSession> TimeSessions => _sessions.AsReadOnly();

  private Project() { } // EF Core

  public Project(ProjectName name, string? description = null, Guid? clientId = null)
  {
    ProjectId = Guid.NewGuid();
    Name = name ?? throw new ArgumentNullException(nameof(name));
    Description = description;
    ClientId = clientId;
  }

  public void AssignClient(Guid clientId) => ClientId = clientId;
  public void RemoveClient() => ClientId = null;

  public void StartSession(DateTimeOffset now)
  {
    if (CurrentSession != null)
      throw new InvalidOperationException("Ya existe una sesión activa.");

    CurrentSession = RunningSession.Start(now);
  }

  public void Pause(DateTimeOffset now)
  {
    if (CurrentSession is null)
      throw new InvalidOperationException("No hay sesión activa para pausar.");

    CurrentSession.Pause(now);
  }

  public void Resume(DateTimeOffset now)
  {
    if (CurrentSession is null)
      throw new InvalidOperationException("No hay sesión activa para reanudar.");

    CurrentSession.Resume(now);
  }

  public void Stop(DateTimeOffset now)
  {
    if (CurrentSession is null)
      throw new InvalidOperationException("No hay sesión activa para detener.");

    _sessions.Add(CurrentSession.Stop(now, ProjectId)); // ← pasa el ProjectId correcto
    CurrentSession = null;
  }
}
