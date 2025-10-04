namespace ExaminationSystem.Dtos.ExamDtos
{
    public class ExamResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int? ExamId { get; set; }
    }
}
