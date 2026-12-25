using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DeviceHub.Models;
using DeviceHub.Services;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Storage;
using SkiaSharp;
using ZXing;
using ZXing.Common;

namespace DeviceHub.ViewModels;

public partial class BarcodeScannerViewModel : ObservableObject
{
    private readonly IBarcodeHistoryService _historyService;
    private readonly HashSet<string> _seenKeys = new(StringComparer.Ordinal);
    private bool _historyLoaded;

    public BarcodeScannerViewModel(IBarcodeHistoryService historyService)
    {
        _historyService = historyService;
        StatusMessage = "Tap Start Scanner or select a barcode image.";
        LatestValue = "No code scanned yet.";
        SelectedImageName = "No image selected.";
#if WINDOWS
        StatusMessage = "Live scanning is unavailable on Windows. Select an image to scan a barcode.";
#endif
    }

    public ObservableCollection<BarcodeScanResultModel> Results { get; } = new();

#if WINDOWS
    public bool IsLiveCameraSupported => false;
#else
    public bool IsLiveCameraSupported => true;
#endif

    public bool IsLiveCameraUnsupported => !IsLiveCameraSupported;

    [ObservableProperty]
    public partial bool IsScanning { get; set; }

    [ObservableProperty]
    public partial bool IsTorchOn { get; set; }

    [ObservableProperty]
    public partial bool HasCameraPermission { get; set; }

    [ObservableProperty]
    public partial bool IsProcessingImage { get; set; }

    [ObservableProperty]
    public partial bool HasSelectedImage { get; set; }

    [ObservableProperty]
    public partial string StatusMessage { get; set; }

    [ObservableProperty]
    public partial string LatestValue { get; set; }

    [ObservableProperty]
    public partial string SelectedImageName { get; set; }

    [ObservableProperty]
    public partial ImageSource? SelectedImagePreview { get; set; }

    public event EventHandler? FlipCameraRequested;

    [RelayCommand]
    private async Task StartScanningAsync()
    {
        if (!IsLiveCameraSupported)
        {
            ReportUnsupported();
            return;
        }

        try
        {
            PermissionStatus status = await Permissions.CheckStatusAsync<Permissions.Camera>();
            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.Camera>();
            }

            HasCameraPermission = status == PermissionStatus.Granted;
            if (!HasCameraPermission)
            {
                IsScanning = false;
                StatusMessage = "Camera permission was not granted. Enable it in device settings to scan.";
                return;
            }

            IsScanning = true;
            StatusMessage = "Scanner is active. Point the camera at a code.";
        }
        catch (PermissionException)
        {
            HasCameraPermission = false;
            IsScanning = false;
            StatusMessage = "Camera permission is unavailable. Check this device's camera settings.";
        }
        catch (Exception ex)
        {
            IsScanning = false;
            StatusMessage = $"Could not start camera permission flow: {ex.Message}";
        }
    }

    [RelayCommand]
    private void StopScanning()
    {
        IsScanning = false;
        IsTorchOn = false;
        StatusMessage = "Scanner stopped.";
    }

    [RelayCommand]
    private void ToggleTorch()
    {
        IsTorchOn = !IsTorchOn;
    }

    [RelayCommand]
    private void FlipCamera()
    {
        FlipCameraRequested?.Invoke(this, EventArgs.Empty);
    }

    public async Task LoadHistoryAsync()
    {
        if (_historyLoaded)
        {
            return;
        }

        try
        {
            List<BarcodeScanResultModel> history = await _historyService.LoadAsync();
            Results.Clear();
            _seenKeys.Clear();
            foreach (BarcodeScanResultModel result in history)
            {
                Results.Add(result);
                _seenKeys.Add($"{result.Format}|{result.Value}");
            }

            if (Results.Count > 0)
            {
                LatestValue = Results[0].Value;
            }

            StatusMessage = $"Loaded {Results.Count} saved scan results.";
            _historyLoaded = true;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Could not load scan history: {ex.Message}";
        }
    }

    public async Task AddDetectedResultsAsync(IEnumerable<BarcodeScanResultModel> detectedResults)
    {
        if (!IsScanning)
        {
            return;
        }

        bool changed = false;
        foreach (BarcodeScanResultModel result in detectedResults)
        {
            if (string.IsNullOrWhiteSpace(result.Value))
            {
                continue;
            }

            result.Source = "Camera";
            string key = $"{result.Format}|{result.Value}";
            if (!_seenKeys.Add(key))
            {
                continue;
            }

            Results.Insert(0, result);
            LatestValue = result.Value;
            changed = true;
        }

        if (changed)
        {
            StatusMessage = await SaveHistoryAsync()
                ? "Camera scan result saved."
                : StatusMessage;
        }
    }

    [RelayCommand]
    private async Task PickAndScanImageAsync()
    {
        try
        {
            StopScanning();
            FileResult? file = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select a barcode or QR code image",
                FileTypes = FilePickerFileType.Images
            });

            if (file is null)
            {
                StatusMessage = "Image selection cancelled.";
                return;
            }

            IsProcessingImage = true;
            SelectedImageName = file.FileName;
            SelectedImagePreview = null;
            HasSelectedImage = false;
            await using Stream input = await file.OpenReadAsync();
            using SKBitmap? bitmap = SKBitmap.Decode(input);
            if (bitmap is null)
            {
                StatusMessage = "Unable to read this image format. Try a PNG or JPEG image.";
                return;
            }

            var normalizedInfo = new SKImageInfo(
                bitmap.Width,
                bitmap.Height,
                SKColorType.Bgra8888,
                SKAlphaType.Premul);
            using var normalizedBitmap = new SKBitmap(normalizedInfo);
            using (var canvas = new SKCanvas(normalizedBitmap))
            {
                canvas.Clear(SKColors.Transparent);
                canvas.DrawBitmap(bitmap, 0, 0);
            }

            using SKImage skImage = SKImage.FromBitmap(normalizedBitmap);
            using SKData? pngData = skImage.Encode(SKEncodedImageFormat.Png, 100);
            if (pngData is null)
            {
                StatusMessage = "Could not convert image to PNG.";
                return;
            }

            string savedPath = Path.Combine(
                FileSystem.AppDataDirectory,
                $"barcode_image_{Guid.NewGuid():N}.png");
            await File.WriteAllBytesAsync(savedPath, pngData.ToArray());
            SelectedImagePreview = ImageSource.FromFile(savedPath);
            HasSelectedImage = true;

            byte[] rgbPixels = GetRgbPixels(normalizedBitmap);
            var reader = new BarcodeReaderGeneric
            {
                AutoRotate = true,
                Options = new DecodingOptions
                {
                    TryHarder = true
                }
            };
            var decoded = reader.DecodeMultiple(
                rgbPixels,
                normalizedBitmap.Width,
                normalizedBitmap.Height,
                RGBLuminanceSource.BitmapFormat.RGB24);
            if (decoded is null || decoded.Length == 0)
            {
                StatusMessage = "No barcode or QR code was detected in this image.";
                return;
            }

            int added = 0;
            foreach (ZXing.Result item in decoded)
            {
                if (string.IsNullOrWhiteSpace(item.Text))
                {
                    continue;
                }

                var result = new BarcodeScanResultModel
                {
                    Value = item.Text,
                    Format = item.BarcodeFormat.ToString(),
                    ScannedAt = DateTime.Now,
                    Source = "Image",
                    FileName = file.FileName
                };
                if (!_seenKeys.Add($"{result.Format}|{result.Value}"))
                {
                    continue;
                }

                Results.Insert(0, result);
                LatestValue = result.Value;
                added++;
            }

            if (added > 0)
            {
                StatusMessage = await SaveHistoryAsync()
                    ? $"Decoded and saved {added} new result(s)."
                    : StatusMessage;
            }
            else
            {
                StatusMessage = "No new results. These codes may already exist in history.";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Image scanning failed: {ex.Message}";
        }
        finally
        {
            IsProcessingImage = false;
        }
    }

    private static byte[] GetRgbPixels(SKBitmap bitmap)
    {
        byte[] rgbPixels = new byte[checked(bitmap.Width * bitmap.Height * 3)];
        int offset = 0;

        for (int y = 0; y < bitmap.Height; y++)
        {
            for (int x = 0; x < bitmap.Width; x++)
            {
                SKColor pixel = bitmap.GetPixel(x, y);
                rgbPixels[offset++] = pixel.Red;
                rgbPixels[offset++] = pixel.Green;
                rgbPixels[offset++] = pixel.Blue;
            }
        }

        return rgbPixels;
    }

    private async Task<bool> SaveHistoryAsync()
    {
        try
        {
            await _historyService.SaveAsync(Results);
            return true;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Scan completed, but saving history failed: {ex.Message}";
            return false;
        }
    }

    [RelayCommand]
    private async Task ClearResultsAsync()
    {
        Results.Clear();
        _seenKeys.Clear();
        LatestValue = "No code scanned yet.";
        bool saved = await SaveHistoryAsync();
        if (saved)
        {
            StatusMessage = IsScanning
                ? "History cleared. Scanner is still active."
                : "Saved scan history cleared.";
        }
    }

    public void ReportUnsupported()
    {
        IsScanning = false;
        HasCameraPermission = false;
        StatusMessage = "Live barcode scanning is not supported on this platform or camera is unavailable. You can still scan an image.";
    }
}
