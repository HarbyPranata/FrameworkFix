using System.ComponentModel.DataAnnotations;

namespace IntegratedTransportSystem.ViewModels
{
    public class ForgotPasswordVM
    {
        [Required(ErrorMessage = "Email wajib diisi.")]
        [EmailAddress(
            ErrorMessage = "Format email tidak valid.")]
        [Display(Name = "Email")]
        public string Email { get; set; }
            = string.Empty;
    }
}