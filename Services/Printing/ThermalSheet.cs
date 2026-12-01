using System.Globalization;
using SkiaSharp;

namespace Hotel.Services.Printing;

/// <summary>
/// Khung vẽ biên lai nhiệt: quản lý con trỏ dọc, font, căn lề và tự cắt ảnh theo nội dung.
/// Dùng chung cho bộ dựng mẫu in JSON và bộ dựng biên lai cũ.
/// </summary>
public sealed class ThermalSheet : IDisposable
{
    public const int MaxBitmapHeight = 8000;

    private readonly SKBitmap _bitmap;
    private readonly SKCanvas _canvas;
    private readonly SKTypeface _regular;
    private readonly SKTypeface _bold;
    private readonly SKPaint _paint;
    private readonly float _margin;
    private float _y;
    private float _boxTop;
    private bool _inBox;

    public ThermalSheet(int width, float margin, SKTypeface regular, SKTypeface bold)
    {
        WidthDots = width;
        _margin = margin;
        _regular = regular;
        _bold = bold;
        _y = margin;
        _bitmap = new SKBitmap(width, MaxBitmapHeight, SKColorType.Rgba8888, SKAlphaType.Premul);
        _canvas = new SKCanvas(_bitmap);
        _canvas.Clear(SKColors.White);
        _paint = new SKPaint { Color = SKColors.Black, IsAntialias = true, StrokeWidth = 1.4f };
    }

    public int WidthDots { get; }

    public float Left => _margin;

    public float Right => WidthDots - _margin;

    public float ContentWidth => WidthDots - (_margin * 2);

    public void Dispose()
    {
        _paint.Dispose();
        _canvas.Dispose();
        _bitmap.Dispose();
    }

    public SKBitmap ToBitmap()
    {
        var usedHeight = (int)Math.Ceiling(_y + _margin);
        usedHeight = Math.Clamp(usedHeight, 40, MaxBitmapHeight);

        var result = new SKBitmap(WidthDots, usedHeight, SKColorType.Rgba8888, SKAlphaType.Premul);
        using (var canvas = new SKCanvas(result))
        {
            canvas.DrawBitmap(
                _bitmap,
                new SKRect(0, 0, WidthDots, usedHeight),
                new SKRect(0, 0, WidthDots, usedHeight),
                new SKSamplingOptions(SKFilterMode.Nearest));
        }

        return result;
    }

    public void Space(float height) => _y += height;

    public void Center(string text, float size, bool bold = false, float gap = 2)
    {
        DrawLine(text, size, bold, SKTextAlign.Center, Left, ContentWidth, gap);
    }

    public void RightAlign(string text, float size, bool bold = false, float gap = 2)
    {
        DrawLine(text, size, bold, SKTextAlign.Right, Left, ContentWidth, gap);
    }

    public void Write(string text, float size, bool bold, SKTextAlign align, float gap)
    {
        DrawLine(text, size, bold, align, Left, ContentWidth, gap);
    }

    public void Paragraph(string text, float size, float gap = 2, int maxLines = 0)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        var font = CreateFont(size, bold: false);
        var lineHeight = LineHeight(font, font);
        foreach (var block in text.Split('\n'))
        {
            var lines = Wrap(block.Trim(), font, ContentWidth, maxLines);
            foreach (var line in lines)
            {
                DrawRaw(line, font, SKTextAlign.Left, Left, ContentWidth);
                _y += lineHeight;
            }
        }

        font.Dispose();
        _y += gap;
    }

    public void Row(string left, string right, float leftSize, float rightSize, bool boldLeft = false, bool boldRight = false, float gap = 3)
    {
        var leftFont = CreateFont(leftSize, boldLeft);
        var rightFont = CreateFont(rightSize, boldRight);

        var baseline = Baseline(leftFont, rightFont);
        _canvas.DrawText(left, Left, baseline, SKTextAlign.Left, leftFont, _paint);

        var rightWidth = rightFont.MeasureText(right);
        _canvas.DrawText(right, Right - rightWidth, baseline, SKTextAlign.Left, rightFont, _paint);

        _y += LineHeight(leftFont, rightFont) + gap;

        leftFont.Dispose();
        rightFont.Dispose();
    }

    public void Label(string label, string? value, float size, float scale)
    {
        var text = $"{label}: {value ?? "---"}";
        Paragraph(text, size, gap: 2 * scale);
    }

    public void BoxedStart()
    {
        _inBox = true;
        _boxTop = _y;
        _y += 4;
    }

    public void BoxedEnd(float gap)
    {
        if (!_inBox)
        {
            return;
        }

        _inBox = false;
        var bottom = _y + 3;
        using var paint = new SKPaint
        {
            Color = SKColors.Black,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 1.2f,
            PathEffect = SKPathEffect.CreateDash([4f, 3f], 0)
        };

        _canvas.DrawLine(Left, _boxTop, Right, _boxTop, paint);
        _canvas.DrawLine(Left, bottom, Right, bottom, paint);
        _y = bottom + gap;
    }

    public void DashedLine(float gap)
    {
        using var paint = new SKPaint
        {
            Color = SKColors.Black,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 1.3f,
            PathEffect = SKPathEffect.CreateDash([5f, 4f], 0)
        };
        _canvas.DrawLine(Left, _y, Right, _y, paint);
        _y += gap;
    }

    public void DottedLine(float gap)
    {
        using var paint = new SKPaint
        {
            Color = SKColors.Black,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 1.2f,
            PathEffect = SKPathEffect.CreateDash([2f, 3f], 0)
        };
        _canvas.DrawLine(Left, _y, Right, _y, paint);
        _y += gap;
    }

    public void SolidLine(float gap)
    {
        using var paint = new SKPaint
        {
            Color = SKColors.Black,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 1.8f
        };
        _canvas.DrawLine(Left, _y, Right, _y, paint);
        _y += gap;
    }

    public void TableHeader(string left, string middle, string right, float fontSize, float slWidth, float amountWidth, float gap)
    {
        var font = CreateFont(fontSize, bold: true);
        var baseline = Baseline(font, font);

        _canvas.DrawText(left, Left, baseline, SKTextAlign.Left, font, _paint);

        var middleWidth = font.MeasureText(middle);
        _canvas.DrawText(middle, Right - amountWidth - 8 - middleWidth, baseline, SKTextAlign.Left, font, _paint);

        var rightWidth = font.MeasureText(right);
        _canvas.DrawText(right, Right - rightWidth, baseline, SKTextAlign.Left, font, _paint);

        _y += LineHeight(font, font) + gap;
        font.Dispose();

        SolidLine(gap + 2);
    }

    public void TableRow(string description, string middle, string right, float fontSize, float slWidth, float amountWidth, float gap)
    {
        var font = CreateFont(fontSize, bold: false);
        var descWidth = ContentWidth - slWidth - amountWidth - 8;
        var lines = Wrap(description, font, descWidth, maxLines: 4);
        var lineHeight = LineHeight(font, font);

        var middleWidth = font.MeasureText(middle);
        var rightWidth = font.MeasureText(right);
        var middleX = Right - amountWidth - 8 - middleWidth;
        var rightX = Right - rightWidth;

        var baseline = Baseline(font, font);
        var first = true;

        foreach (var line in lines)
        {
            _canvas.DrawText(line, Left, baseline, SKTextAlign.Left, font, _paint);

            if (first)
            {
                _canvas.DrawText(middle, middleX, baseline, SKTextAlign.Left, font, _paint);
                _canvas.DrawText(right, rightX, baseline, SKTextAlign.Left, font, _paint);
                first = false;
            }

            baseline += lineHeight;
        }

        _y += lineHeight * Math.Max(1, lines.Count) + gap;
        font.Dispose();
    }

    public void SignatureRow(string leftTitle, string leftNote, string rightTitle, string? rightNote, float fontSize, float scale)
    {
        var titleFont = CreateFont(fontSize, bold: true);
        var noteFont = CreateFont(fontSize - 1.5f * scale, bold: false);

        var baseline = Baseline(titleFont, noteFont);
        var half = ContentWidth / 2f;

        _canvas.DrawText(leftTitle, Left, baseline, SKTextAlign.Left, titleFont, _paint);
        _canvas.DrawText(leftNote, Left, baseline + LineHeight(noteFont, noteFont), SKTextAlign.Left, noteFont, _paint);

        var rightWidth = titleFont.MeasureText(rightTitle);
        var rightX = Left + half + half - rightWidth;
        _canvas.DrawText(rightTitle, rightX, baseline, SKTextAlign.Left, titleFont, _paint);
        if (!string.IsNullOrWhiteSpace(rightNote))
        {
            var noteWidth = noteFont.MeasureText(rightNote);
            _canvas.DrawText(rightNote, Left + half + half - noteWidth, baseline + LineHeight(noteFont, noteFont), SKTextAlign.Left, noteFont, _paint);
        }

        _y += LineHeight(titleFont, noteFont) + LineHeight(noteFont, noteFont) + 2;

        titleFont.Dispose();
        noteFont.Dispose();
    }

    private void DrawLine(string text, float size, bool bold, SKTextAlign align, float x, float width, float gap)
    {
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        using var font = CreateFont(size, bold);
        DrawRaw(text, font, align, x, width);
        _y += LineHeight(font, font) + gap;
    }

    private void DrawRaw(string text, SKFont font, SKTextAlign align, float x, float width)
    {
        var textWidth = font.MeasureText(text);
        var drawX = align switch
        {
            SKTextAlign.Center => x + ((width - textWidth) / 2f),
            SKTextAlign.Right => x + width - textWidth,
            _ => x
        };

        _canvas.DrawText(text, drawX, Baseline(font, font), SKTextAlign.Left, font, _paint);
    }

    private float Baseline(SKFont primary, SKFont secondary)
    {
        var metrics = primary.Metrics;
        var ascent = Math.Abs(metrics.Ascent);
        var maxAscent = Math.Max(ascent, Math.Abs(secondary.Metrics.Ascent));
        return _y + maxAscent;
    }

    private float LineHeight(SKFont primary, SKFont secondary)
    {
        var a = primary.Metrics;
        var b = secondary.Metrics;
        var ascent = Math.Max(Math.Abs(a.Ascent), Math.Abs(b.Ascent));
        var descent = Math.Max(a.Descent, b.Descent);
        return ascent + descent + 1;
    }

    private SKFont CreateFont(float size, bool bold) => new(bold ? _bold : _regular, size);

    private static List<string> Wrap(string text, SKFont font, float maxWidth, int maxLines)
    {
        var result = new List<string>();
        if (string.IsNullOrWhiteSpace(text))
        {
            return result;
        }

        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var current = string.Empty;

        foreach (var word in words)
        {
            var candidate = current.Length == 0 ? word : current + " " + word;
            if (font.MeasureText(candidate) <= maxWidth)
            {
                current = candidate;
                continue;
            }

            if (current.Length > 0)
            {
                result.Add(current);
                current = word;

                if (maxLines > 0 && result.Count >= maxLines)
                {
                    return Trim(result, font, maxWidth, maxLines);
                }
            }
            else
            {
                // Từ đơn dài hơn cả dòng: cắt theo ký tự.
                foreach (var chunk in SplitLongWord(word, font, maxWidth))
                {
                    result.Add(chunk);
                    if (maxLines > 0 && result.Count >= maxLines)
                    {
                        return Trim(result, font, maxWidth, maxLines);
                    }
                }

                current = string.Empty;
            }
        }

        if (current.Length > 0)
        {
            result.Add(current);
        }

        return maxLines > 0 ? Trim(result, font, maxWidth, maxLines) : result;
    }

    private static List<string> Trim(List<string> lines, SKFont font, float maxWidth, int maxLines)
    {
        if (lines.Count <= maxLines)
        {
            return lines;
        }

        var trimmed = lines.Take(maxLines).ToList();
        var last = trimmed[^1];
        const string ellipsis = "…";
        while (last.Length > 0 && font.MeasureText(last + ellipsis) > maxWidth)
        {
            last = last[..^1];
        }

        trimmed[^1] = last + ellipsis;
        return trimmed;
    }

    private static IEnumerable<string> SplitLongWord(string word, SKFont font, float maxWidth)
    {
        var start = 0;
        while (start < word.Length)
        {
            var length = 1;
            while (start + length <= word.Length && font.MeasureText(word.Substring(start, length)) <= maxWidth)
            {
                length++;
            }

            var take = Math.Max(1, length - 1);
            yield return word.Substring(start, take);
            start += take;
        }
    }
}
