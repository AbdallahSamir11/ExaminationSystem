using ExaminationSystem.Entities.Enums;

namespace ExaminationSystem.ViewModels.QuestionViewModels
{
    public class QuestionCreateViewModel
    {
        public string Text { get; set; } = null!;
        public QuestionLevel questionLevel { get; set; }
    }
}
