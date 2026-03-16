using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TimeTracker.Core.Projects;
using TimeTracker.UseCases.Projects;
using TimeTracker.UseCases.Projects.Create;
using TimeTracker.UseCases.Projects.List;

namespace TimeTracker.UI.ViewModels;

public partial class ProjectsViewModel : ViewModelBase
{
  private readonly CreateProjectHandler _createProjectHandler;
  private readonly GetAllProjectsHandler _getAllProjectsHandler;

  public ObservableCollection<ProjectDto> Projects { get; } = new();

  [ObservableProperty]
  private string _newProjectName = string.Empty;

  [ObservableProperty]
  private string? _newProjectDescription;

  public ProjectsViewModel(
    CreateProjectHandler createProjectHandler,
    GetAllProjectsHandler getAllProjectsHandler)
  {
    _createProjectHandler = createProjectHandler;
    _getAllProjectsHandler = getAllProjectsHandler;
  }

  [RelayCommand]
  private async Task LoadProjectsAsync()
  {
    IsBusy = true;
    ErrorMessage = null;
    SuccessMessage = null;
    try
    {
      var result = await _getAllProjectsHandler.Handle(new GetAllProjectsQuery(), CancellationToken);
      Projects.Clear();
      foreach (var p in result)
        Projects.Add(p);
    }
    catch (Exception ex)
    {
      ErrorMessage = ex.Message;
    }
    finally
    {
      IsBusy = false;
    }
  }

  [RelayCommand]
  private async Task AddProjectAsync()
  {
    if (string.IsNullOrWhiteSpace(NewProjectName))
    {
      ErrorMessage = "El nombre del proyecto no puede estar vacío.";
      return;
    }

    IsBusy = true;
    ErrorMessage = null;
    SuccessMessage = null;
    try
    {
      var command = new CreateProjectCommand(new ProjectName(NewProjectName), NewProjectDescription);
      var project = await _createProjectHandler.Handle(command, CancellationToken);

      Projects.Add(new ProjectDto(project.ProjectId, project.Name.Value, project.Description, null, []));

      NewProjectName = string.Empty;
      NewProjectDescription = null;
      SuccessMessage = "Proyecto creado correctamente.";
    }
    catch (Exception ex)
    {
      ErrorMessage = ex.Message;
    }
    finally
    {
      IsBusy = false;
    }
  }
}

