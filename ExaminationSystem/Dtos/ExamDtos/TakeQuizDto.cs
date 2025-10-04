using ExaminationSystem.Dtos.QuestionDtos;

namespace ExaminationSystem.Dtos.ExamDtos
{
    public class TakeQuizDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public List<TakeQuestionDto> Questions { get; set; } = new();
    }
}
