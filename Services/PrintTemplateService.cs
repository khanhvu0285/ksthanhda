using System.Text.Json;
using Hotel.Common;
using Hotel.Models.Printing;
using Hotel.Models.ViewModels.HoaDonTaiChinhs;
using Hotel.Models.ViewModels.PhieuTinhTiens;
using Hotel.Models.ViewModels.PrintTemplates;
using Hotel.Services.Printing;
using SkiaSharp;

namespace Hotel.Services;

public sealed class PrintTemplateService : IPrintTemplateService
{
    private static readonly IReadOnlyList<PrintTemplateBlockHelpViewModel> BlockHelp =
    [
        new("text", "Tiêu đề hoặc đoạn văn. Hỗ trợ token {{...}}.", "\"type\":\"text\", \"text\":\"{{hotel.name}}\", \"align\":\"center\", \"bold\":true"),
        new("field", "Một dòng nhãn: giá trị. Tự ẩn nếu giá trị rỗng.", "\"type\":\"field\", \"label\":\"Khách\", \"variable\":\"guest.name\""),
        new("row", "Hai cột trái/phải trên cùng một dòng.", "\"type\":\"row\", \"left\":\"SỐ: {{document.code}}\", \"right\":\"{{document.date}}\""),
        new("divider", "Đường kẻ ngang: solid, dashed hoặc dotted.", "\"type\":\"divider\", \"style\":\"dashed\", \"gap\":6"),
        new("space", "Khoảng trống dọc.", "\"type\":\"space\", \"height\":10"),
        new("box", "Khung viền chứa các khối con.", "\"type\":\"box\", \"blocks\":[ ... ]"),
        new("items", "Bảng dịch vụ: nội dung, số lượng, thành tiền.", "\"type\":\"items\", \"headerLeft\":\"Nội dung\""),
        new("total", "Dòng tổng tiền, có thể kèm đường kẻ trên/dưới.", "\"type\":\"total\", \"label\":\"TỔNG CỘNG\", \"variable\":\"document.total\", \"style\":\"solid\""),
        new("signature", "Hai ô chữ ký trái/phải.", "\"type\":\"signature\", \"leftTitle\":\"Khách hàng\", \"rightTitle\":\"Thu ngân\""),
        new("table", "Bảng dữ liệu động (dùng cho báo cáo A4).", "\"type\":\"table\", \"size\":10")
    ];

    private readonly PrintTemplateStore _store;
    private readonly ThermalTemplateRenderer _thermal;
    private readonly HtmlTemplateRenderer _html;
    private readonly PrintDataFactory _dataFactory;
    private readonly ILogger<PrintTemplateService> _logger;

    public PrintTemplateService(
        PrintTemplateStore store,
        ThermalTemplateRenderer thermal,
        HtmlTemplateRenderer html,
        PrintDataFactory dataFactory,
        ILogger<PrintTemplateService> logger)
    {
        _store = store;
        _thermal = thermal;
        _html = html;
        _dataFactory = dataFactory;
        _logger = logger;
    }

    public PrintTemplateIndexViewModel GetWorkspace()
    {
        var files = _store.GetFiles();
        var groups = new List<PrintTemplateGroupViewModel>();

        foreach (var kind in Enum.GetValues<PrintDocumentKind>())
        {
            var templates = _store.GetByKind(kind)
                .Select(template => new PrintTemplateCardViewModel
                {
                    Id = template.Id,
                    Name = template.Name,
                    Description = template.Description,
                    IsDefault = template.IsDefault,
                    Enabled = template.Enabled,
                    PaperWidthMm = template.PaperWidthMm,
                    PaperLabel = template.GetPaperLabel(),
                    BlockCount = template.Blocks.Count,
                    Version = template.Version,
                    IsThermal = kind.IsThermal(),
                    UpdatedAt = files.FirstOrDefault(file =>
                        string.Equals(file.Id, template.Id, StringComparison.OrdinalIgnoreCase))?.LastWriteTime
                })
                .ToList();

            groups.Add(new PrintTemplateGroupViewModel
            {
                Kind = kind,
                Label = kind.GetLabel(),
                Description = kind.GetDescription(),
                IsThermal = kind.IsThermal(),
                Templates = templates
            });
        }

        var diagnostics = files
            .Where(file => !file.IsValid)
            .Select(file => $"{file.FileName}: {string.Join(" ", file.Errors)}")
            .ToList();

        return new PrintTemplateIndexViewModel
        {
            Groups = groups,
            Diagnostics = diagnostics,
            FolderPath = _store.FolderPath,
            TotalTemplates = files.Count(file => file.IsValid),
            InvalidTemplates = diagnostics.Count
        };
    }

    public Result<PrintTemplateEditorViewModel> GetEditor(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return Result<PrintTemplateEditorViewModel>.Fail(400, "Thiếu id biểu mẫu.");
        }

        var file = _store.GetFiles().FirstOrDefault(item =>
            string.Equals(item.Id, id, StringComparison.OrdinalIgnoreCase)
            || string.Equals(Path.GetFileNameWithoutExtension(item.FileName), id, StringComparison.OrdinalIgnoreCase));

        var template = _store.Get(id) ?? file?.Definition;
        var raw = _store.ReadJson(id) ?? (file is null ? null : File.ReadAllText(file.FilePath));

        if (raw is null)
        {
            return Result<PrintTemplateEditorViewModel>.Fail(404, "Không tìm thấy biểu mẫu.");
        }

        var fallback = template ?? new PrintTemplateDefinition
        {
            Id = id,
            Name = file is null ? id : Path.GetFileNameWithoutExtension(file.FileName),
            Kind = PrintDocumentKind.BienLai,
            PaperWidthMm = 80
        };

        var model = new PrintTemplateEditorViewModel
        {
            Id = file?.Id ?? fallback.Id,
            Name = fallback.Name,
            Description = fallback.Description,
            Kind = fallback.Kind,
            KindLabel = fallback.Kind.GetLabel(),
            IsThermal = fallback.Kind.IsThermal(),
            PaperWidthMm = fallback.PaperWidthMm,
            IsDefault = fallback.IsDefault,
            Enabled = fallback.Enabled,
            Version = fallback.Version,
            Json = raw,
            FilePath = file?.FilePath ?? Path.Combine(_store.FolderPath, $"{id}.json"),
            Errors = file?.Errors ?? [],
            Variables = _dataFactory.DescribeSample(fallback.Kind)
                .Select(pair => new PrintTemplateVariableViewModel(pair.Key, pair.Value))
                .ToList(),
            BlockTypes = BlockHelp
        };

        return Result<PrintTemplateEditorViewModel>.Ok(model);
    }

    public Result<string> SaveJson(string id, string? json) => _store.SaveJson(id, json);

    public Result SetDefault(string id) => _store.SetDefault(id);

    public Result SetEnabled(string id, bool enabled) => _store.SetEnabled(id, enabled);

    public Result<string> Duplicate(string id, string? name) => _store.Duplicate(id, name);

    public Result Delete(string id) => _store.Delete(id);

    public Result ResetToDefault(string id) => _store.ResetToDefault(id);

    public Result<byte[]> RenderPreviewPng(string id, int? paperWidthMm)
    {
        var template = _store.Get(id);
        if (template is null)
        {
            return Result<byte[]>.Fail(404, "Không tìm thấy biểu mẫu.");
        }

        if (!template.Kind.IsThermal())
        {
            return Result<byte[]>.Fail(400, "Mẫu A4 không có ảnh nhiệt. Hãy dùng xem trước HTML.");
        }

        var width = paperWidthMm is 58 or 80 ? paperWidthMm.Value : template.PaperWidthMm;
        if (width is not (58 or 80))
        {
            width = 80;
        }

        try
        {
            using var bitmap = RenderTemplateBitmap(template, _dataFactory.CreateSample(template.Kind), width);
            return Result<byte[]>.Ok(_thermal.ToPng(bitmap));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Không dựng được ảnh xem trước biểu mẫu {Id}.", id);
            return Result<byte[]>.Fail(500, "Không dựng được ảnh xem trước biểu mẫu.");
        }
    }

    public Result<string> RenderPreviewHtml(string id)
    {
        var template = _store.Get(id);
        if (template is null)
        {
            return Result<string>.Fail(404, "Không tìm thấy biểu mẫu.");
        }

        try
        {
            return Result<string>.Ok(_html.Render(template, _dataFactory.CreateSample(template.Kind)));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Không dựng được HTML xem trước biểu mẫu {Id}.", id);
            return Result<string>.Fail(500, "Không dựng được HTML xem trước biểu mẫu.");
        }
    }

    public PrintTemplateDefinition? GetDefaultTemplate(PrintDocumentKind kind) => _store.GetDefault(kind);

    public PrintTemplateDefinition? GetTemplate(string id) => _store.Get(id);

    public PrintData CreateReceiptData(HoaDonTaiChinhDetailViewModel model, string? currentUser = null) =>
        _dataFactory.CreateReceipt(model, currentUser);

    public PrintData CreateProformaData(PhieuTinhTienDetailViewModel model, string? currentUser = null) =>
        _dataFactory.CreateProforma(model, currentUser);

    public SKBitmap RenderSampleBitmap(PrintDocumentKind kind, int paperWidthMm) =>
        _thermal.Render(
            _store.GetDefault(kind) ?? throw new InvalidOperationException($"Chưa có biểu mẫu {kind.GetLabel()}."),
            _dataFactory.CreateSample(kind),
            paperWidthMm);

    public SKBitmap RenderTemplateSampleBitmap(string id, int paperWidthMm)
    {
        var template = _store.Get(id) ?? throw new InvalidOperationException("Không tìm thấy biểu mẫu.");
        return _thermal.Render(template, _dataFactory.CreateSample(template.Kind), paperWidthMm);
    }

    public SKBitmap RenderTemplateBitmap(PrintTemplateDefinition template, PrintData data, int paperWidthMm) =>
        _thermal.Render(template, data, paperWidthMm);
}
