using ExaminationSystem.data;
using ExaminationSystem.Entities;
using ExaminationSystem.Entities.Enums;
using ExaminationSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Repository.Implementations
{
    public class ExamRepository: GenericRepository<Exam> ,IExamRepository
    {
        private readonly AppDbContext _context;

        public ExamRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }


        public async Task<bool> ExistsFinalExamForCourse(int CourseId)
        {
            return await _context.Exams
                        .AnyAsync(E => E.CourseId == CourseId
                    && E.IsDeleted == false
                    && E.ExamType == ExamType.Final);
        }

        public async Task<Exam?> GetExamWithQuestionsandChoices(int ExamId)
        {
           var Exam= await _context.Exams
                .Include(E => E.ExamQuestions)
                .ThenInclude(eq => eq.Question)
                .ThenInclude(q => q.Choices)
                .FirstOrDefaultAsync(e => e.Id == ExamId);

            return Exam;
        }
    }
}
