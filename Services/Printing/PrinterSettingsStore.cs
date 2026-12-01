using System.Text.Json;
using Hotel.Options;
using Microsoft.Extensions.Options;

namespace Hotel.Services.Printing;

/// <summary>
/// Lưu/đọc cấu hình máy in trong file <c>printer-settings.json</c> ở thư mục gốc ứng dụng.
/// Giá trị mặc định lấy từ section <c>Printer</c> trong appsettings.json.
/// </summary>
public sealed class PrinterSettingsStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly object _sync = new();
    private readonly ILogger<PrinterSettingsStore> _logger;
    private readonly string _filePath;
    private PrinterSettings _current;

    public PrinterSettingsStore(
        IHostEnvironment environment,
        IConfiguration configuration,
        IOptions<PrinterSettings> defaults,
        ILogger<PrinterSettingsStore> logger)
    {
        _logger = logger;
        _filePath = Path.Combine(environment.ContentRootPath, "printer-settings.json");

        _current = configuration.GetSection(PrinterSettings.SectionName).Get<PrinterSettings>()
                   ?? defaults.Value
                   ?? new PrinterSettings();

        try
        {
            if (File.Exists(_filePath))
            {
                var json = File.ReadAllText(_filePath);
                var saved = JsonSerializer.Deserialize<PrinterSettings>(json, JsonOptions);
                if (saved is not null)
                {
                    _current = saved;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Không đọc được cấu hình máy in tại {Path}. Dùng cấu hình mặc định.", _filePath);
        }
    }

    public string FilePath => _filePath;

    public PrinterSettings Current
    {
        get
        {
            lock (_sync)
            {
                return _current.Clone();
            }
        }
    }

    public void Save(PrinterSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var normalized = settings.Clone();
        normalized.PaperWidthMm = normalized.ResolvedPaperWidthMm;
        normalized.Copies = normalized.ResolvedCopies;
        normalized.FeedLines = normalized.ResolvedFeedLines;
        normalized.PrinterName = (normalized.PrinterName ?? string.Empty).Trim();

        lock (_sync)
        {
            var json = JsonSerializer.Serialize(normalized, JsonOptions);
            File.WriteAllText(_filePath, json);
            _current = normalized;
        }

        _logger.LogInformation("Đã lưu cấu hình máy in: {Printer} ({Paper}mm, {Copies} liên).",
            normalized.PrinterName, normalized.PaperWidthMm, normalized.Copies);
    }
}
