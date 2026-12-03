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

    [StringLength(120, ErrorMessage = "Họ tên tối đa 120 ký tự.")]
    [Display(Name = "Họ và tên")]
    public string? HoTen { get; set; }

    [StringLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự.")]
    [Display(Name = "Số điện thoại")]
    public string? SoDienThoai { get; set; }

    [StringLength(150, ErrorMessage = "Email tối đa 150 ký tự.")]
    [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [StringLength(30, ErrorMessage = "Số CCCD/giấy tờ tối đa 30 ký tự.")]
    [Display(Name = "Số CCCD / Giấy tờ")]
    public string? SoGiayTo { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Ngày sinh")]
    public DateTime? NgaySinh { get; set; }

    [Display(Name = "Giới tính")]
    public int? GioiTinh { get; set; }

    [Display(Name = "Địa chỉ")]
    public string? DiaChi { get; set; }

    [StringLength(500, ErrorMessage = "Ghi chú tối đa 500 ký tự.")]
    [Display(Name = "Ghi chú")]
    public string? GhiChu { get; set; }

    public IReadOnlyList<SelectOptionItem> AvailableRoles { get; set; } = [];
}
