namespace ExaminationSystem.Dtos.CourseDtos
{
    public class CourseCreateDto
    {
        public string Title { get; set; } = null!;

        public string? Description { get; set; } = null!;

        public int Hours { get; set; }

    }
}
