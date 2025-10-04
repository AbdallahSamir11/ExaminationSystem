using ExaminationSystem.Entities.Enums;

namespace ExaminationSystem.ViewModels.Response
{
    public class QuestionResponse
    {
        public int Id { get; set; }
        public string Text { get; set; } = null!;
        public QuestionLevel questionLevel { get; set; }
        public int InstructorId { get; set; }
    }
}
