using System.ComponentModel.DataAnnotations;

namespace KotaKing.Api.DTOs
{
    public class UserDTO
    {
        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        public string? StudentNumber { get; set; }
    }
}