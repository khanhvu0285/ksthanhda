using System.ComponentModel;
using Hotel.Common;
using Hotel.Models.Printing;
using Hotel.Models.ViewModels.HoaDonTaiChinhs;
using Hotel.Models.ViewModels.MayIns;
using Hotel.Models.ViewModels.PhieuTinhTiens;
using Hotel.Options;
using Hotel.Services.Printing;

namespace Hotel.Services;

public sealed class PrinterService : IPrinterService
{
    private readonly IHoaDonTaiChinhService _hoaDonService;
    private readonly IPhieuTinhTienService _phieuTinhTienService;
    private readonly PrinterSettingsStore _settingsStore;
    private readonly ReceiptRasterRenderer _renderer;
    private readonly IPrintTemplateService _templates;
    private readonly ILogger<PrinterService> _logger;

    public PrinterService(
        IHoaDonTaiChinhService hoaDonService,
        IPhieuTinhTienService phieuTinhTienService,
        PrinterSettingsStore settingsStore,
        ReceiptRasterRenderer renderer,
        IPrintTemplateService templates,
        ILogger<PrinterService> logger)
    {
        _hoaDonService = hoaDonService;
        _phieuTinhTienService = phieuTinhTienService;
        _settingsStore = settingsStore;
        _renderer = renderer;
        _templates = templates;
        _logger = logger;
    }

    public MayInViewModel GetWorkspace()
    {
        var settings = _settingsStore.Current;
        var printers = WindowsSpooler.ListPrinters();

        var models = printers.Select(p => new MayInPrinterViewModel
        {
            Name = p.Name,
            PortName = p.PortName,
            DriverName = p.DriverName,
            IsDefault = p.IsDefault,
            IsReady = p.IsReady,
            IsThermal = LooksLikeThermal(p),
            StatusText = p.StatusText
        }).ToList();

        var selected = ResolvePrinterOrNull(settings, models);
        var warning = BuildWorkspaceWarning(models, selected);

        return new MayInViewModel
        {
            Settings = settings,
            Printers = models,
            SelectedPrinterName = selected?.Name,
            SelectedPrinter = selected,
            CoMayIn = models.Count > 0,
            CanhBao = warning,
            SettingsFile = _settingsStore.FilePath,
            PreviewVersion = DateTime.Now.Ticks.ToString()
        };
    }

    public Result SaveSettings(PrinterSettings settings)
    {
        if (settings is null)
        {
            return Result.Fail(400, "Dữ liệu cấu hình máy in không hợp lệ.");
        }

        if (settings.PaperWidthMm is not (58 or 80))
        {
            return Result.Fail(400, "Khổ giấy chỉ hỗ trợ 58mm hoặc 80mm.");
        }

        if (!string.IsNullOrWhiteSpace(settings.PrinterName))
        {
            var exists = WindowsSpooler.ListPrinters()
                .Any(p => string.Equals(p.Name, settings.PrinterName.Trim(), StringComparison.OrdinalIgnoreCase));
            if (!exists)
            {
                return Result.Fail(400, $"Không tìm thấy máy in “{settings.PrinterName}” trên máy tính này.");
            }
        }

        try
        {
            _settingsStore.Save(settings);
            return Result.Ok("Đã lưu cấu hình máy in.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Không lưu được cấu hình máy in.");
            return Result.Fail(500, "Không ghi được file cấu hình máy in. Kiểm tra quyền ghi thư mục ứng dụng.");
        }
    }

    public Result<string> PrintTestReceipt()
    {
        var settings = _settingsStore.Current;
        var testSettings = settings.Clone();
        testSettings.Copies = 1;

        return PrintBitmap(
            render: () => RenderReceiptSample(settings.ResolvedPaperWidthMm),
            settings: testSettings,
            documentName: "Hotel PMS - In thu may in",
            successMessage: printerName => $"Đã gửi bản in thử tới “{printerName}”.");
    }

    public async Task<Result<string>> PrintInvoiceAsync(string currentUser, Guid hoaDonId, CancellationToken cancellationToken = default)
    {
        var detail = await _hoaDonService.GetDetailAsync(currentUser, hoaDonId, cancellationToken);
        if (!detail.Success || detail.Data is null)
        {
            return Result<string>.Fail(detail.Code, detail.Message ?? "Không tải được biên lai để in.");
        }

        if (detail.Data.ChuaLapHoaDon)
        {
            return Result<string>.Fail(400, "Biên lai chưa được lập nên chưa thể in.");
        }

        var settings = _settingsStore.Current;
        var soHoaDon = detail.Data.HoaDon.SoHoaDon;

        return PrintBitmap(
            render: () => RenderInvoiceBitmap(detail.Data, settings.ResolvedPaperWidthMm),
            settings: settings,
            documentName: $"Bien lai {soHoaDon}".Trim(),
            successMessage: printerName => string.IsNullOrWhiteSpace(soHoaDon)
                ? $"Đã gửi biên lai tới “{printerName}”."
                : $"Đã gửi biên lai {soHoaDon} tới “{printerName}”.");
    }

    public Result<byte[]> RenderSamplePng(int paperWidthMm)
    {
        try
        {
            using var bitmap = RenderReceiptSample(paperWidthMm is 58 or 80 ? paperWidthMm : 80);
            return Result<byte[]>.Ok(_renderer.ToPng(bitmap));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Không dựng được ảnh xem trước bản in thử.");
            return Result<byte[]>.Fail(500, "Không dựng được ảnh xem trước.");
        }
    }

    public async Task<Result<byte[]>> RenderInvoicePngAsync(string currentUser, Guid hoaDonId, CancellationToken cancellationToken = default)
    {
        var detail = await _hoaDonService.GetDetailAsync(currentUser, hoaDonId, cancellationToken);
        if (!detail.Success || detail.Data is null)
        {
            return Result<byte[]>.Fail(detail.Code, detail.Message ?? "Không tải được biên lai.");
        }

        try
        {
            using var bitmap = RenderInvoiceBitmap(detail.Data, _settingsStore.Current.ResolvedPaperWidthMm);
            return Result<byte[]>.Ok(_renderer.ToPng(bitmap));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Không dựng được ảnh xem trước biên lai {Id}.", hoaDonId);
            return Result<byte[]>.Fail(500, "Không dựng được ảnh xem trước biên lai.");
        }
    }

    public async Task<Result<string>> PrintProformaAsync(string currentUser, Guid phieuTinhTienId, CancellationToken cancellationToken = default)
    {
        var detail = await _phieuTinhTienService.GetDetailAsync(currentUser, phieuTinhTienId, cancellationToken);
        if (!detail.Success || detail.Data is null)
        {
            return Result<string>.Fail(detail.Code, detail.Message ?? "Không tải được phiếu tính tiền để in.");
        }

        var settings = _settingsStore.Current;
        var roomLabel = Common.RoomDisplayHelper.FormatRoom(
            detail.Data.LuuTru.SoPhong ?? detail.Data.PhieuTinhTien.SoPhong,
            detail.Data.LuuTru.Tang ?? detail.Data.PhieuTinhTien.Tang);

        return PrintBitmap(
            render: () => RenderProformaBitmap(detail.Data, settings.ResolvedPaperWidthMm),
            settings: settings,
            documentName: $"Phieu tam tinh {roomLabel}".Trim(),
            successMessage: printerName => string.IsNullOrWhiteSpace(roomLabel)
                ? $"Đã gửi phiếu tính tiền tới “{printerName}”."
                : $"Đã gửi phiếu tính tiền {roomLabel} tới “{printerName}”.");
    }

    public async Task<Result<byte[]>> RenderProformaPngAsync(string currentUser, Guid phieuTinhTienId, CancellationToken cancellationToken = default)
    {
        var detail = await _phieuTinhTienService.GetDetailAsync(currentUser, phieuTinhTienId, cancellationToken);
        if (!detail.Success || detail.Data is null)
        {
            return Result<byte[]>.Fail(detail.Code, detail.Message ?? "Không tải được phiếu tính tiền.");
        }

        try
        {
            using var bitmap = RenderProformaBitmap(detail.Data, _settingsStore.Current.ResolvedPaperWidthMm);
            return Result<byte[]>.Ok(_renderer.ToPng(bitmap));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Không dựng được ảnh xem trước phiếu tính tiền {Id}.", phieuTinhTienId);
            return Result<byte[]>.Fail(500, "Không dựng được ảnh xem trước phiếu tính tiền.");
        }
    }

    public Result<string> PrintTemplateSample(string templateId)
    {
        var template = _templates.GetTemplate(templateId);
        if (template is null)
        {
            return Result<string>.Fail(404, "Không tìm thấy biểu mẫu.");
        }

        if (!template.Kind.IsThermal())
        {
            return Result<string>.Fail(400, "Mẫu A4 không in qua máy in nhiệt. Hãy mở xem trước HTML và in bằng trình duyệt.");
        }

        var settings = _settingsStore.Current.Clone();
        settings.Copies = 1;

        return PrintBitmap(
            render: () => _templates.RenderTemplateSampleBitmap(template.Id, settings.ResolvedPaperWidthMm),
            settings: settings,
            documentName: $"Hotel PMS - {template.Id}",
            successMessage: printerName => $"Đã gửi bản in thử “{template.Name}” tới “{printerName}”.");
    }

    private SkiaSharp.SKBitmap RenderInvoiceBitmap(HoaDonTaiChinhDetailViewModel detail, int paperWidthMm)
    {
        var template = _templates.GetDefaultTemplate(PrintDocumentKind.BienLai);
        if (template is not null)
        {
            try
            {
                return _templates.RenderTemplateBitmap(
                    template,
                    _templates.CreateReceiptData(detail),
                    paperWidthMm);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Mẫu biên lai {Id} lỗi, dùng bố cục dự phòng.", template.Id);
            }
        }

        return _renderer.RenderInvoice(detail, paperWidthMm);
    }

    private SkiaSharp.SKBitmap RenderReceiptSample(int paperWidthMm)
    {
        try
        {
            return _templates.RenderSampleBitmap(PrintDocumentKind.BienLai, paperWidthMm);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Không dựng được mẫu biên lai, dùng bố cục dự phòng.");
            return _renderer.RenderTestReceipt(paperWidthMm);
        }
    }

    private SkiaSharp.SKBitmap RenderProformaBitmap(PhieuTinhTienDetailViewModel detail, int paperWidthMm)
    {
        var template = _templates.GetDefaultTemplate(PrintDocumentKind.PhieuTamTinh);
        if (template is null)
        {
            throw new InvalidOperationException("Chưa có biểu mẫu phiếu tính tiền. Hãy thiết lập trong mục Biểu mẫu in.");
        }

        return _templates.RenderTemplateBitmap(
            template,
            _templates.CreateProformaData(detail),
            paperWidthMm);
    }

    private Result<string> PrintBitmap(
        Func<SkiaSharp.SKBitmap> render,
        PrinterSettings settings,
        string documentName,
        Func<string, string> successMessage)
    {
        var printers = WindowsSpooler.ListPrinters();
        if (printers.Count == 0)
        {
            return Result<string>.Fail(400, "Máy tính chưa cài máy in nào. Hãy cài driver máy in nhiệt trước.");
        }

        var printer = ResolvePrinter(printers, settings);
        if (printer is null)
        {
            return Result<string>.Fail(400,
                string.IsNullOrWhiteSpace(settings.PrinterName)
                    ? "Không xác định được máy in để in."
                    : $"Không tìm thấy máy in “{settings.PrinterName}”. Mở trang Máy in để chọn lại.");
        }

        try
        {
            using var bitmap = render();
            var payload = EscPosJobBuilder.Build(
                bitmap,
                settings.ResolvedCopies,
                settings.ResolvedFeedLines,
                settings.CutPaper);

            WindowsSpooler.SendRaw(printer.Name, payload, documentName);

            var message = successMessage(printer.Name);
            if (!printer.IsReady)
            {
                message += $" Máy in đang báo: {printer.StatusText}.";
            }

            return Result<string>.Ok(printer.Name, message);
        }
        catch (Win32Exception ex)
        {
            _logger.LogWarning(ex, "Lỗi gửi lệnh in tới {Printer}.", printer.Name);
            return Result<string>.Fail(400, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi in biên lai tới {Printer}.", printer.Name);
            return Result<string>.Fail(500, "Không in được biên lai. Kiểm tra máy in rồi thử lại.");
        }
    }

    private static WindowsPrinterInfo? ResolvePrinter(IReadOnlyList<WindowsPrinterInfo> printers, PrinterSettings settings)
    {
        var configured = (settings.PrinterName ?? string.Empty).Trim();
        if (configured.Length > 0)
        {
            return printers.FirstOrDefault(p => string.Equals(p.Name, configured, StringComparison.OrdinalIgnoreCase));
        }

        var systemDefault = printers.FirstOrDefault(p => p.IsDefault);
        if (systemDefault is not null && !LooksLikeThermal(systemDefault))
        {
            var thermal = FindThermal(printers);
            if (thermal is not null)
            {
                return thermal;
            }
        }

        return systemDefault ?? FindThermal(printers) ?? printers[0];
    }

    private static MayInPrinterViewModel? ResolvePrinterOrNull(PrinterSettings settings, IReadOnlyList<MayInPrinterViewModel> printers)
    {
        if (printers.Count == 0)
        {
            return null;
        }

        var configured = (settings.PrinterName ?? string.Empty).Trim();
        if (configured.Length > 0)
        {
            var match = printers.FirstOrDefault(p => string.Equals(p.Name, configured, StringComparison.OrdinalIgnoreCase));
            if (match is not null)
            {
                return match;
            }
        }

        return printers.FirstOrDefault(p => p.IsThermal && p.IsReady)
               ?? printers.FirstOrDefault(p => p.IsThermal)
               ?? printers.FirstOrDefault(p => p.IsDefault)
               ?? printers[0];
    }

    private static WindowsPrinterInfo? FindThermal(IReadOnlyList<WindowsPrinterInfo> printers) =>
        printers.FirstOrDefault(LooksLikeThermal);

    private static bool LooksLikeThermal(WindowsPrinterInfo printer) =>
        LooksLikeThermal(printer.Name, printer.DriverName);

    private static bool LooksLikeThermal(MayInPrinterViewModel printer) =>
        LooksLikeThermal(printer.Name, printer.DriverName);

    private static bool LooksLikeThermal(string name, string driver)
    {
        var haystack = $"{name} {driver}".ToUpperInvariant();
        return haystack.Contains("XP-")
               || haystack.Contains("POS")
               || haystack.Contains("THERMAL")
               || haystack.Contains("BILL")
               || haystack.Contains("RECEIPT")
               || haystack.Contains("80MM")
               || haystack.Contains("58MM");
    }

    private static string? BuildWorkspaceWarning(IReadOnlyList<MayInPrinterViewModel> printers, MayInPrinterViewModel? selected)
    {
        if (printers.Count == 0)
        {
            return "Chưa phát hiện máy in nào trên máy tính. Hãy cài driver máy in nhiệt (ví dụ Xprinter XP-80C) trước khi in.";
        }

        if (selected is null)
        {
            return "Chưa xác định được máy in. Hãy chọn một máy in bên dưới.";
        }

        if (!selected.IsReady)
        {
            return $"Máy in “{selected.Name}” đang không sẵn sàng: {selected.StatusText}.";
        }

        return null;
    }
}
