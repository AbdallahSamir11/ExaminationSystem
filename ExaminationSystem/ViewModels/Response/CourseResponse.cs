namespace ExaminationSystem.ViewModels.Response
{
    public class CourseResponse
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? Description { get; set; } = null!;

        public int Hours { get; set; }

        public int InstructorId { get; set; }
    }
}
