using System.ComponentModel.DataAnnotations;
using Hotel.Common;
using Hotel.Models.Entities;

namespace Hotel.Models.ViewModels.MenuItems;

public sealed record MenuIconPreset(string Key, string Label, string SvgPath);

public sealed class SidebarMenuNodeViewModel
{
    public Guid MenuId { get; init; }
    public string MenuItemName { get; init; } = string.Empty;
    public string? Url { get; init; }
    public string? ControllerName { get; init; }
    public string? ActionName { get; init; }
    public short DisplaySequence { get; init; }
    public int? ParentMenuItemId { get; init; }
    public int? ServiceType { get; init; }
    public int ServiceLevel { get; init; }
    public string? SvgPath { get; init; }
    public string? Icon { get; init; }
    public string? BadgeText { get; init; }
    public IReadOnlyList<SidebarMenuNodeViewModel> Children { get; init; } = [];
}

public sealed class SidebarMenuViewModel
{
    public IReadOnlyList<SidebarMenuNodeViewModel> Groups { get; init; } = [];
    public string CurrentController { get; init; } = string.Empty;
    public string CurrentAction { get; init; } = string.Empty;
    public string CurrentPath { get; init; } = string.Empty;
    public string CurrentUserName { get; init; } = string.Empty;
    public bool CanSaveGlobalOrder { get; init; }
}

public class MenuItemSaveViewModel
{
    public Guid? MenuId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên menu.")]
    [StringLength(100, ErrorMessage = "Tên menu tối đa 100 ký tự.")]
    [Display(Name = "Tên menu")]
    public string MenuItemName { get; set; } = string.Empty;

    [StringLength(250, ErrorMessage = "Mô tả tối đa 250 ký tự.")]
    [Display(Name = "Mô tả")]
    public string? Description { get; set; }

    [StringLength(200, ErrorMessage = "Đường dẫn tối đa 200 ký tự.")]
    [Display(Name = "Đường dẫn (URL)")]
    public string? Url { get; set; }

    [StringLength(50, ErrorMessage = "Tên bộ điều khiển tối đa 50 ký tự.")]
    [Display(Name = "Bộ điều khiển")]
    public string? ControllerName { get; set; }

    [StringLength(50, ErrorMessage = "Tên tác vụ tối đa 50 ký tự.")]
    [Display(Name = "Tác vụ")]
    public string? ActionName { get; set; }

    [Range(0, 9999, ErrorMessage = "Thứ tự hiển thị phải từ 0 đến 9999.")]
    [Display(Name = "Thứ tự hiển thị")]
    public short DisplaySequence { get; set; } = 10;

    [Display(Name = "Thuộc nhóm menu")]
    public int? ParentMenuItemId { get; set; }

    [StringLength(1000, ErrorMessage = "Đường nét SVG tối đa 1000 ký tự.")]
    [Display(Name = "Đường nét SVG")]
    public string? SvgPath { get; set; }

    [StringLength(50, ErrorMessage = "Mã biểu tượng tối đa 50 ký tự.")]
    [Display(Name = "Biểu tượng")]
    public string? Icon { get; set; }

    [Display(Name = "Vai trò được truy cập")]
    public List<string> SelectedRoles { get; set; } = [];

    public string? UserRole { get; set; }

    [Display(Name = "Mã nhóm (ServiceType)")]
    public int? ServiceType { get; set; }

    [Range(1, 3, ErrorMessage = "Cấp menu hợp lệ là 1 hoặc 2.")]
    [Display(Name = "Cấp menu")]
    public int ServiceLevel { get; set; } = 2;
}

public class MenuItemBasicSaveViewModel
{
    [Required(ErrorMessage = "Mã menu không hợp lệ.")]
    public Guid MenuId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên menu.")]
    [StringLength(100, ErrorMessage = "Tên menu tối đa 100 ký tự.")]
    [Display(Name = "Tên menu")]
    public string MenuItemName { get; set; } = string.Empty;

    [Display(Name = "Thuộc nhóm menu")]
    public int? ParentMenuItemId { get; set; }

    [Range(0, 9999, ErrorMessage = "Số thứ tự phải từ 0 đến 9999.")]
    [Display(Name = "Số thứ tự")]
    public short DisplaySequence { get; set; } = 10;

    [StringLength(50, ErrorMessage = "Mã biểu tượng tối đa 50 ký tự.")]
    [Display(Name = "Biểu tượng")]
    public string? Icon { get; set; }
}

public sealed class MenuSettingIndexViewModel
{
    public IReadOnlyList<MenuItem> Items { get; set; } = [];
    public IReadOnlyList<MenuItem> ParentGroups { get; set; } = [];
    public IReadOnlyList<SelectOptionItem> AvailableRoles { get; set; } = [];
    public IReadOnlyList<MenuIconPreset> IconPresets { get; set; } = [];
    public string? TuKhoa { get; set; }
    public int? GroupFilter { get; set; }
    public MenuItemSaveViewModel CreateForm { get; set; } = new();
    public int TotalGroupCount { get; set; }
    public int TotalLeafCount { get; set; }
}
