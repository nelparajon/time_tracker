using CommunityToolkit.Mvvm.ComponentModel;

namespace TimeTracker.UI.ViewModels;

public abstract class ViewModelBase : ObservableObject
{

  private bool _isBusy;
  private string? _errorMessage;
  private string? _successMessage;
  private readonly CancellationTokenSource _cancellationTokenSource = new();
  private string Title { get; set; } = string.Empty;

  public bool IsBusy
  {
    get => _isBusy;
    set => SetProperty(ref _isBusy, value);
  }

  public string? ErrorMessage
  {
    get => _errorMessage;
    set => SetProperty(ref _errorMessage, value);
  }

  public string? SuccessMessage
  {
    get => _successMessage;
    set => SetProperty(ref _successMessage, value);
  }

  public CancellationToken CancellationToken => _cancellationTokenSource?.Token ?? CancellationToken.None;


}
