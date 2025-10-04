namespace ExaminationSystem.ViewModels.ChoiceViewModels
{
    public class ChoiceCreateViewModel
    {
        public string Text { get; set; } = null!;

        public bool IsCorrect { get; set; }

        public int QuestionId { get; set; }
    }
}
