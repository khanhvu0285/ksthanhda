using System.Text;
using System.Text.RegularExpressions;
using Hotel.Models.Printing;

namespace Hotel.Services.Printing;

/// <summary>Một dòng hàng hoá/dịch vụ trong bảng chi tiết.</summary>
public sealed record PrintDataItem(string Description, string Quantity, string Amount);

/// <summary>Bảng động dùng cho báo cáo A4 hoặc các mẫu dạng bảng.</summary>
public sealed record PrintDataTable(
    IReadOnlyList<string> Headers,
    IReadOnlyList<IReadOnlyList<string>> Rows);

/// <summary>
/// Tập dữ liệu đưa vào biểu mẫu. Mọi chỗ trong JSON đều dùng cú pháp <c>{{ten.bien}}</c>.
/// </summary>
public sealed class PrintData
{
    private static readonly Regex TokenRegex = new(
        @"\{\{\s*([\w.\-]+)\s*\}\}",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private readonly Dictionary<string, string> _values = new(StringComparer.OrdinalIgnoreCase);

    public PrintDocumentKind Kind { get; set; }

    public IReadOnlyDictionary<string, string> Values => _values;

    public IReadOnlyList<PrintDataItem> Items { get; set; } = [];

    public PrintDataTable? Table { get; set; }

    public PrintData Set(string key, string? value)
    {
        _values[key] = value?.Trim() ?? string.Empty;
        return this;
    }

    public PrintData SetIfAny(string key, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            _values[key] = value.Trim();
        }

        return this;
    }

    /// <summary>Giá trị thô của một biến (không xử lý token).</summary>
    public string Value(string? key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return string.Empty;
        }

        return _values.TryGetValue(key.Trim(), out var value) ? value : string.Empty;
    }

    /// <summary>Thay toàn bộ token trong chuỗi. Token không tồn tại được thay bằng rỗng.</summary>
    public string Resolve(string? template)
    {
        if (string.IsNullOrEmpty(template))
        {
            return string.Empty;
        }

        return TokenRegex.Replace(template, match => Value(match.Groups[1].Value));
    }

    /// <summary>Kiểm tra điều kiện <c>when</c>: có giá trị và không phải 0/false.</summary>
    public bool IsTrue(string? condition)
    {
        if (string.IsNullOrWhiteSpace(condition))
        {
            return true;
        }

        var value = condition.Contains("{{", StringComparison.Ordinal)
            ? Resolve(condition)
            : Value(condition);

        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        return !value.Equals("0", StringComparison.OrdinalIgnoreCase)
               && !value.Equals("false", StringComparison.OrdinalIgnoreCase)
               && !value.Equals("no", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Danh sách biến đang có giá trị (dùng cho trang hướng dẫn).</summary>
    public IReadOnlyList<KeyValuePair<string, string>> Snapshot()
    {
        return _values
            .Where(pair => !string.IsNullOrWhiteSpace(pair.Value))
            .OrderBy(pair => pair.Key, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public string ToPlainText()
    {
        var builder = new StringBuilder();
        foreach (var pair in Snapshot())
        {
            builder.Append(pair.Key).Append(": ").AppendLine(pair.Value);
        }

        return builder.ToString();
    }
}
