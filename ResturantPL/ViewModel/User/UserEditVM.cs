using System.ComponentModel.DataAnnotations;

namespace ResturantPL.ViewModel.User
{
    public record UserEditVM(string Id, string? FullName, string? Email, string? UserName, [Required] string Role);
}