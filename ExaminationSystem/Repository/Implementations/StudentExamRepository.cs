using ExaminationSystem.data;
using ExaminationSystem.Entities;
using ExaminationSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Repository.Implementations
{
    public class StudentExamRepository : GenericRepository<StudentExam>, IStudentExamRepository
    {
        private readonly AppDbContext _context;

        public StudentExamRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<StudentExam?> GeStudentExam(int studentId, int examId)
        {
            return await _context.StudentExams.FirstOrDefaultAsync(se => se.StudentId == studentId && se.ExamId == examId);
        }

        public async Task<List<StudentExam>> GeExamGrades(int examId)
        {
            return await _context.StudentExams.Where(se => se.ExamId == examId && se.Grade != null ).ToListAsync();
        }


    }
}
