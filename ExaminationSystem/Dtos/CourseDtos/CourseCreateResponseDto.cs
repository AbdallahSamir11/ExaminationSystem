namespace ExaminationSystem.Dtos.CourseDtos
{
    public class CourseCreateResponseDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? Description { get; set; } = null!;

        public int Hours { get; set; }

        public int InstructorId { get; set; }
    }
}
