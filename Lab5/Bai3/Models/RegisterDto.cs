using System.ComponentModel.DataAnnotations;

namespace Bai3.Models
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "Username là bắt buộc.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username phải từ 3-50 ký tự.")]
        [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Username không được chứa ký tự đặc biệt (chỉ cho phép chữ, số và dấu gạch dưới).")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email là bắt buộc.")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password là bắt buộc.")]
        [MinLength(8, ErrorMessage = "Password phải có ít nhất 8 ký tự.")]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$",
            ErrorMessage = "Password phải có ít nhất 1 chữ hoa, 1 số và 1 ký tự đặc biệt.")]
        public string Password { get; set; } = string.Empty;
    }
}
