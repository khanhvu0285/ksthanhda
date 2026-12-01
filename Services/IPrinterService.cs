using Hotel.Common;
using Hotel.Models.ViewModels.MayIns;
using Hotel.Options;

namespace Hotel.Services;

public interface IPrinterService
{
    MayInViewModel GetWorkspace();

    Result SaveSettings(PrinterSettings settings);

    Result<string> PrintTestReceipt();

    Result<string> PrintTemplateSample(string templateId);

    Task<Result<string>> PrintInvoiceAsync(string currentUser, Guid hoaDonId, CancellationToken cancellationToken = default);

    Task<Result<string>> PrintProformaAsync(string currentUser, Guid phieuTinhTienId, CancellationToken cancellationToken = default);

    Result<byte[]> RenderSamplePng(int paperWidthMm);

    Task<Result<byte[]>> RenderInvoicePngAsync(string currentUser, Guid hoaDonId, CancellationToken cancellationToken = default);

    Task<Result<byte[]>> RenderProformaPngAsync(string currentUser, Guid phieuTinhTienId, CancellationToken cancellationToken = default);
}
