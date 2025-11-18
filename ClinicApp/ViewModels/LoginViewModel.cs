using ClinicApp.Models;
using ClinicApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ClinicApp.ViewModels;

public partial class LoginViewModel : BaseViewModel
{
    private readonly AuthService _authService;

    public LoginViewModel(AuthService authService)
    {
        _authService = authService;
        Title = "Đăng nhập";
    }

    [ObservableProperty]
    private string username = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private bool rememberPassword;

    [ObservableProperty]
    private string message = string.Empty;

    [RelayCommand]
    private async Task LoginAsync()
    {
        IsBusy = true;
        var result = await _authService.LoginAsync(Username, Password, RememberPassword);
        Message = result == null ? "Sai thông tin đăng nhập" : $"Chào mừng {result.FullName}";
        IsBusy = false;
    }

    [RelayCommand]
    private void Logout()
    {
        _authService.Logout();
        Message = "Đã đăng xuất";
    }
}
