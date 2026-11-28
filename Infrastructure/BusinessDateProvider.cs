using Hotel.Options;
using Microsoft.Extensions.Options;

namespace Hotel.Infrastructure;

public sealed class BusinessDateProvider
{
    private readonly TimeSpan _businessDayStart;
    private readonly TimeZoneInfo _hotelTimeZone;

    public BusinessDateProvider(IOptions<HotelOptions> options)
    {
        var startHour = Math.Clamp(options.Value.BusinessDayStartHour, 0, 23);
        _businessDayStart = TimeSpan.FromHours(startHour);
        _hotelTimeZone = ResolveTimeZone(options.Value.TimeZoneId);
    }

    public DateOnly GetCurrentBusinessDate() => GetBusinessDate(DateTime.UtcNow);

    public DateOnly GetBusinessDate(DateTime utcDateTime)
    {
        var utc = utcDateTime.Kind == DateTimeKind.Utc
            ? utcDateTime
            : DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc);

        var localNow = TimeZoneInfo.ConvertTimeFromUtc(utc, _hotelTimeZone);
        var date = localNow.TimeOfDay < _businessDayStart
            ? localNow.Date.AddDays(-1)
            : localNow.Date;

        return DateOnly.FromDateTime(date);
    }

    private static TimeZoneInfo ResolveTimeZone(string? timeZoneId)
    {
        if (!string.IsNullOrWhiteSpace(timeZoneId))
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById(timeZoneId); }
            catch { }
        }

        try { return TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time"); }
        catch { return TimeZoneInfo.FindSystemTimeZoneById("Asia/Ho_Chi_Minh"); }
    }
}
