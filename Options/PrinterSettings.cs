using System.Text.Json.Serialization;

namespace Hotel.Options;

/// <summary>
/// Cấu hình máy in nhiệt dùng cho chức năng in im lặng (không mở hộp thoại của trình duyệt).
/// </summary>
public sealed class PrinterSettings
{
    public const string SectionName = "Printer";

    /// <summary>Tên máy in trên Windows. Để trống = dùng máy in mặc định của Windows.</summary>
    public string PrinterName { get; set; } = string.Empty;

    /// <summary>Khổ giấy nhiệt: 80 (576 dots) hoặc 58 (384 dots).</summary>
    public int PaperWidthMm { get; set; } = 80;

    /// <summary>Số liên in cho mỗi biên lai (1 - 3).</summary>
    public int Copies { get; set; } = 1;

    /// <summary>Tự động cắt giấy sau khi in xong.</summary>
    public bool CutPaper { get; set; } = true;

    /// <summary>Số dòng đẩy thêm trước khi cắt giấy.</summary>
    public int FeedLines { get; set; } = 3;

    [JsonIgnore]
    public int ResolvedPaperWidthMm =>
        PaperWidthMm is 58 or 80 ? PaperWidthMm : 80;

    [JsonIgnore]
    public int ResolvedCopies => Math.Clamp(Copies, 1, 3);

    [JsonIgnore]
    public int ResolvedFeedLines => Math.Clamp(FeedLines, 0, 10);

    public PrinterSettings Clone() => new()
    {
        PrinterName = PrinterName,
        PaperWidthMm = PaperWidthMm,
        Copies = Copies,
        CutPaper = CutPaper,
        FeedLines = FeedLines
    };
}
