namespace Hotel.Models.Printing;

/// <summary>Loại chứng từ được hỗ trợ bởi hệ thống biểu mẫu in.</summary>
public enum PrintDocumentKind
{
    BienLai = 1,
    PhieuTamTinh = 2,
    PhieuThu = 3,
    PhieuChi = 4,
    BaoCaoA4 = 5
}

public static class PrintDocumentKindExtensions
{
    public static string GetLabel(this PrintDocumentKind kind) => kind switch
    {
        PrintDocumentKind.BienLai => "Biên lai thanh toán",
        PrintDocumentKind.PhieuTamTinh => "Phiếu tính tiền / tạm tính",
        PrintDocumentKind.PhieuThu => "Phiếu thu tiền",
        PrintDocumentKind.PhieuChi => "Phiếu chi tiền",
        PrintDocumentKind.BaoCaoA4 => "Báo cáo A4",
        _ => "Chứng từ khác"
    };

    public static string GetDescription(this PrintDocumentKind kind) => kind switch
    {
        PrintDocumentKind.BienLai => "In nhiệt 80mm/58mm sau khi thanh toán — gửi thẳng tới máy in, không mở hộp thoại.",
        PrintDocumentKind.PhieuTamTinh => "Phiếu cho khách kiểm tra trước khi thanh toán, in nhiệt 80mm/58mm.",
        PrintDocumentKind.PhieuThu => "Phiếu thu tiền mặt / chuyển khoản, in nhiệt hoặc A4.",
        PrintDocumentKind.PhieuChi => "Phiếu chi tiền cho khách hoàn cọc / hoàn tiền, in nhiệt hoặc A4.",
        PrintDocumentKind.BaoCaoA4 => "Báo cáo quản trị khổ A4 — xem trước HTML và in qua trình duyệt.",
        _ => string.Empty
    };

    public static bool IsThermal(this PrintDocumentKind kind) => kind != PrintDocumentKind.BaoCaoA4;

    public static string GetPaperLabel(this PrintTemplateDefinition template) =>
        template.Kind == PrintDocumentKind.BaoCaoA4
            ? "A4"
            : $"{template.PaperWidthMm}mm";
}

/// <summary>Khai báo một biểu mẫu in. Lưu thành file JSON trong thư mục <c>PrintTemplates/</c>.</summary>
public sealed class PrintTemplateDefinition
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public PrintDocumentKind Kind { get; set; } = PrintDocumentKind.BienLai;

    /// <summary>Khổ giấy gợi ý: 58, 80 (mm) hoặc 210 (A4).</summary>
    public int PaperWidthMm { get; set; } = 80;

    public int Version { get; set; } = 1;

    public bool Enabled { get; set; } = true;

    public bool IsDefault { get; set; }

    public List<PrintBlock> Blocks { get; set; } = [];
}

/// <summary>
/// Một khối bố cục. Dùng chung một lớp cho mọi loại khối để file JSON dễ đọc/sửa.
/// Các trường không dùng cho một loại khối sẽ được bỏ qua.
/// </summary>
public sealed class PrintBlock
{
    /// <summary>text | field | row | divider | space | box | items | total | signature | table</summary>
    public string Type { get; set; } = "text";

    public string? Text { get; set; }

    public string? Label { get; set; }

    /// <summary>Tên biến, ví dụ <c>document.total</c> hoặc <c>guest.name</c>.</summary>
    public string? Variable { get; set; }

    /// <summary>Chỉ vẽ khối khi biến này có giá trị (ví dụ <c>company.name</c>).</summary>
    public string? When { get; set; }

    /// <summary>left | center | right</summary>
    public string? Align { get; set; }

    /// <summary>Cỡ chữ: px ở khổ 576 dots (nhiệt), pt ở khổ A4.</summary>
    public float Size { get; set; } = 17;

    public float? RightSize { get; set; }

    public float? AmountSize { get; set; }

    public bool Bold { get; set; }

    public bool BoldLeft { get; set; }

    public bool BoldRight { get; set; }

    public float Gap { get; set; } = 4;

    public float Height { get; set; } = 8;

    /// <summary>solid | dashed | dotted (dùng cho divider/total).</summary>
    public string? Style { get; set; }

    public string? Left { get; set; }

    public string? Right { get; set; }

    public string? LeftTitle { get; set; }

    public string? LeftNote { get; set; }

    public string? RightTitle { get; set; }

    public string? RightNote { get; set; }

    public string? HeaderLeft { get; set; }

    public string? HeaderMiddle { get; set; }

    public string? HeaderRight { get; set; }

    public string? EmptyText { get; set; }

    /// <summary>Khối con, dùng cho <c>box</c>.</summary>
    public List<PrintBlock>? Blocks { get; set; }
}
