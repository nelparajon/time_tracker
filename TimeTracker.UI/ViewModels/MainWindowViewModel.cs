using TimeTracker.Core;
using System.Collections.ObjectModel;
using TimeTracker.Core.Projects;

namespace TimeTracker.UI.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public ObservableCollection<Project> Projects { get; } = new ObservableCollection<Project>();

  public MainWindowViewModel()
  {
    
  }

}
