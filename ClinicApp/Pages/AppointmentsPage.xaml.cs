using ClinicApp.ViewModels;

namespace ClinicApp.Pages;

public partial class AppointmentsPage : ContentPage
{
    public AppointmentsPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is AppointmentListViewModel vm)
        {
            await vm.LoadCommand.ExecuteAsync(null);
        }
    }
}
