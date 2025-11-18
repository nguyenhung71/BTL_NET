using CommunityToolkit.Mvvm.ComponentModel;

namespace ClinicApp.ViewModels;

public partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string? title;
}
