using Hotel.Options;
using Microsoft.Extensions.Options;

namespace Hotel.Infrastructure;

public sealed class BusinessDateProvider
{
    private readonly TimeSpan _businessDayStart;
    private readonly TimeZoneInfo _hotelTimeZone;

    public BusinessDateProvider(IOptions<HotelOptions> options)
    {
        var opt = options.Value;
        var startHour = Math.Clamp(opt.BusinessDayStartHour, 0, 23);
        _businessDayStart = TimeSpan.FromHours(startHour);
        _hotelTimeZone = ResolveTimeZone(opt.TimeZoneId);
    }

    public int BusinessDayStartHour => _businessDayStart.Hours;

    public DateTime GetLocalNow() => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, _hotelTimeZone);

    public DateOnly GetCurrentBusinessDate() => GetBusinessDate(DateTime.UtcNow);

    public DateOnly GetBusinessDate(DateTime utcDateTime)
    {
        var utc = utcDateTime.Kind == DateTimeKind.Utc
            ? utcDateTime
            : DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc);

        var localNow = TimeZoneInfo.ConvertTimeFromUtc(utc, _hotelTimeZone);
        return GetBusinessDateFromLocal(localNow);
    }

    public DateOnly GetBusinessDateFromLocal(DateTime localDateTime)
    {
        var date = localDateTime.TimeOfDay < _businessDayStart
            ? localDateTime.Date.AddDays(-1)
            : localDateTime.Date;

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
