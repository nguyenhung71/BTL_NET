using ClinicApp.ViewModels;

namespace ClinicApp.Pages;

public partial class PatientDetailPage : ContentPage
{
    public PatientDetailPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is PatientDetailViewModel vm && vm.Patient == null)
        {
            await vm.LoadAsync(0);
        }
    }
}
