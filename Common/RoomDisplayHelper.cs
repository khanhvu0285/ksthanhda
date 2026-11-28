namespace Hotel.Common;

public static class RoomDisplayHelper
{
    /// <summary>
    /// Formats a room label with its floor (e.g. "P.103 (Tầng 2)") so rooms
    /// with identical room numbers across different floors remain distinguishable.
    /// </summary>
    public static string FormatRoom(string? soPhong, int? tang)
    {
        if (string.IsNullOrWhiteSpace(soPhong))
        {
            return "---";
        }

        var trimmed = soPhong.Trim();
        return tang.HasValue ? $"P.{trimmed} (Tầng {tang.Value})" : $"P.{trimmed}";
    }
}
