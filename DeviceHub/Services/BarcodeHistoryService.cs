using System.Text.Json;
using DeviceHub.Models;
using Microsoft.Maui.Storage;

namespace DeviceHub.Services;

public sealed class BarcodeHistoryService : IBarcodeHistoryService
{
    private readonly string _path = Path.Combine(FileSystem.AppDataDirectory, "barcode-history.json");
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true
    };

    public async Task<List<BarcodeScanResultModel>> LoadAsync()
    {
        await _gate.WaitAsync();
        try
        {
            if (!File.Exists(_path))
            {
                return new List<BarcodeScanResultModel>();
            }

            await using var stream = File.OpenRead(_path);
            List<BarcodeScanResultModel>? results =
                await JsonSerializer.DeserializeAsync<List<BarcodeScanResultModel>>(stream, _options);
            return results ?? throw new InvalidDataException("The barcode history file does not contain a result list.");
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task SaveAsync(IEnumerable<BarcodeScanResultModel> results)
    {
        List<BarcodeScanResultModel> snapshot = results.ToList();
        await _gate.WaitAsync();
        try
        {
            string? directory = Path.GetDirectoryName(_path);
            if (directory is null)
            {
                throw new InvalidOperationException("Could not determine the barcode history directory.");
            }

            Directory.CreateDirectory(directory);
            string temporaryPath = $"{_path}.tmp";
            try
            {
                await using (var stream = File.Create(temporaryPath))
                {
                    await JsonSerializer.SerializeAsync(stream, snapshot, _options);
                }

                File.Move(temporaryPath, _path, overwrite: true);
            }
            finally
            {
                if (File.Exists(temporaryPath))
                {
                    File.Delete(temporaryPath);
                }
            }
        }
        finally
        {
            _gate.Release();
        }
    }
}
