using System.ComponentModel.DataAnnotations;

namespace IntegratedTransportSystem.ViewModels
{
    public class LoginVM
    {
        [Required(
            ErrorMessage = "Email wajib diisi.")]
        [EmailAddress(
            ErrorMessage = "Format email tidak valid.")]
        [Display(Name = "Email")]
        public string Email { get; set; }
            = string.Empty;

        [Required(
            ErrorMessage = "Password wajib diisi.")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }
            = string.Empty;

        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }
    }
}