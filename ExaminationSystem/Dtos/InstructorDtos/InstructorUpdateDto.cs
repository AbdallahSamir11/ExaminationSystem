namespace ExaminationSystem.Dtos.InstructorDtos
{
    public class InstructorUpdateDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Phone { get; set; } = null!;
    }
}
