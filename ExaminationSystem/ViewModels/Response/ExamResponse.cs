using ExaminationSystem.Entities.Enums;

namespace ExaminationSystem.ViewModels.Response
{
    public class ExamResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public ExamType ExamType { get; set; }
        public int NumberOfQuestions { get; set; }
        public int CourseId { get; set; }
    }
}
