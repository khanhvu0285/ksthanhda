using Hotel.Common;
using Hotel.Models.Printing;
using Hotel.Models.ViewModels.HoaDonTaiChinhs;
using Hotel.Models.ViewModels.PhieuTinhTiens;
using Hotel.Models.ViewModels.PrintTemplates;
using Hotel.Services.Printing;
using SkiaSharp;

namespace Hotel.Services;

public interface IPrintTemplateService
{
    PrintTemplateIndexViewModel GetWorkspace();

    Result<PrintTemplateEditorViewModel> GetEditor(string id);

    Result<string> SaveJson(string id, string? json);

    Result SetDefault(string id);

    Result SetEnabled(string id, bool enabled);

    Result<string> Duplicate(string id, string? name);

    Result Delete(string id);

    Result ResetToDefault(string id);

    Result<byte[]> RenderPreviewPng(string id, int? paperWidthMm);

    Result<string> RenderPreviewHtml(string id);

    PrintTemplateDefinition? GetDefaultTemplate(PrintDocumentKind kind);

    PrintTemplateDefinition? GetTemplate(string id);

    PrintData CreateReceiptData(HoaDonTaiChinhDetailViewModel model, string? currentUser = null);

    PrintData CreateProformaData(PhieuTinhTienDetailViewModel model, string? currentUser = null);

    SKBitmap RenderSampleBitmap(PrintDocumentKind kind, int paperWidthMm);

    SKBitmap RenderTemplateSampleBitmap(string id, int paperWidthMm);

    SKBitmap RenderTemplateBitmap(PrintTemplateDefinition template, PrintData data, int paperWidthMm);
}
