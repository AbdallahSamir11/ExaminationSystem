using ExaminationSystem.Entities.Enums;

namespace ExaminationSystem.ViewModels.QuestionViewModels
{
    public class QuestionUpdateViewModel
    {
        public int Id { get; set; }

        public string Text { get; set; } = null!;

        public QuestionLevel questionLevel { get; set; }
    }
}
