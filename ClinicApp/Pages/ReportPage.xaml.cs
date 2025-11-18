using ClinicApp.ViewModels;

namespace ClinicApp.Pages;

public partial class ReportPage : ContentPage
{
    public ReportPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ReportViewModel vm)
        {
            await vm.LoadCommand.ExecuteAsync(null);
        }
    }
}
