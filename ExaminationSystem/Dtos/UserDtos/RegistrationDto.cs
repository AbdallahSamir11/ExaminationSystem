using System.ComponentModel.DataAnnotations;

namespace ExaminationSystem.Dtos.UserDtos
{
    public class RegistrationDto
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = null!;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;

        [Required]
        public string UserName { get; set; } = null!;
    }
}
