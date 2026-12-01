using Hotel.Models.Printing;

namespace Hotel.Services.Printing;

/// <summary>Đích vẽ của một khối bố cục (ảnh nhiệt hoặc HTML).</summary>
public interface IPrintSink
{
    void Text(string text, string? align, float size, bool bold, float gap);

    void Field(string label, string value, float size, float gap);

    void Row(string left, string right, float leftSize, float rightSize, bool boldLeft, bool boldRight, float gap);

    void Divider(string style, float gap);

    void Space(float height);

    void BoxStart();

    void BoxEnd(float gap);

    void Items(
        IReadOnlyList<PrintDataItem> items,
        string headerLeft,
        string headerMiddle,
        string headerRight,
        string emptyText,
        float size,
        float gap);

    void Total(string label, string amount, float size, float amountSize, string? divider, float gap);

    void Signature(string leftTitle, string leftNote, string rightTitle, string rightNote, float size);

    void Table(PrintDataTable table, float size);
}

/// <summary>Duyệt danh sách khối JSON, thay token và gọi sink tương ứng.</summary>
public static class PrintBlockWalker
{
    private static readonly HashSet<string> KnownTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "text", "field", "row", "divider", "space", "box", "items", "total", "signature", "table"
    };

    public static bool IsKnownType(string? type) => KnownTypes.Contains((type ?? string.Empty).Trim());

    public static void Walk(IEnumerable<PrintBlock>? blocks, PrintData data, IPrintSink sink)
    {
        if (blocks is null)
        {
            return;
        }

        foreach (var block in blocks)
        {
            if (block is null || !data.IsTrue(block.When))
            {
                continue;
            }

            var type = (block.Type ?? "text").Trim().ToLowerInvariant();
            switch (type)
            {
                case "text":
                    var text = data.Resolve(block.Text);
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        sink.Text(text, block.Align, block.Size, block.Bold, block.Gap);
                    }

                    break;

                case "field":
                    var value = data.Value(block.Variable);
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        sink.Field(data.Resolve(block.Label), value, block.Size, block.Gap);
                    }

                    break;

                case "row":
                    sink.Row(
                        data.Resolve(block.Left),
                        data.Resolve(block.Right),
                        block.Size,
                        block.RightSize ?? block.Size,
                        block.BoldLeft,
                        block.BoldRight,
                        block.Gap);
                    break;

                case "divider":
                    sink.Divider(block.Style ?? "solid", block.Gap);
                    break;

                case "space":
                    sink.Space(block.Height);
                    break;

                case "box":
                    sink.BoxStart();
                    Walk(block.Blocks, data, sink);
                    sink.BoxEnd(block.Gap > 0 ? block.Gap : 6);
                    break;

                case "items":
                    sink.Items(
                        data.Items,
                        block.HeaderLeft ?? "Nội dung",
                        block.HeaderMiddle ?? "SL",
                        block.HeaderRight ?? "Thành tiền",
                        block.EmptyText ?? "Chưa có dòng chi tiết.",
                        block.Size,
                        block.Gap);
                    break;

                case "total":
                    var amount = string.IsNullOrWhiteSpace(block.Variable)
                        ? data.Value("document.total")
                        : data.Value(block.Variable);

                    if (!string.IsNullOrWhiteSpace(amount))
                    {
                        sink.Total(
                            data.Resolve(block.Label ?? "TỔNG CỘNG"),
                            amount,
                            block.Size,
                            block.AmountSize ?? block.Size + 4,
                            block.Style,
                            block.Gap);
                    }

                    break;

                case "signature":
                    sink.Signature(
                        data.Resolve(block.LeftTitle),
                        data.Resolve(block.LeftNote),
                        data.Resolve(block.RightTitle),
                        data.Resolve(block.RightNote),
                        block.Size);
                    break;

                case "table":
                    if (data.Table is not null)
                    {
                        sink.Table(data.Table, block.Size);
                    }

                    break;
            }
        }
    }
}
