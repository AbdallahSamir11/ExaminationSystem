using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExaminationSystem.Entities
{
    public class StudentExam : BaseModel
    {
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public int ExamId { get; set;}
        public Exam Exam { get; set; } = null!;

        public decimal? Grade { get; set; }

    }
}
