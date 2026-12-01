using Hotel.Models.Printing;
using SkiaSharp;

namespace Hotel.Services.Printing;

/// <summary>Dựng biểu mẫu JSON thành ảnh 1-bit đúng độ phân giải đầu in nhiệt.</summary>
public sealed class ThermalTemplateRenderer
{
    private const int Dots80Mm = 576;
    private const int Dots58Mm = 384;

    public static int ResolveWidthDots(int paperWidthMm) => paperWidthMm == 58 ? Dots58Mm : Dots80Mm;

    public SKBitmap Render(PrintTemplateDefinition template, PrintData data, int paperWidthMm)
    {
        ArgumentNullException.ThrowIfNull(template);
        ArgumentNullException.ThrowIfNull(data);

        var width = ResolveWidthDots(paperWidthMm);
        var scale = width / (float)Dots80Mm;

        using var regular = LoadTypeface(false);
        using var bold = LoadTypeface(true);
        using var sheet = new ThermalSheet(width, width == Dots58Mm ? 10f : 14f, regular, bold);
        var sink = new ThermalSink(sheet, scale);
        PrintBlockWalker.Walk(template.Blocks, data, sink);
        return sheet.ToBitmap();
    }

    public byte[] ToPng(SKBitmap bitmap)
    {
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }

    private static SKTypeface LoadTypeface(bool bold)
    {
        var style = bold ? SKFontStyle.Bold : SKFontStyle.Normal;
        return SKTypeface.FromFamilyName("Arial", style)
               ?? SKTypeface.FromFamilyName("Segoe UI", style)
               ?? SKTypeface.FromFamilyName("Tahoma", style)
               ?? SKTypeface.CreateDefault();
    }

    private sealed class ThermalSink : IPrintSink
    {
        private readonly ThermalSheet _sheet;
        private readonly float _scale;

        public ThermalSink(ThermalSheet sheet, float scale)
        {
            _sheet = sheet;
            _scale = scale;
        }

        private float S(float value) => value * _scale;

        public void Text(string text, string? align, float size, bool bold, float gap)
        {
            var mode = (align ?? "left").Trim().ToLowerInvariant();
            if (mode == "center")
            {
                _sheet.Center(text, S(size), bold, S(gap));
            }
            else if (mode == "right")
            {
                _sheet.RightAlign(text, S(size), bold, S(gap));
            }
            else if (text.Contains('\n'))
            {
                _sheet.Paragraph(text, S(size), S(gap));
            }
            else
            {
                _sheet.Write(text, S(size), bold, SKTextAlign.Left, S(gap));
            }
        }

        public void Field(string label, string value, float size, float gap) =>
            _sheet.Label(label, value, S(size), _scale);

        public void Row(string left, string right, float leftSize, float rightSize, bool boldLeft, bool boldRight, float gap) =>
            _sheet.Row(left, right, S(leftSize), S(rightSize), boldLeft, boldRight, S(gap));

        public void Divider(string style, float gap)
        {
            switch ((style ?? "solid").Trim().ToLowerInvariant())
            {
                case "dashed":
                    _sheet.DashedLine(S(gap));
                    break;
                case "dotted":
                    _sheet.DottedLine(S(gap));
                    break;
                default:
                    _sheet.SolidLine(S(gap));
                    break;
            }
        }

        public void Space(float height) => _sheet.Space(S(height));

        public void BoxStart() => _sheet.BoxedStart();

        public void BoxEnd(float gap) => _sheet.BoxedEnd(S(gap));

        public void Items(
            IReadOnlyList<PrintDataItem> items,
            string headerLeft,
            string headerMiddle,
            string headerRight,
            string emptyText,
            float size,
            float gap)
        {
            var slWidth = S(92);
            var amountWidth = S(148);

            _sheet.TableHeader(
                headerLeft,
                headerMiddle,
                headerRight,
                S(size),
                slWidth,
                amountWidth,
                S(gap));

            if (items.Count == 0)
            {
                _sheet.Paragraph(emptyText, S(size), S(gap));
                return;
            }

            foreach (var item in items)
            {
                _sheet.TableRow(
                    item.Description,
                    item.Quantity,
                    item.Amount,
                    S(size),
                    slWidth,
                    amountWidth,
                    S(gap));
            }
        }

        public void Total(string label, string amount, float size, float amountSize, string? divider, float gap)
        {
            if (!string.IsNullOrWhiteSpace(divider))
            {
                Divider(divider, 4);
            }

            _sheet.Row(label, amount, S(size), S(amountSize), boldLeft: true, boldRight: true, S(gap));

            if (!string.IsNullOrWhiteSpace(divider))
            {
                Divider(divider, S(gap));
            }
        }

        public void Signature(string leftTitle, string leftNote, string rightTitle, string rightNote, float size) =>
            _sheet.SignatureRow(leftTitle, leftNote, rightTitle, rightNote, S(size), _scale);

        public void Table(PrintDataTable table, float size)
        {
            if (table.Rows.Count == 0)
            {
                return;
            }

            var headerLeft = table.Headers.Count > 0 ? table.Headers[0] : string.Empty;
            var headerRight = table.Headers.Count > 0 ? table.Headers[^1] : string.Empty;
            var slWidth = S(92);
            var amountWidth = S(148);

            _sheet.TableHeader(headerLeft, string.Empty, headerRight, S(size), slWidth, amountWidth, 3);

            foreach (var row in table.Rows)
            {
                if (row.Count == 0)
                {
                    continue;
                }

                var middle = row.Count > 2 ? string.Join(" · ", row.Skip(1).Take(row.Count - 2)) : string.Empty;
                _sheet.TableRow(row[0], middle, row[^1], S(size), slWidth, amountWidth, 3);
            }
        }
    }
}
