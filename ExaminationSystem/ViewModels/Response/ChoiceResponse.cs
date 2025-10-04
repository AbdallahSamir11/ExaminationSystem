namespace ExaminationSystem.ViewModels.Response
{
    public class ChoiceResponse
    {
        public int Id { get; set; }

        public string Text { get; set; } = null!;

        public bool IsCorrect { get; set; }

        public int QuestionId { get; set; }
    }
}
