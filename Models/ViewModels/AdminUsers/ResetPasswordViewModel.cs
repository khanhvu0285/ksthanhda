using System.ComponentModel.DataAnnotations;

namespace Hotel.Models.ViewModels.AdminUsers;

public class ResetPasswordViewModel
{
    [Required(ErrorMessage = "Tên đăng nhập không hợp lệ.")]
    public string UserName { get; set; } = string.Empty;
}
