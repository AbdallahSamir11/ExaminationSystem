using ExaminationSystem.Dtos.ChoiceDtos;

namespace ExaminationSystem.Dtos.QuestionDtos
{
    public class TakeQuestionDto
    {
        public int Id { get; set; }
        public string Text { get; set; } = null!;
        public List<TakeChoiceDto> Choices { get; set; } = new();
    }
}
