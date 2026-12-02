using Hotel.Services;

namespace Hotel.Models.ViewModels.Dashboard;

public sealed record StaticRoomPreviewItem(
    string RoomNumber,
    int Floor,
    string RoomTypeName,
    string DisplayStatus,
    string BadgeCssClass,
    string BorderCssClass,
    string SubNote);

public sealed record StaticAlertPreviewItem(
    string RoomNumber,
    int? Floor,
    string AlertType,
    string Severity,
    string Description,
    string ReportedBy,
    string TimeDisplay);

public sealed class DashboardIndexViewModel
{
    public string UserName { get; set; } = string.Empty;
    public IReadOnlyList<string> UserRoles { get; set; } = [];
    public DataScope Scope { get; set; }
    public DateOnly BusinessDate { get; set; }
    public DateTime GeneratedAtUtc { get; set; }

    public bool CanViewAdminWidgets { get; set; }
    public bool CanViewFrontDeskWidgets { get; set; }
    public bool CanViewHousekeepingWidgets { get; set; }
    public bool CanManageUsers { get; set; }
    public bool CanViewRoomPreview { get; set; }

    // Du lieu mau tinh (Phase 2-5 se thay bang TVF SQL Server)
    public int TotalRooms { get; set; }
    public int VacantOrReadyRooms { get; set; }
    public int OccupiedRooms { get; set; }
    public int WaitingCleanOrCleaningRooms { get; set; }
    public int MaintenanceRooms { get; set; }
    public int TodayCheckIns { get; set; }
    public int TodayCheckOuts { get; set; }
    public decimal TodayRevenueVnd { get; set; }
    public decimal TodayCollectedVnd { get; set; }
    public int UnrequestedInvoiceStayCount { get; set; }
    public int OpenAlertCount { get; set; }

    public IReadOnlyList<StaticRoomPreviewItem> PreviewRooms { get; set; } = [];
    public IReadOnlyList<StaticAlertPreviewItem> PreviewAlerts { get; set; } = [];
}
