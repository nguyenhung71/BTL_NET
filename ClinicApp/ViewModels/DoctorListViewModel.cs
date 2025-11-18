using ClinicApp.Models;
using ClinicApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace ClinicApp.ViewModels;

public partial class DoctorListViewModel : BaseViewModel
{
    private readonly DoctorService _doctorService;

    public DoctorListViewModel(DoctorService doctorService)
    {
        _doctorService = doctorService;
        Title = "Bác sĩ";
    }

    public ObservableCollection<Doctor> Doctors { get; } = new();

    [ObservableProperty]
    private string keyword = string.Empty;

    [ObservableProperty]
    private string phone = string.Empty;

    [ObservableProperty]
    private string address = string.Empty;

    [ObservableProperty]
    private string status = string.Empty;

    [ObservableProperty]
    private string academicRank = string.Empty;

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsBusy = true;
        Doctors.Clear();
        var items = await _doctorService.GetDoctorsAsync(Keyword, Phone, Address, Status, AcademicRank);
        foreach (var item in items)
        {
            Doctors.Add(item);
        }
        IsBusy = false;
    }

    [RelayCommand]
    private async Task SaveAsync(Doctor doctor)
    {
        await _doctorService.SaveAsync(doctor);
        await LoadAsync();
    }

    [RelayCommand]
    private async Task DeleteAsync(Doctor doctor)
    {
        await _doctorService.DeleteAsync(doctor);
        Doctors.Remove(doctor);
    }
}
