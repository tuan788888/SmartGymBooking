using System.ComponentModel.DataAnnotations;

namespace SmartGymBooking.ViewModels;

public class CustomerProfileViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    [StringLength(150, ErrorMessage = "Họ tên không được dài quá 150 ký tự.")]
    public string FullName { get; set; } = string.Empty;

    [Range(50, 250, ErrorMessage = "Chiều cao phải từ 50 đến 250 cm.")]
    public decimal? Height { get; set; }

    [Range(20, 300, ErrorMessage = "Cân nặng phải từ 20 đến 300 kg.")]
    public decimal? Weight { get; set; }

    public decimal? Bmi => Height is >= 50 and <= 250 && Weight is >= 20 and <= 300
        ? Weight / (Height / 100m * (Height / 100m))
        : null;
}
