using ExaminationSystem.Entities;

namespace ExaminationSystem.Repository.Interfaces
{
    public interface IExamRepository : IGenericRepository<Exam>
    {
        Task<bool> ExistsFinalExamForCourse(int CourseId);

        Task<Exam?> GetExamWithQuestionsandChoices(int ExamId);

    }
}
