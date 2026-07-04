using System.ComponentModel.DataAnnotations;

namespace IntegratedTransportSystem.ViewModels
{
    public class ResetPasswordVM
    {
        [Required]
        public string Email { get; set; }
            = string.Empty;

        [Required]
        public string Token { get; set; }
            = string.Empty;

        [Required(
            ErrorMessage = "Password baru wajib diisi.")]
        [StringLength(
            100,
            MinimumLength = 8,
            ErrorMessage =
                "Password minimal 8 karakter.")]
        [DataType(DataType.Password)]
        [Display(Name = "Password Baru")]
        public string Password { get; set; }
            = string.Empty;

        [Required(
            ErrorMessage =
                "Konfirmasi password wajib diisi.")]
        [DataType(DataType.Password)]
        [Compare(
            "Password",
            ErrorMessage =
                "Konfirmasi password tidak sama.")]
        [Display(Name = "Konfirmasi Password")]
        public string ConfirmPassword { get; set; }
            = string.Empty;
    }
}