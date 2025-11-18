using ClinicApp.Pages;
using ClinicApp.Services;
using ClinicApp.ViewModels;
using CommunityToolkit.Mvvm.DependencyInjection;

namespace ClinicApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<DatabaseService>();
        builder.Services.AddSingleton<AuthService>();
        builder.Services.AddSingleton<PatientService>();
        builder.Services.AddSingleton<DoctorService>();
        builder.Services.AddSingleton<AppointmentService>();
        builder.Services.AddSingleton<DepartmentService>();
        builder.Services.AddSingleton<ReportService>();

        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<RegisterViewModel>();
        builder.Services.AddTransient<PatientListViewModel>();
        builder.Services.AddTransient<PatientDetailViewModel>();
        builder.Services.AddTransient<DoctorListViewModel>();
        builder.Services.AddTransient<AppointmentListViewModel>();
        builder.Services.AddTransient<DepartmentListViewModel>();
        builder.Services.AddTransient<ReportViewModel>();

        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<RegisterPage>();
        builder.Services.AddTransient<PatientsPage>();
        builder.Services.AddTransient<PatientDetailPage>();
        builder.Services.AddTransient<DoctorsPage>();
        builder.Services.AddTransient<AppointmentsPage>();
        builder.Services.AddTransient<DepartmentsPage>();
        builder.Services.AddTransient<ReportPage>();

        return builder.Build();
    }
}
