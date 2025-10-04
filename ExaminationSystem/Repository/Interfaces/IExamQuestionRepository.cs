using ExaminationSystem.Entities;

namespace ExaminationSystem.Repository.Interfaces
{
    public interface IExamQuestionRepository : IGenericRepository<ExamQuestion>
    {
        Task<int> GetQuestionCountForExam(int examId);

        Task<bool> HasExceededQuestionLimit(int examId);

        Task<bool> IsQuestionAssignedToExam(int examId, int questionId);

        Task<ExamQuestion?> GetExamQuestionbyId(int examId, int questionId);
    }
}
