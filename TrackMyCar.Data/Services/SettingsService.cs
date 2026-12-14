using System.Text.Json;
using TrackMyCar.Core.Interfaces;
using TrackMyCar.Core.Models;

namespace TrackMyCar.Data.Services;

public class SettingsService : ISettingsService
{
    private static readonly JsonSerializerOptions SerializerOptions =
        new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

    private readonly string _settingsFilePath;

    public SettingsService(string settingsFilePath)
    {
        _settingsFilePath = settingsFilePath;
    }

    public async Task<AppSettings> LoadAsync()
    {
        if (!File.Exists(_settingsFilePath))
        {
            return new AppSettings();
        }

        try
        {
            await using FileStream stream =
                File.OpenRead(_settingsFilePath);

            AppSettings? settings =
                await JsonSerializer.DeserializeAsync<AppSettings>(
                    stream,
                    SerializerOptions);

            return settings ?? new AppSettings();
        }
        catch (
            Exception exception)
            when (exception is JsonException
                  or IOException
                  or UnauthorizedAccessException)
        {
            return new AppSettings();
        }
    }

    public async Task SaveAsync(AppSettings settings)
    {
        string? directoryPath =
            Path.GetDirectoryName(_settingsFilePath);

        if (!string.IsNullOrWhiteSpace(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        await using FileStream stream =
            File.Create(_settingsFilePath);

        await JsonSerializer.SerializeAsync(
            stream,
            settings,
            SerializerOptions);
    }
}