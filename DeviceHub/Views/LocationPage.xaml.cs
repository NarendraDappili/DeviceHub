using DeviceHub.ViewModels;

namespace DeviceHub.Views;

public partial class LocationPage : ContentPage
{
    private readonly LocationViewModel _viewModel;

    public LocationPage(LocationViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnDisappearing()
    {
        if (_viewModel.IsTracking)
        {
            await _viewModel.StopTrackingCommand.ExecuteAsync(null);
        }

        base.OnDisappearing();
    }
}
