namespace ExaminationSystem.Dtos.UserDtos
{
    public class RegistrationResponseDto
    {
        public int Id { get; set; }

        public string FullName { get; set; } = null!;

        public string Email { get; set; } = null!;
    }
}
