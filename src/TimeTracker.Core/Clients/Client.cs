using System;
using System.Collections.Generic;
using System.Text;
using TimeTracker.Core.Projects;

namespace TimeTracker.Core.Clients;

public class Client : IAggregateRoot
{
  public Guid Id { get; private set; } = Guid.NewGuid();
  public string ClientName { get; private set; } = null!;

  private readonly List<Project> _projects = new();
  public IReadOnlyCollection<Project> Projects => _projects.AsReadOnly();

  private Client() { } // EF Core

  public Client(string clientName)
  {
    if (string.IsNullOrWhiteSpace(clientName))
      throw new ArgumentException("El cliente no puede tener un nombre nulo o vacío.", nameof(clientName));

    ClientName = clientName;
  }

  public void Rename(string newName)
  {
    if (string.IsNullOrWhiteSpace(newName))
      throw new ArgumentException("El nombre no puede ser vacío.", nameof(newName));

    ClientName = newName;
  }
}
