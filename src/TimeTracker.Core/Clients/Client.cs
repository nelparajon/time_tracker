using System;
using System.Collections.Generic;
using System.Text;
using TimeTracker.Core.Projects;

namespace TimeTracker.Core.Clients;

public class Client
{
  public Guid Id { get; private set; } = Guid.NewGuid();
  public string ClientName { get; set; } = null!;
  public List<Project> Projects { get; set; } = new List<Project>();

  public Client(string clientName)
  {
    if (string.IsNullOrWhiteSpace(clientName))
      throw new ArgumentException("El cliente no puede tener un nombre nulo o vacío.", nameof(clientName));

    ClientName = clientName;
  }

  public void AddProject(Project project)
  {
    Projects.Add(project);
  }

}
