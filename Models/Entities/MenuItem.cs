namespace Hotel.Models.Entities;

public class MenuItem
{
    public Guid? MenuId { get; set; }
    public string? MenuItemName { get; set; }
    public string? Description { get; set; }
    public string? Url { get; set; }
    public string? ControllerName { get; set; }
    public string? ActionName { get; set; }
    public short? DisplaySequence { get; set; }
    public int? ParentMenuItemId { get; set; }
    public string? SvgPath { get; set; }
    public string? Icon { get; set; }
    public string? UserRole { get; set; }
    public int? ServiceType { get; set; }
    public int? ServiceLevel { get; set; }
    public string? CurrentUser { get; set; }
}
