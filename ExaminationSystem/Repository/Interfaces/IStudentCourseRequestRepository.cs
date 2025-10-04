using ExaminationSystem.Entities;

namespace ExaminationSystem.Repository.Interfaces
{
    public interface IStudentCourseRequestRepository : IGenericRepository<StudentCourseRequest>
    {
        Task<bool> HasActiveRequest(int StudentId, int CourseId);
        Task<List<StudentCourseRequest>> GetPendingRequests(int InstructorId);

        Task<StudentCourseRequest?> GetPendingRequest(int RequestId);
    }
}
