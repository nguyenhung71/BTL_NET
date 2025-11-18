using ClinicApp.Models;
using ClinicApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ClinicApp.ViewModels;

public partial class RegisterViewModel : BaseViewModel
{
    private readonly AuthService _authService;

    public RegisterViewModel(AuthService authService)
    {
        _authService = authService;
        Title = "Đăng ký";
    }

    [ObservableProperty]
    private string fullName = string.Empty;

    [ObservableProperty]
    private string phone = string.Empty;

    [ObservableProperty]
    private string address = string.Empty;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string username = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string confirmPassword = string.Empty;

    [ObservableProperty]
    private string message = string.Empty;

    [RelayCommand]
    private async Task RegisterAsync()
    {
        if (Password != ConfirmPassword)
        {
            Message = "Mật khẩu không khớp";
            return;
        }

        var account = new UserAccount
        {
            Username = Username,
            FullName = FullName,
            Phone = Phone,
            Address = Address,
            Email = Email
        };

        var success = await _authService.RegisterAsync(account, Password);
        Message = success ? "Đăng ký thành công" : "Tên đăng nhập hoặc email đã tồn tại";
    }
}
