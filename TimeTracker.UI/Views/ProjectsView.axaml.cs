using Avalonia;
using Avalonia.Controls;
using TimeTracker.UI.ViewModels;

namespace TimeTracker.UI.Views;

public partial class ProjectsView : UserControl
{
    public ProjectsView()
    {
        InitializeComponent();
        AttachedToVisualTree += OnAttachedToVisualTree;
    }

    private void OnAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (DataContext is ProjectsViewModel vm)
            vm.LoadProjectsCommand.Execute(null);
    }
}
