using ExaminationSystem.Entities;

namespace ExaminationSystem.ViewModels.Response
{
    public class StudentExamResponse
    {
        public int Id { get; set; }
        public int StudentId { get; set; }

        public int ExamId { get; set; }
    }
}
