using ClinicApp.Models;
using ClinicApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ClinicApp.ViewModels;

public partial class PatientDetailViewModel : BaseViewModel
{
    private readonly PatientService _patientService;

    public PatientDetailViewModel(PatientService patientService)
    {
        _patientService = patientService;
    }

    [ObservableProperty]
    private Patient? patient;

    public async Task LoadAsync(int id)
    {
        Patient = await _patientService.GetAsync(id) ?? new Patient();
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (Patient == null)
        {
            return;
        }

        await _patientService.SaveAsync(Patient);
    }
}
