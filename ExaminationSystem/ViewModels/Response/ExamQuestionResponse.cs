namespace ExaminationSystem.ViewModels.Response
{
    public class ExamQuestionResponse
    {
        public int Id { get; set; }
        public int ExamId { get; set; }

        public int QuestionId { get; set; }

        public int CreatedBy { get; set; }

        public int Grade { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;


    }
}
