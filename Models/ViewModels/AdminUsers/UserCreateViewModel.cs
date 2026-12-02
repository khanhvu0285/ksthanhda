using System.ComponentModel.DataAnnotations;
using Hotel.Common;

namespace Hotel.Models.ViewModels.AdminUsers;

public class UserCreateViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập tên tài khoản.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Tên tài khoản phải từ 3 đến 50 ký tự.")]
    [RegularExpression(@"^[a-zA-Z0-9._-]+$", ErrorMessage = "Viết liền không dấu, chỉ gồm chữ, số và các ký tự . _ -")]
    [Display(Name = "Tên tài khoản (tên đăng nhập)")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn vai trò chính.")]
    [Display(Name = "VAI TRÒ CHÍNH")]
    public string RoleName { get; set; } = Roles.Receptionist;

    public IReadOnlyList<SelectOptionItem> AvailableRoles { get; set; } = [];
}
