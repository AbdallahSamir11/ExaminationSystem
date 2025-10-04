using ExaminationSystem.Entities;
using ExaminationSystem.Entities.Enums;

namespace ExaminationSystem.Dtos.QuestionDtos
{
    public class QuestionUpdateDto
    {
        public int Id { get; set; }

        public string Text { get; set; } = null!;

        public QuestionLevel questionLevel { get; set; }
    }
}
