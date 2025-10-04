namespace ExaminationSystem.Dtos.CourseDtos
{
    public class GetAllCoursesDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? Description { get; set; } = null!;

        public int Hours { get; set; }
    }
}
