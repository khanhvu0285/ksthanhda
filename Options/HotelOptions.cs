namespace Hotel.Options;

public sealed class HotelOptions
{
    public const string SectionName = "Hotel";

    public int BusinessDayStartHour { get; set; } = 6;
    public string TimeZoneId { get; set; } = "Asia/Ho_Chi_Minh";
}
