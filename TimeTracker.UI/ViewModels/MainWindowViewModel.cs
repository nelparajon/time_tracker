namespace TimeTracker.UI.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
  public ProjectsViewModel ProjectsViewModel { get; }

  public MainWindowViewModel(ProjectsViewModel projectsViewModel)
  {
    ProjectsViewModel = projectsViewModel;
  }
}

