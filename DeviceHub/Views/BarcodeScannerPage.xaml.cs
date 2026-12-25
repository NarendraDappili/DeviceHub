using DeviceHub.Models;
using DeviceHub.ViewModels;
using Microsoft.Maui.ApplicationModel;
using ZXing.Net.Maui;

namespace DeviceHub.Views;

public partial class BarcodeScannerPage : ContentPage
{
    private readonly BarcodeScannerViewModel _viewModel;

    public BarcodeScannerPage(BarcodeScannerViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
#if !WINDOWS
        CameraView.Options = new BarcodeReaderOptions
        {
            Formats = BarcodeFormats.All,
            AutoRotate = true,
            Multiple = false,
            TryHarder = true,
            DelayBetweenAnalyzingFrames = 150,
            InitialDelayBeforeAnalyzingFrames = 300,
            DelayBetweenContinuousScans = 1000
        };
#endif
    }

    private void OnBarcodesDetected(object? sender, BarcodeDetectionEventArgs e)
    {
        List<BarcodeScanResultModel> mappedResults = e.Results
            .Where(result => !string.IsNullOrWhiteSpace(result.Value))
            .Select(result => new BarcodeScanResultModel
            {
                Value = result.Value,
                Format = result.Format.ToString(),
                ScannedAt = DateTime.Now,
                Source = "Camera"
            })
            .ToList();

        MainThread.BeginInvokeOnMainThread(async () =>
            await _viewModel.AddDetectedResultsAsync(mappedResults));
    }

    private void OnFlipCameraRequested(object? sender, EventArgs e)
    {
#if !WINDOWS
        CameraView.CameraLocation = CameraView.CameraLocation == CameraLocation.Rear
            ? CameraLocation.Front
            : CameraLocation.Rear;
#endif
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.FlipCameraRequested -= OnFlipCameraRequested;
        _viewModel.FlipCameraRequested += OnFlipCameraRequested;
        await _viewModel.LoadHistoryAsync();
    }

    protected override void OnDisappearing()
    {
        _viewModel.StopScanningCommand.Execute(null);
        _viewModel.FlipCameraRequested -= OnFlipCameraRequested;
        base.OnDisappearing();
    }
}
