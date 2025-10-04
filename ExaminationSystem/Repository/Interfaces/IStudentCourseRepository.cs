using ExaminationSystem.Entities;
using ExaminationSystem.Repository.Implementations;

namespace ExaminationSystem.Repository.Interfaces
{
    public interface IStudentCourseRepository : IGenericRepository<StudentCourse>
    {
        Task<bool> IsEnrolledtoCourse(int StudentId, int CourseId);
    }
}
