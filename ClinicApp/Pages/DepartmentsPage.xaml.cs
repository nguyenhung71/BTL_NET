using ClinicApp.ViewModels;

namespace ClinicApp.Pages;

public partial class DepartmentsPage : ContentPage
{
    public DepartmentsPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is DepartmentListViewModel vm)
        {
            await vm.LoadCommand.ExecuteAsync(null);
        }
    }
}
