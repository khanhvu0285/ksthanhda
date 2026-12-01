namespace Hotel.Options;

public sealed class HotelOptions
{
    public const string SectionName = "Hotel";

    public int BusinessDayStartHour { get; set; } = 6;
    public string TimeZoneId { get; set; } = "Asia/Ho_Chi_Minh";

    /// <summary>Thông tin in trên đầu mọi biểu mẫu.</summary>
    public string Name { get; set; } = "KHÁCH SẠN THANH ĐA";
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string TaxId { get; set; } = string.Empty;
}
