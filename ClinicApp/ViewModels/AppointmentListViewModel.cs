using ClinicApp.Models;
using ClinicApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace ClinicApp.ViewModels;

public partial class AppointmentListViewModel : BaseViewModel
{
    private readonly AppointmentService _appointmentService;

    public AppointmentListViewModel(AppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
        Title = "Lịch khám";
    }

    public ObservableCollection<Appointment> Appointments { get; } = new();

    [ObservableProperty]
    private string keyword = string.Empty;

    [ObservableProperty]
    private string phone = string.Empty;

    [ObservableProperty]
    private string address = string.Empty;

    [ObservableProperty]
    private DateTime? date;

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsBusy = true;
        Appointments.Clear();
        var items = await _appointmentService.GetAppointmentsAsync(Keyword, Phone, Address, Date);
        foreach (var item in items)
        {
            Appointments.Add(item);
        }
        IsBusy = false;
    }

    [RelayCommand]
    private async Task SaveAsync(Appointment appointment)
    {
        await _appointmentService.SaveAsync(appointment);
        await LoadAsync();
    }

    [RelayCommand]
    private async Task DeleteAsync(Appointment appointment)
    {
        await _appointmentService.DeleteAsync(appointment);
        Appointments.Remove(appointment);
    }
}
