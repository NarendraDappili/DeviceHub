using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DeviceHub.Services;

namespace DeviceHub.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    private readonly IAppNavigationService _navigationService;

    public HomeViewModel(IAppNavigationService navigationService)
    {
        _navigationService = navigationService;
    }

    [ObservableProperty]
    private string pageTitle = "DeviceHub";

    [ObservableProperty]
    private string description = "Learn device integration using .NET MAUI and MVVM.";

    [RelayCommand]
    private async Task OpenBindingDemoAsync()
    {
        await _navigationService.NavigateToAsync("BindingDemoPage");
    }

    [RelayCommand]
    private async Task OpenCameraAsync()
    {
        await _navigationService.NavigateToAsync("CameraPage");
    }

    [RelayCommand]
    private async Task OpenLocationAsync()
    {
        await _navigationService.NavigateToAsync("LocationPage");
    }

public bool IsBarcodeScannerAvailable => true;

[RelayCommand]
private async Task OpenBarcodeScannerAsync()
    {
        await _navigationService.NavigateToAsync("BarcodeScannerPage");
    }
}
