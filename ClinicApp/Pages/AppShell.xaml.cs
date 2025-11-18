namespace ClinicApp.Pages;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(PatientDetailPage), typeof(PatientDetailPage));
    }
}
