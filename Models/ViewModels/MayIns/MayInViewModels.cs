using Hotel.Options;

namespace Hotel.Models.ViewModels.MayIns;

public class MayInViewModel
{
    public PrinterSettings Settings { get; set; } = new();

    public IReadOnlyList<MayInPrinterViewModel> Printers { get; set; } = [];

    public string? SelectedPrinterName { get; set; }

    public MayInPrinterViewModel? SelectedPrinter { get; set; }

    public string? CanhBao { get; set; }

    public bool CoMayIn { get; set; }

    public string? SettingsFile { get; set; }

    /// <summary>Dùng để chống cache ảnh xem trước.</summary>
    public string PreviewVersion { get; set; } = DateTime.Now.Ticks.ToString();
}

public class MayInPrinterViewModel
{
    public string Name { get; set; } = string.Empty;

    public string PortName { get; set; } = string.Empty;

    public string DriverName { get; set; } = string.Empty;

    public bool IsDefault { get; set; }

    public bool IsReady { get; set; }

    public bool IsThermal { get; set; }

    public string StatusText { get; set; } = string.Empty;
}
