using System.ComponentModel.DataAnnotations;
using SmartGymBooking.Services;

namespace SmartGymBooking.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập email.")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}

public class RegisterViewModel
{
    internal const string GmailPattern = @"(?=[a-zA-Z0-9.]{6,30}@)[a-zA-Z0-9]+(?:\.[a-zA-Z0-9]+)*@[Gg][Mm][Aa][Ii][Ll]\.[Cc][Oo][Mm]";
    internal const string GmailError = "Nhập địa chỉ @gmail.com có tên hộp thư từ 6 đến 30 ký tự, chỉ gồm chữ cái, chữ số và dấu chấm hợp lệ.";

    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    [StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập email.")]
    [RegularExpression(GmailPattern, ErrorMessage = GmailError)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu.")]
    [Compare(nameof(Password), ErrorMessage = "Mật khẩu xác nhận không khớp.")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [RegularExpression(@"[0-9]{1,11}", ErrorMessage = "Số điện thoại chỉ được chứa tối đa 11 chữ số.")]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập ngày sinh.")]
    [DataType(DataType.Date)]
    [MinimumCustomerAge]
    public DateOnly? DateOfBirth { get; set; }

    [RegularExpression("^(MALE|FEMALE|OTHER)$", ErrorMessage = "Giới tính không hợp lệ.")]
    public string? Gender { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập chiều cao.")]
    [Range(50, 250, ErrorMessage = "Chiều cao phải từ 50 đến 250 cm.")]
    public decimal? Height { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập cân nặng.")]
    [Range(20, 300, ErrorMessage = "Cân nặng phải từ 20 đến 300 kg.")]
    public decimal? Weight { get; set; }
}

public sealed class PastDateAttribute : ValidationAttribute
{
    public PastDateAttribute() => ErrorMessage = "Ngày sinh phải trước ngày hiện tại.";

    public override bool IsValid(object? value) => value == null ||
        value is DateOnly date && date < DateOnly.FromDateTime(DateTime.Today);
}

public sealed class MinimumCustomerAgeAttribute : ValidationAttribute
{
    public MinimumCustomerAgeAttribute() => ErrorMessage = "Khách hàng phải đủ 16 tuổi.";

    public override bool IsValid(object? value) => value == null ||
        value is DateOnly date && date <= DateOnly.FromDateTime(GymTime.Now).AddYears(-16);
}
