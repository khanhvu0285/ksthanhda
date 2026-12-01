using SkiaSharp;

namespace Hotel.Services.Printing;

/// <summary>
/// Đóng gói ảnh biên lai thành lệnh ESC/POS dạng raster (<c>GS v 0</c>).
/// Cách này in được tiếng Việt trên mọi máy in nhiệt, không phụ thuộc codepage của firmware.
/// </summary>
public static class EscPosJobBuilder
{
    private const byte Esc = 0x1B;
    private const byte Gs = 0x1D;

    // Ngưỡng chuyển ảnh xám sang 1-bit: hơi ngả về phía "đen" để nét chữ rõ trên giấy nhiệt.
    private const int DarknessThreshold = 145;

    public static byte[] Build(SKBitmap bitmap, int copies, int feedLines, bool cutPaper)
    {
        ArgumentNullException.ThrowIfNull(bitmap);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bitmap.Width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bitmap.Height);

        if (bitmap.Height > ushort.MaxValue)
        {
            throw new InvalidOperationException("Biên lai quá dài để in trong một lệnh raster.");
        }

        var xBytes = (bitmap.Width + 7) / 8;
        var raster = BuildRaster(bitmap, xBytes);
        var copyCount = Math.Clamp(copies, 1, 5);

        using var stream = new MemoryStream(raster.Length * copyCount + 64);

        // Khởi tạo máy in.
        stream.WriteByte(Esc);
        stream.WriteByte(0x40);

        for (var copy = 0; copy < copyCount; copy++)
        {
            // GS v 0 m xL xH yL yH + dữ liệu điểm ảnh
            stream.WriteByte(Gs);
            stream.WriteByte(0x76);
            stream.WriteByte(0x30);
            stream.WriteByte(0x00);
            stream.WriteByte((byte)(xBytes & 0xFF));
            stream.WriteByte((byte)((xBytes >> 8) & 0xFF));
            stream.WriteByte((byte)(bitmap.Height & 0xFF));
            stream.WriteByte((byte)((bitmap.Height >> 8) & 0xFF));
            stream.Write(raster, 0, raster.Length);

            // ESC d n: đẩy giấy n dòng trước khi cắt / xé.
            var feed = Math.Clamp(feedLines, 0, 10);
            if (feed > 0)
            {
                stream.WriteByte(Esc);
                stream.WriteByte(0x64);
                stream.WriteByte((byte)feed);
            }
        }

        if (cutPaper)
        {
            // GS V 0: cắt toàn bộ (máy in 80mm có dao cắt tự động).
            stream.WriteByte(Gs);
            stream.WriteByte(0x56);
            stream.WriteByte(0x00);
        }

        return stream.ToArray();
    }

    private static byte[] BuildRaster(SKBitmap bitmap, int xBytes)
    {
        var width = bitmap.Width;
        var height = bitmap.Height;
        var pixels = bitmap.Pixels;
        var output = new byte[xBytes * height];

        for (var y = 0; y < height; y++)
        {
            var rowOffset = y * xBytes;
            var pixelRowOffset = y * width;

            for (var x = 0; x < width; x++)
            {
                var color = pixels[pixelRowOffset + x];
                var luminance = ((color.Red * 299) + (color.Green * 587) + (color.Blue * 114)) / 1000;
                if (luminance < DarknessThreshold)
                {
                    output[rowOffset + (x >> 3)] |= (byte)(0x80 >> (x & 7));
                }
            }
        }

        return output;
    }
}
