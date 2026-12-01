using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Hotel.Common;
using Hotel.Models.Printing;

namespace Hotel.Services.Printing;

public sealed record PrintTemplateFileInfo(
    string Id,
    string FileName,
    string FilePath,
    DateTime LastWriteTime,
    PrintTemplateDefinition? Definition,
    IReadOnlyList<string> Errors)
{
    public bool IsValid => Definition is not null && Errors.Count == 0;
}

/// <summary>
/// Kho biểu mẫu in chuẩn: đọc/ghi file JSON trong thư mục <c>PrintTemplates/</c>,
/// tự tạo mẫu mặc định lần đầu chạy và kiểm tra hợp lệ trước khi lưu.
/// </summary>
public sealed class PrintTemplateStore
{
    public const string FolderName = "PrintTemplates";

    private static readonly Regex IdRegex = new("^[a-z0-9][a-z0-9\\-]{1,63}$", RegexOptions.Compiled);
    private static readonly Regex SlugRegex = new("[^a-z0-9]+", RegexOptions.Compiled);

    private static readonly HashSet<string> Aligns = new(StringComparer.OrdinalIgnoreCase)
    {
        "left", "center", "right"
    };

    private static readonly HashSet<string> Styles = new(StringComparer.OrdinalIgnoreCase)
    {
        "solid", "dashed", "dotted"
    };

    private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);

    private readonly ILogger<PrintTemplateStore> _logger;
    private readonly object _gate = new();
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() }
    };

    private Dictionary<string, PrintTemplateDefinition> _templates = new(StringComparer.OrdinalIgnoreCase);
    private List<PrintTemplateFileInfo> _files = [];

    public PrintTemplateStore(IHostEnvironment environment, ILogger<PrintTemplateStore> logger)
    {
        _logger = logger;
        FolderPath = Path.Combine(environment.ContentRootPath, FolderName);

        Directory.CreateDirectory(FolderPath);
        SeedMissingDefaults();
        Reload();
    }

    public string FolderPath { get; }

    public IReadOnlyList<PrintTemplateFileInfo> GetFiles()
    {
        lock (_gate)
        {
            return _files.ToList();
        }
    }

    public IReadOnlyList<PrintTemplateDefinition> GetAll()
    {
        lock (_gate)
        {
            return _templates.Values
                .OrderBy(template => template.Kind)
                .ThenByDescending(template => template.IsDefault)
                .ThenBy(template => template.Name, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }
    }

    public IReadOnlyList<PrintTemplateDefinition> GetByKind(PrintDocumentKind kind)
    {
        lock (_gate)
        {
            return _templates.Values
                .Where(template => template.Kind == kind)
                .OrderByDescending(template => template.IsDefault)
                .ThenBy(template => template.Name, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }
    }

    public PrintTemplateDefinition? Get(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return null;
        }

        lock (_gate)
        {
            return _templates.TryGetValue(id.Trim(), out var template) ? template : null;
        }
    }

    /// <summary>Mẫu đang dùng để in cho một loại chứng từ.</summary>
    public PrintTemplateDefinition? GetDefault(PrintDocumentKind kind)
    {
        lock (_gate)
        {
            var candidates = _templates.Values.Where(template => template.Kind == kind).ToList();
            return candidates.FirstOrDefault(template => template.IsDefault && template.Enabled)
                   ?? candidates.FirstOrDefault(template => template.Enabled)
                   ?? candidates.FirstOrDefault(template => template.IsDefault);
        }
    }

    public string? ReadJson(string id)
    {
        var path = PathFor(id);
        return File.Exists(path) ? File.ReadAllText(path, Encoding.UTF8) : null;
    }

    public Result<string> SaveJson(string id, string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return Result<string>.Fail(400, "Nội dung JSON không được để trống.");
        }

        PrintTemplateDefinition? definition;
        try
        {
            definition = JsonSerializer.Deserialize<PrintTemplateDefinition>(json, _jsonOptions);
        }
        catch (JsonException ex)
        {
            return Result<string>.Fail(400, $"JSON không hợp lệ: {ex.Message}");
        }

        if (definition is null)
        {
            return Result<string>.Fail(400, "JSON không chứa nội dung biểu mẫu.");
        }

        if (string.IsNullOrWhiteSpace(definition.Id))
        {
            definition.Id = id;
        }

        if (!string.Equals(definition.Id.Trim(), id.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return Result<string>.Fail(400, "Không được đổi id của biểu mẫu. Hãy tạo bản sao nếu cần id mới.");
        }

        return Save(definition);
    }

    public Result<string> Save(PrintTemplateDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        definition.Id = (definition.Id ?? string.Empty).Trim();
        definition.Name = (definition.Name ?? string.Empty).Trim();
        definition.Blocks ??= [];

        var errors = Validate(definition);
        if (errors.Count > 0)
        {
            return Result<string>.Fail(400, "Biểu mẫu chưa hợp lệ.", errors);
        }

        lock (_gate)
        {
            var others = _templates.Values
                .Where(template => !string.Equals(template.Id, definition.Id, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (definition.IsDefault)
            {
                foreach (var other in others.Where(other => other.Kind == definition.Kind && other.IsDefault))
                {
                    other.IsDefault = false;
                    TryWriteFile(other);
                }
            }
            else if (!others.Any(other => other.Kind == definition.Kind && other.IsDefault))
            {
                // Luôn có đúng một mẫu mặc định cho mỗi loại chứng từ.
                definition.IsDefault = true;
            }

            if (!TryWriteFile(definition, out var error))
            {
                return Result<string>.Fail(500, error ?? "Không ghi được file biểu mẫu.");
            }

            Reload();
        }

        return Result<string>.Ok(definition.Id, $"Đã lưu biểu mẫu “{definition.Name}”.");
    }

    public Result SetDefault(string id)
    {
        var template = Get(id);
        if (template is null)
        {
            return Result.Fail(404, "Không tìm thấy biểu mẫu.");
        }

        template.IsDefault = true;
        template.Enabled = true;
        var result = Save(template);
        return result.Success
            ? Result.Ok($"Đã đặt “{template.Name}” làm mẫu mặc định cho {template.Kind.GetLabel()}.")
            : Result.Fail(result.Code, result.Message ?? "Không đặt được mẫu mặc định.", result.Errors);
    }

    public Result SetEnabled(string id, bool enabled)
    {
        var template = Get(id);
        if (template is null)
        {
            return Result.Fail(404, "Không tìm thấy biểu mẫu.");
        }

        if (!enabled && template.IsDefault)
        {
            return Result.Fail(409, "Không thể tắt mẫu đang là mặc định. Hãy đặt mẫu khác làm mặc định trước.");
        }

        template.Enabled = enabled;
        var result = Save(template);
        return result.Success
            ? Result.Ok(enabled ? $"Đã bật biểu mẫu “{template.Name}”." : $"Đã tắt biểu mẫu “{template.Name}”.")
            : Result.Fail(result.Code, result.Message ?? "Không cập nhật được biểu mẫu.", result.Errors);
    }

    public Result<string> Duplicate(string id, string? name)
    {
        var source = Get(id);
        if (source is null)
        {
            return Result<string>.Fail(404, "Không tìm thấy biểu mẫu để nhân bản.");
        }

        var clone = Clone(source);
        var displayName = string.IsNullOrWhiteSpace(name) ? $"{source.Name} (bản sao)" : name.Trim();
        clone.Id = BuildUniqueId(displayName);
        clone.Name = displayName;
        clone.IsDefault = false;
        clone.Enabled = true;

        var result = Save(clone);
        return result.Success
            ? Result<string>.Ok(clone.Id, $"Đã tạo bản sao “{clone.Name}”.")
            : Result<string>.Fail(result.Code, result.Message ?? "Không tạo được bản sao.", result.Errors);
    }

    public Result Delete(string id)
    {
        var template = Get(id);
        if (template is null)
        {
            return Result.Fail(404, "Không tìm thấy biểu mẫu.");
        }

        if (template.IsDefault)
        {
            return Result.Fail(409, "Không thể xóa mẫu đang là mặc định. Hãy đặt mẫu khác làm mặc định trước.");
        }

        var sameKind = GetByKind(template.Kind);
        if (sameKind.Count <= 1)
        {
            return Result.Fail(409, "Mỗi loại chứng từ phải còn ít nhất một biểu mẫu.");
        }

        lock (_gate)
        {
            try
            {
                var path = PathFor(id);
                if (File.Exists(path))
                {
                    File.Delete(path);
                }

                Reload();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Không xóa được biểu mẫu {Id}.", id);
                return Result.Fail(500, "Không xóa được file biểu mẫu.");
            }
        }

        return Result.Ok($"Đã xóa biểu mẫu “{template.Name}”.");
    }

    public Result ResetToDefault(string id)
    {
        var json = ReadEmbeddedDefault(id);
        if (json is null)
        {
            return Result.Fail(404, "Mẫu này không có bản gốc để khôi phục.");
        }

        PrintTemplateDefinition? definition;
        try
        {
            definition = JsonSerializer.Deserialize<PrintTemplateDefinition>(json, _jsonOptions);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Mẫu gốc {Id} bị hỏng.", id);
            return Result.Fail(500, "Mẫu gốc bị hỏng, không thể khôi phục.");
        }

        if (definition is null)
        {
            return Result.Fail(500, "Mẫu gốc rỗng, không thể khôi phục.");
        }

        definition.Id = id;
        var errors = Validate(definition);
        if (errors.Count > 0)
        {
            return Result.Fail(500, "Mẫu gốc không hợp lệ.", errors);
        }

        lock (_gate)
        {
            if (!TryWriteFile(definition, out var error))
            {
                return Result.Fail(500, error ?? "Không ghi được file biểu mẫu.");
            }

            Reload();
        }

        return Result.Ok($"Đã khôi phục biểu mẫu “{definition.Name}” về bản gốc.");
    }

    public static IReadOnlyList<string> Validate(PrintTemplateDefinition definition)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(definition.Id) || !IdRegex.IsMatch(definition.Id.Trim()))
        {
            errors.Add("id chỉ gồm chữ thường, số và dấu gạch ngang (2–64 ký tự), ví dụ: bien-lai-chuan.");
        }

        if (string.IsNullOrWhiteSpace(definition.Name))
        {
            errors.Add("Tên biểu mẫu không được để trống.");
        }
        else if (definition.Name.Length > 120)
        {
            errors.Add("Tên biểu mẫu tối đa 120 ký tự.");
        }

        if (!Enum.IsDefined(definition.Kind))
        {
            errors.Add("Loại chứng từ không hợp lệ.");
        }

        if (definition.Kind == PrintDocumentKind.BaoCaoA4)
        {
            if (definition.PaperWidthMm != 210)
            {
                errors.Add("Báo cáo A4 phải dùng khổ 210mm.");
            }
        }
        else if (definition.PaperWidthMm is not (58 or 80))
        {
            errors.Add("Khổ giấy nhiệt chỉ hỗ trợ 58mm hoặc 80mm.");
        }

        if (definition.Blocks is null || definition.Blocks.Count == 0)
        {
            errors.Add("Biểu mẫu cần ít nhất một khối bố cục.");
            return errors;
        }

        ValidateBlocks(definition.Blocks, "blocks", errors);
        return errors;
    }

    private static void ValidateBlocks(IEnumerable<PrintBlock> blocks, string path, List<string> errors)
    {
        var index = 0;
        foreach (var block in blocks)
        {
            index++;
            var current = $"{path}[{index}]";

            if (block is null)
            {
                errors.Add($"{current}: khối rỗng.");
                continue;
            }

            var type = (block.Type ?? string.Empty).Trim().ToLowerInvariant();
            if (!PrintBlockWalker.IsKnownType(type))
            {
                errors.Add($"{current}: loại khối “{block.Type}” không hỗ trợ.");
                continue;
            }

            if (!string.IsNullOrWhiteSpace(block.Align) && !Aligns.Contains(block.Align.Trim()))
            {
                errors.Add($"{current}: align phải là left/center/right.");
            }

            if (!string.IsNullOrWhiteSpace(block.Style) && !Styles.Contains(block.Style.Trim()))
            {
                errors.Add($"{current}: style phải là solid/dashed/dotted.");
            }

            if (block.Size is <= 0 or > 96)
            {
                errors.Add($"{current}: size phải trong khoảng 0–96.");
            }

            if (block.Gap is < 0 or > 60)
            {
                errors.Add($"{current}: gap phải trong khoảng 0–60.");
            }

            if (block.Height is < 0 or > 300)
            {
                errors.Add($"{current}: height phải trong khoảng 0–300.");
            }

            switch (type)
            {
                case "text" when string.IsNullOrWhiteSpace(block.Text):
                    errors.Add($"{current}: khối text cần trường text.");
                    break;
                case "field" when string.IsNullOrWhiteSpace(block.Variable):
                    errors.Add($"{current}: khối field cần trường variable.");
                    break;
                case "row" when string.IsNullOrWhiteSpace(block.Left) && string.IsNullOrWhiteSpace(block.Right):
                    errors.Add($"{current}: khối row cần left hoặc right.");
                    break;
                case "signature" when string.IsNullOrWhiteSpace(block.LeftTitle) && string.IsNullOrWhiteSpace(block.RightTitle):
                    errors.Add($"{current}: khối signature cần leftTitle hoặc rightTitle.");
                    break;
                case "box":
                    if (block.Blocks is null || block.Blocks.Count == 0)
                    {
                        errors.Add($"{current}: khối box cần blocks con.");
                    }
                    else
                    {
                        ValidateBlocks(block.Blocks, $"{current}.blocks", errors);
                    }

                    break;
            }
        }
    }

    private void Reload()
    {
        var templates = new Dictionary<string, PrintTemplateDefinition>(StringComparer.OrdinalIgnoreCase);
        var files = new List<PrintTemplateFileInfo>();

        foreach (var path in Directory.EnumerateFiles(FolderPath, "*.json").OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase))
        {
            var fileName = Path.GetFileName(path);
            var fallbackId = Path.GetFileNameWithoutExtension(path);

            try
            {
                var json = File.ReadAllText(path, Encoding.UTF8);
                var definition = JsonSerializer.Deserialize<PrintTemplateDefinition>(json, _jsonOptions);
                if (definition is null)
                {
                    files.Add(new PrintTemplateFileInfo(fallbackId, fileName, path, File.GetLastWriteTime(path), null, ["File JSON rỗng."]));
                    continue;
                }

                if (string.IsNullOrWhiteSpace(definition.Id))
                {
                    definition.Id = fallbackId;
                }

                definition.Blocks ??= [];
                var errors = Validate(definition);
                if (errors.Count > 0)
                {
                    files.Add(new PrintTemplateFileInfo(definition.Id, fileName, path, File.GetLastWriteTime(path), null, errors));
                    continue;
                }

                templates[definition.Id] = definition;
                files.Add(new PrintTemplateFileInfo(definition.Id, fileName, path, File.GetLastWriteTime(path), definition, []));
            }
            catch (JsonException ex)
            {
                files.Add(new PrintTemplateFileInfo(fallbackId, fileName, path, File.GetLastWriteTime(path), null, [$"JSON không hợp lệ: {ex.Message}"]));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Không đọc được biểu mẫu {File}.", path);
                files.Add(new PrintTemplateFileInfo(fallbackId, fileName, path, File.GetLastWriteTime(path), null, [$"Không đọc được file: {ex.Message}"]));
            }
        }

        // Mỗi loại chỉ giữ một mặc định (trường hợp file bị sửa tay).
        foreach (var group in templates.Values.GroupBy(template => template.Kind))
        {
            var defaults = group.Where(template => template.IsDefault).ToList();
            if (defaults.Count > 1)
            {
                foreach (var extra in defaults.Skip(1))
                {
                    extra.IsDefault = false;
                }
            }
            else if (defaults.Count == 0 && group.Any(template => template.Enabled))
            {
                group.First(template => template.Enabled).IsDefault = true;
            }
        }

        _templates = templates;
        _files = files
            .OrderBy(file => file.Definition?.Kind ?? PrintDocumentKind.BienLai)
            .ThenBy(file => file.FileName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private bool TryWriteFile(PrintTemplateDefinition definition) =>
        TryWriteFile(definition, out _);

    private bool TryWriteFile(PrintTemplateDefinition definition, out string? error)
    {
        error = null;
        var path = PathFor(definition.Id);
        var temp = path + ".tmp";

        try
        {
            var json = JsonSerializer.Serialize(definition, _jsonOptions);
            File.WriteAllText(temp, json, Utf8NoBom);
            File.Move(temp, path, overwrite: true);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Không ghi được biểu mẫu {Id}.", definition.Id);
            error = "Không ghi được file biểu mẫu. Kiểm tra quyền ghi thư mục PrintTemplates.";
            try
            {
                if (File.Exists(temp))
                {
                    File.Delete(temp);
                }
            }
            catch
            {
                // bỏ qua
            }

            return false;
        }
    }

    private string PathFor(string id) => Path.Combine(FolderPath, $"{id.Trim()}.json");

    private string BuildUniqueId(string name)
    {
        var slug = SlugRegex.Replace(RemoveDiacritics(name).ToLowerInvariant(), "-").Trim('-');
        if (slug.Length < 2)
        {
            slug = "bieu-mau";
        }

        if (slug.Length > 56)
        {
            slug = slug[..56].Trim('-');
        }

        var candidate = slug;
        var counter = 2;
        while (Get(candidate) is not null || File.Exists(PathFor(candidate)))
        {
            candidate = $"{slug}-{counter++}";
        }

        return candidate;
    }

    private static string RemoveDiacritics(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        var decomposed = value.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);

        foreach (var ch in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            builder.Append(ch switch
            {
                'đ' => 'd',
                'Đ' => 'D',
                _ => ch
            });
        }

        return builder.ToString().Normalize(NormalizationForm.FormC);
    }

    private static PrintTemplateDefinition Clone(PrintTemplateDefinition source)
    {
        var json = JsonSerializer.Serialize(source, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        return JsonSerializer.Deserialize<PrintTemplateDefinition>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web))
               ?? new PrintTemplateDefinition();
    }

    private void SeedMissingDefaults()
    {
        var assembly = typeof(PrintTemplateStore).Assembly;
        const string marker = ".PrintTemplates.";

        foreach (var resourceName in assembly.GetManifestResourceNames())
        {
            var markerIndex = resourceName.IndexOf(marker, StringComparison.Ordinal);
            if (markerIndex < 0 || !resourceName.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var relative = resourceName[(markerIndex + marker.Length)..];
            var target = Path.Combine(FolderPath, relative);
            if (File.Exists(target))
            {
                continue;
            }

            try
            {
                using var stream = assembly.GetManifestResourceStream(resourceName);
                if (stream is null)
                {
                    continue;
                }

                using var reader = new StreamReader(stream, Encoding.UTF8);
                var json = reader.ReadToEnd();
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                File.WriteAllText(target, json, Utf8NoBom);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Không tạo được biểu mẫu mặc định {Resource}.", resourceName);
            }
        }
    }

    private string? ReadEmbeddedDefault(string id)
    {
        var assembly = typeof(PrintTemplateStore).Assembly;
        var suffix = $".PrintTemplates.{id}.json";

        foreach (var resourceName in assembly.GetManifestResourceNames())
        {
            if (!resourceName.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            using var stream = assembly.GetManifestResourceStream(resourceName);
            if (stream is null)
            {
                continue;
            }

            using var reader = new StreamReader(stream, Encoding.UTF8);
            return reader.ReadToEnd();
        }

        return null;
    }
}
