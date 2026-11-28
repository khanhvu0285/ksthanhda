using System.ComponentModel.DataAnnotations;
using Hotel.Common;

namespace Hotel.Models.ViewModels.AdminUsers;

public class UserEditViewModel
{
    [Required]
    [Display(Name = "Tên đăng nhập")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn vai trò.")]
    [Display(Name = "Vai trò")]
    public string RoleName { get; set; } = Roles.Receptionist;

    [Display(Name = "Trạng thái hoạt động")]
    public int Status { get; set; } = UserAccountStatuses.Active;

    public IReadOnlyList<SelectOptionItem> AvailableRoles { get; set; } = [];
}
