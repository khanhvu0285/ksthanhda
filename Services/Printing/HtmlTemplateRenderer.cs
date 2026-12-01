using System.Globalization;
using System.Net;
using System.Text;
using Hotel.Models.Printing;

namespace Hotel.Services.Printing;

/// <summary>Dựng biểu mẫu JSON thành HTML khổ A4 (xem trước và in qua trình duyệt).</summary>
public sealed class HtmlTemplateRenderer
{
    public string Render(PrintTemplateDefinition template, PrintData data)
    {
        ArgumentNullException.ThrowIfNull(template);
        ArgumentNullException.ThrowIfNull(data);

        var sink = new HtmlSink();
        PrintBlockWalker.Walk(template.Blocks, data, sink);

        var title = WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(template.Name) ? "Biểu mẫu in" : template.Name);
        return $$"""
<!DOCTYPE html>
<html lang="vi">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>{{title}}</title>
    <style>
        @page { size: A4; margin: 14mm 15mm; }
        * { box-sizing: border-box; }
        body {
            margin: 0;
            background: #eef2f7;
            color: #111;
            font-family: "Times New Roman", "Segoe UI", Arial, sans-serif;
            -webkit-print-color-adjust: exact;
            print-color-adjust: exact;
        }
        .tpl-page {
            width: 210mm;
            min-height: 297mm;
            margin: 16px auto;
            padding: 15mm 16mm;
            background: #fff;
            box-shadow: 0 18px 40px -24px rgba(15, 23, 42, .5);
        }
        .tpl-text { margin: 0; line-height: 1.35; white-space: pre-wrap; }
        .tpl-left { text-align: left; }
        .tpl-center { text-align: center; }
        .tpl-right { text-align: right; }
        .tpl-field { margin: 0; line-height: 1.4; }
        .tpl-field-label { font-weight: 700; color: #111; }
        .tpl-row { display: flex; justify-content: space-between; gap: 12pt; line-height: 1.35; }
        .tpl-divider { border: 0; border-top: 1px solid #111; margin: 0; }
        .tpl-box { border: 1px dashed #333; padding: 5pt 8pt; }
        .tpl-table { width: 100%; border-collapse: collapse; }
        .tpl-table th, .tpl-table td { border: 1px solid #8a8a8a; padding: 4pt 6pt; text-align: left; vertical-align: top; }
        .tpl-table th { background: #f2f5f9; font-weight: 700; }
        .tpl-table .is-right { text-align: right; }
        .tpl-total { display: flex; justify-content: space-between; align-items: baseline; gap: 12pt; padding: 4pt 0; border-top: 1.5pt solid #111; border-bottom: 1.5pt solid #111; }
        .tpl-sign { display: flex; justify-content: space-between; gap: 24pt; text-align: center; }
        .tpl-sign > div { flex: 1 1 0; }
        .tpl-sign small { display: block; color: #444; font-style: italic; }
        @media print {
            body { background: #fff; }
            .tpl-page { width: auto; min-height: 0; margin: 0; padding: 0; box-shadow: none; }
        }
    </style>
</head>
<body>
    <main class="tpl-page">
{{sink.Body}}
    </main>
</body>
</html>
""";
    }

    private sealed class HtmlSink : IPrintSink
    {
        private readonly StringBuilder _builder = new();

        public string Body => _builder.ToString();

        private static string E(string? value) => WebUtility.HtmlEncode(value ?? string.Empty);

        private static string N(float value) => value.ToString("0.##", CultureInfo.InvariantCulture);

        public void Text(string text, string? align, float size, bool bold, float gap)
        {
            var mode = (align ?? "left").Trim().ToLowerInvariant() switch
            {
                "center" => "tpl-center",
                "right" => "tpl-right",
                _ => "tpl-left"
            };

            var weight = bold ? "font-weight:700;" : string.Empty;
            _builder.Append("<div class=\"tpl-text ").Append(mode)
                .Append("\" style=\"font-size:").Append(N(size))
                .Append("pt;").Append(weight)
                .Append("margin-bottom:").Append(N(gap))
                .Append("pt;\">").Append(E(text)).AppendLine("</div>");
        }

        public void Field(string label, string value, float size, float gap)
        {
            _builder.Append("<div class=\"tpl-field\" style=\"font-size:").Append(N(size))
                .Append("pt;margin-bottom:").Append(N(gap))
                .Append("pt;\"><span class=\"tpl-field-label\">").Append(E(label)).Append(":</span> ")
                .Append(E(value)).AppendLine("</div>");
        }

        public void Row(string left, string right, float leftSize, float rightSize, bool boldLeft, bool boldRight, float gap)
        {
            _builder.Append("<div class=\"tpl-row\" style=\"margin-bottom:").Append(N(gap)).Append("pt;\">")
                .Append("<span style=\"font-size:").Append(N(leftSize)).Append("pt;")
                .Append(boldLeft ? "font-weight:700;" : string.Empty).Append("\">").Append(E(left)).Append("</span>")
                .Append("<span style=\"font-size:").Append(N(rightSize)).Append("pt;")
                .Append(boldRight ? "font-weight:700;" : string.Empty).Append("\">").Append(E(right)).Append("</span>")
                .AppendLine("</div>");
        }

        public void Divider(string style, float gap)
        {
            var css = (style ?? "solid").Trim().ToLowerInvariant() switch
            {
                "dashed" => "border-top:1px dashed #111;",
                "dotted" => "border-top:1px dotted #111;",
                _ => "border-top:1px solid #111;"
            };

            _builder.Append("<hr class=\"tpl-divider\" style=\"").Append(css)
                .Append("margin:").Append(N(gap)).Append("pt 0;\" />").AppendLine();
        }

        public void Space(float height) =>
            _builder.Append("<div style=\"height:").Append(N(height)).Append("pt;\"></div>").AppendLine();

        public void BoxStart() => _builder.AppendLine("<section class=\"tpl-box\">");

        public void BoxEnd(float gap)
        {
            _builder.Append("</section>").AppendLine();
            _builder.Append("<div style=\"height:").Append(N(gap)).Append("pt;\"></div>").AppendLine();
        }

        public void Items(
            IReadOnlyList<PrintDataItem> items,
            string headerLeft,
            string headerMiddle,
            string headerRight,
            string emptyText,
            float size,
            float gap)
        {
            _builder.Append("<table class=\"tpl-table\" style=\"font-size:").Append(N(size))
                .Append("pt;margin-bottom:").Append(N(gap)).Append("pt;\">")
                .Append("<thead><tr><th>").Append(E(headerLeft)).Append("</th><th class=\"is-right\">")
                .Append(E(headerMiddle)).Append("</th><th class=\"is-right\">").Append(E(headerRight))
                .AppendLine("</th></tr></thead><tbody>");

            if (items.Count == 0)
            {
                _builder.Append("<tr><td colspan=\"3\" style=\"text-align:center;color:#666;\">").Append(E(emptyText)).AppendLine("</td></tr>");
            }
            else
            {
                foreach (var item in items)
                {
                    _builder.Append("<tr><td>").Append(E(item.Description)).Append("</td><td class=\"is-right\">")
                        .Append(E(item.Quantity)).Append("</td><td class=\"is-right\">").Append(E(item.Amount))
                        .AppendLine("</td></tr>");
                }
            }

            _builder.AppendLine("</tbody></table>");
        }

        public void Total(string label, string amount, float size, float amountSize, string? divider, float gap)
        {
            var hasBorder = !string.IsNullOrWhiteSpace(divider);
            var border = hasBorder ? string.Empty : "border:0;";
            _builder.Append("<div class=\"tpl-total\" style=\"").Append(border)
                .Append("margin:").Append(N(gap)).Append("pt 0;\">")
                .Append("<span style=\"font-size:").Append(N(size)).Append("pt;font-weight:700;\">").Append(E(label)).Append("</span>")
                .Append("<strong style=\"font-size:").Append(N(amountSize)).Append("pt;\">").Append(E(amount)).Append("</strong>")
                .AppendLine("</div>");
        }

        public void Signature(string leftTitle, string leftNote, string rightTitle, string rightNote, float size)
        {
            _builder.Append("<div class=\"tpl-sign\" style=\"font-size:").Append(N(size)).Append("pt;margin-top:18pt;\">")
                .Append("<div><strong>").Append(E(leftTitle)).Append("</strong>");
            if (!string.IsNullOrWhiteSpace(leftNote))
            {
                _builder.Append("<small>").Append(E(leftNote)).Append("</small>");
            }

            _builder.Append("</div><div><strong>").Append(E(rightTitle)).Append("</strong>");
            if (!string.IsNullOrWhiteSpace(rightNote))
            {
                _builder.Append("<small>").Append(E(rightNote)).Append("</small>");
            }

            _builder.AppendLine("</div></div>");
        }

        public void Table(PrintDataTable table, float size)
        {
            if (table.Headers.Count == 0 && table.Rows.Count == 0)
            {
                return;
            }

            _builder.Append("<table class=\"tpl-table\" style=\"font-size:").Append(N(size)).AppendLine("pt;margin-bottom:10pt;\">");
            if (table.Headers.Count > 0)
            {
                _builder.Append("<thead><tr>");
                for (var i = 0; i < table.Headers.Count; i++)
                {
                    var css = i == 0 ? string.Empty : " class=\"is-right\"";
                    _builder.Append("<th").Append(css).Append(">").Append(E(table.Headers[i])).Append("</th>");
                }

                _builder.AppendLine("</tr></thead>");
            }

            _builder.AppendLine("<tbody>");
            foreach (var row in table.Rows)
            {
                _builder.Append("<tr>");
                for (var i = 0; i < row.Count; i++)
                {
                    var css = i == 0 ? string.Empty : " class=\"is-right\"";
                    _builder.Append("<td").Append(css).Append(">").Append(E(row[i])).Append("</td>");
                }

                _builder.AppendLine("</tr>");
            }

            _builder.AppendLine("</tbody></table>");
        }
    }
}
