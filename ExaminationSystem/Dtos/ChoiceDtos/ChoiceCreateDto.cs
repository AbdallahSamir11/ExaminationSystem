namespace ExaminationSystem.Dtos.ChoiceDtos
{
    public class ChoiceCreateDto
    {
        public string Text { get; set; } = null!;

        public bool IsCorrect { get; set; }

        public int QuestionId { get; set; }
    }
}
