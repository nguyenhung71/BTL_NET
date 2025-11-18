using ClinicApp.Models;
using ClinicApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace ClinicApp.ViewModels;

public partial class PatientListViewModel : BaseViewModel
{
    private readonly PatientService _patientService;

    public PatientListViewModel(PatientService patientService)
    {
        _patientService = patientService;
        Title = "Bệnh nhân";
    }

    public ObservableCollection<Patient> Patients { get; } = new();

    [ObservableProperty]
    private string keyword = string.Empty;

    [ObservableProperty]
    private string phone = string.Empty;

    [ObservableProperty]
    private string address = string.Empty;

    [ObservableProperty]
    private Patient? selectedPatient;

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsBusy = true;
        Patients.Clear();
        var items = await _patientService.GetPatientsAsync(Keyword, Phone, Address);
        foreach (var item in items)
        {
            Patients.Add(item);
        }
        IsBusy = false;
    }

    [RelayCommand]
    private async Task SaveAsync(Patient patient)
    {
        await _patientService.SaveAsync(patient);
        await LoadAsync();
    }

    [RelayCommand]
    private async Task DeleteAsync(Patient patient)
    {
        await _patientService.DeleteAsync(patient);
        Patients.Remove(patient);
    }
}
