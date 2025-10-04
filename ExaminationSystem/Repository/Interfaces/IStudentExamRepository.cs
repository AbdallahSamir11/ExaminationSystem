using ExaminationSystem.Entities;

namespace ExaminationSystem.Repository.Interfaces
{
    public interface IStudentExamRepository : IGenericRepository<StudentExam>
    {
        Task<StudentExam?> GeStudentExam(int studentId, int examId);

        Task<List<StudentExam>> GeExamGrades(int examId);
    }
}
