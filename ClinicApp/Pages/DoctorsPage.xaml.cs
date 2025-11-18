using ClinicApp.ViewModels;

namespace ClinicApp.Pages;

public partial class DoctorsPage : ContentPage
{
    public DoctorsPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is DoctorListViewModel vm)
        {
            await vm.LoadCommand.ExecuteAsync(null);
        }
    }
}
