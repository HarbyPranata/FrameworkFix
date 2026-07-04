using System.ComponentModel.DataAnnotations;

namespace IntegratedTransportSystem.ViewModels
{
    public class RegisterVM
    {
        [Required(ErrorMessage = "Nama lengkap wajib diisi.")]
        [StringLength(100,
            ErrorMessage = "Nama maksimal 100 karakter.")]
        [Display(Name = "Nama Lengkap")]
        public string FullName { get; set; }
            = string.Empty;


        [Required(ErrorMessage = "Email wajib diisi.")]
        [EmailAddress(
            ErrorMessage = "Format email tidak valid.")]
        [Display(Name = "Email")]
        public string Email { get; set; }
            = string.Empty;


        [Required(
            ErrorMessage = "Nomor telepon wajib diisi.")]
        [Phone(
            ErrorMessage = "Format nomor telepon tidak valid.")]
        [Display(Name = "Nomor Telepon")]
        public string PhoneNumber { get; set; }
            = string.Empty;


        [Required(
            ErrorMessage = "Password wajib diisi.")]
        [StringLength(
            100,
            MinimumLength = 8,
            ErrorMessage =
                "Password minimal 8 karakter.")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }
            = string.Empty;


        [Required(
            ErrorMessage = "Konfirmasi password wajib diisi.")]
        [DataType(DataType.Password)]
        [Compare(
            "Password",
            ErrorMessage =
                "Konfirmasi password tidak sama.")]
        [Display(Name = "Konfirmasi Password")]
        public string ConfirmPassword { get; set; }
            = string.Empty;


        [Required(
            ErrorMessage = "Role wajib dipilih.")]
        [Display(Name = "Daftar Sebagai")]
        public string Role { get; set; }
            = string.Empty;
    }
}