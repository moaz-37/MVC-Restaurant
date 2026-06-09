using System.ComponentModel.DataAnnotations;

namespace ResturantPL.ViewModel.Account
{
    public class LoginVM
    {
        [Required]
        [EmailAddress]
        public required string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
        public required string Password { get; set; }
        public bool RememberMe { get; set; }
    }
}
