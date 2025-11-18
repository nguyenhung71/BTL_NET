using ClinicApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ClinicApp.ViewModels;

public partial class ReportViewModel : BaseViewModel
{
    private readonly ReportService _reportService;

    public ReportViewModel(ReportService reportService)
    {
        _reportService = reportService;
        Title = "Báo cáo";
    }

    [ObservableProperty]
    private int doctorCount;

    [ObservableProperty]
    private int patientCount;

    [ObservableProperty]
    private decimal revenue;

    [RelayCommand]
    private async Task LoadAsync()
    {
        var (doctor, patient, income) = await _reportService.GetDashboardAsync();
        DoctorCount = doctor;
        PatientCount = patient;
        Revenue = income;
    }
}
