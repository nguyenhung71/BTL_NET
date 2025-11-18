using ClinicApp.ViewModels;

namespace ClinicApp.Pages;

public partial class PatientsPage : ContentPage
{
    public PatientsPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is PatientListViewModel vm)
        {
            await vm.LoadCommand.ExecuteAsync(null);
        }
    }
}
