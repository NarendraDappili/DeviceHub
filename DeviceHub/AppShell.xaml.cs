using DeviceHub.Views;

namespace DeviceHub;

public partial class AppShell : Shell
{
    public AppShell(HomePage homePage, UsersPage usersPage)
    {
        InitializeComponent();

        var homeContent = new ShellContent
        {
            Title = "Home",
            Route = "home",
            Content = homePage
        };
        var homeSection = new ShellSection
        {
            Title = "Home"
        };
        homeSection.Items.Add(homeContent);

        var homeFlyout = new FlyoutItem
        {
            Title = "DeviceHub",
            Route = "devicehub"
        };
        homeFlyout.Items.Add(homeSection);
        Items.Add(homeFlyout);

        var usersContent = new ShellContent
        {
            Title = "Users",
            Route = "users",
            Content = usersPage
        };
        var usersSection = new ShellSection
        {
            Title = "API User Management"
        };
        usersSection.Items.Add(usersContent);
        var usersFlyout = new FlyoutItem
        {
            Title = "API User Management",
            Route = "api-users"
        };
        usersFlyout.Items.Add(usersSection);
        Items.Add(usersFlyout);

        Routing.RegisterRoute(nameof(BindingDemoPage), typeof(BindingDemoPage));
        Routing.RegisterRoute(nameof(CameraPage), typeof(CameraPage));
        Routing.RegisterRoute(nameof(LocationPage), typeof(LocationPage));
        Routing.RegisterRoute(nameof(BarcodeScannerPage), typeof(BarcodeScannerPage));
    }
}
