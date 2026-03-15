using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using TimeTracker.UseCases;
using TimeTracker.UseCases.Projects;
using TimeTracker.UseCases.Projects.Create;

namespace TimeTracker.UI.ViewModels;

public class ProjectsViewModel
{

  private readonly CreateProjectHandler? _createProjectHandler;
  public ObservableCollection<ProjectDto> projects { get; } = new ObservableCollection<ProjectDto>();

  public ProjectsViewModel(CreateProjectHandler? createProjectHandler)
  {
    _createProjectHandler = createProjectHandler;
  }

  public async Task CreateProject(string name, string description, Guid clientId)
  {
    if (_createProjectHandler is null)
      throw new InvalidOperationException("CreateProjectHandler no está disponible.");
    var command = new CreateProjectCommand(name, description, clientId);
    var project = await _createProjectHandler.Handle(command, CancellationToken.None);
    projects.Add(new ProjectDto(project.ProjectId, project.Name, project.Description));
  }

}
