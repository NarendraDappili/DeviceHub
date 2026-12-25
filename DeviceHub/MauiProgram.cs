using DeviceHub.Repositories;
using DeviceHub.Services;
using DeviceHub.ViewModels;
using DeviceHub.Views;
using Microsoft.Extensions.Logging;
using ZXing.Net.Maui.Controls;

namespace DeviceHub;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseBarcodeReader()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton(new HttpClient
        {
            BaseAddress = new Uri("https://jsonplaceholder.typicode.com/")
        });
        builder.Services.AddSingleton<IUsersApiService, UsersApiService>();
        builder.Services.AddSingleton<IUsersRepository, UsersRepository>();

        builder.Services.AddSingleton<AppShell>();
        builder.Services.AddTransient<UsersPage>();
        builder.Services.AddTransient<UserFormPage>();
        builder.Services.AddTransient<HomePage>();
        builder.Services.AddTransient<BindingDemoPage>();
        builder.Services.AddTransient<CameraPage>();
        builder.Services.AddTransient<LocationPage>();
        builder.Services.AddTransient<BarcodeScannerPage>();
        builder.Services.AddTransient<HomeViewModel>();
        builder.Services.AddTransient<BindingDemoViewModel>();
        builder.Services.AddTransient<CameraViewModel>();
        builder.Services.AddTransient<LocationViewModel>();
        builder.Services.AddTransient<BarcodeScannerViewModel>();
        builder.Services.AddTransient<UsersViewModel>();
        builder.Services.AddTransient<UserFormViewModel>();
        builder.Services.AddSingleton<IAppNavigationService, AppNavigationService>();
        builder.Services.AddSingleton<ICameraService, CameraService>();
        builder.Services.AddSingleton<ILocationService, LocationService>();
        builder.Services.AddSingleton<IBarcodeHistoryService, BarcodeHistoryService>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
