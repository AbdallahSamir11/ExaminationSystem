using ExaminationSystem.data;
using ExaminationSystem.Entities;
using ExaminationSystem.Entities.Enums;
using ExaminationSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Repository.Implementations
{
    public class StudentCourseRequestRepository : GenericRepository<StudentCourseRequest> , IStudentCourseRequestRepository
    {
        private readonly AppDbContext _context;

        public StudentCourseRequestRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> HasActiveRequest(int StudentId, int CourseId)
        {
            return await _context.StudentCourseRequests.AnyAsync(Sc => Sc.StudentId== StudentId && Sc.CourseId== CourseId && Sc.Status != RequestStatus.Rejected);
        }

        public  async Task<List<StudentCourseRequest>> GetPendingRequests (int InstructorId)
        {
            var instructorCourses = _context.Courses
                    .Where(c => c.InstructorId == InstructorId)
                    .Select(c => c.Id);

            var pendingRequests = await _context.StudentCourseRequests
                    .Where(sc => instructorCourses.Contains(sc.CourseId) && sc.Status == RequestStatus.Pending)
                    .ToListAsync();

            return pendingRequests ;
        }

        public async Task<StudentCourseRequest?> GetPendingRequest(int RequestId)
        {
            var pendingRequest = await _context.StudentCourseRequests
                    .FirstOrDefaultAsync(sc => sc.Id == RequestId && sc.Status == RequestStatus.Pending);

            return pendingRequest;
        }


    }
}
