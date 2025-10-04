using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Entities
{
    public class ExamQuestion :BaseModel
    {
        public int ExamId { get; set; }
        public Exam Exam { get; set; } = null!;

        public int QuestionId { get; set;}
        public Question Question { get; set; } = null!;

        public int Grade { get; set; }

    }
}
