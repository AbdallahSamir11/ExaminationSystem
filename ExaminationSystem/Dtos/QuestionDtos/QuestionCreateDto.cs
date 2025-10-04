using ExaminationSystem.Entities;
using ExaminationSystem.Entities.Enums;

namespace ExaminationSystem.Dtos.QuestionDtos
{
    public class QuestionCreateDto
    {
        public string Text { get; set; } = null!;
        public QuestionLevel questionLevel { get; set; }

    }
}
