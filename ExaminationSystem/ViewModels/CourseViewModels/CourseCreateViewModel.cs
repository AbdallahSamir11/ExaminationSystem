namespace ExaminationSystem.ViewModels.CourseViewModels
{
    public class CourseCreateViewModel
    {
        public string Title { get; set; } = null!;

        public string? Description { get; set; } = null!;

        public int Hours { get; set; }

    }
}
