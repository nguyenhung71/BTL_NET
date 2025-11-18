using ClinicApp.Models;
using ClinicApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace ClinicApp.ViewModels;

public partial class DepartmentListViewModel : BaseViewModel
{
    private readonly DepartmentService _departmentService;

    public DepartmentListViewModel(DepartmentService departmentService)
    {
        _departmentService = departmentService;
        Title = "Chuyên khoa";
    }

    public ObservableCollection<Department> Departments { get; } = new();

    [ObservableProperty]
    private string keyword = string.Empty;

    [ObservableProperty]
    private string address = string.Empty;

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsBusy = true;
        Departments.Clear();
        var items = await _departmentService.GetDepartmentsAsync(Keyword, Address);
        foreach (var item in items)
        {
            Departments.Add(item);
        }
        IsBusy = false;
    }

    [RelayCommand]
    private async Task SaveAsync(Department department)
    {
        await _departmentService.SaveAsync(department);
        await LoadAsync();
    }

    [RelayCommand]
    private async Task DeleteAsync(Department department)
    {
        await _departmentService.DeleteAsync(department);
        Departments.Remove(department);
    }
}
