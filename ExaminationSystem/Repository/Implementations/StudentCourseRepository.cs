using ExaminationSystem.data;
using ExaminationSystem.Entities;
using ExaminationSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Repository.Implementations
{
    public class StudentCourseRepository : GenericRepository<StudentCourse>, IStudentCourseRepository
    {
        private readonly AppDbContext _context;

        public StudentCourseRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> IsEnrolledtoCourse(int StudentId, int CourseId)
        {
            return await _context.StudentCourse.AnyAsync(SC => SC.StudentId== StudentId && SC.CourseId== CourseId);
        }
    }
}
