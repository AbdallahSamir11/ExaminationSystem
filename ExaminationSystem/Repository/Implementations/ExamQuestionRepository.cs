using ExaminationSystem.data;
using ExaminationSystem.Entities;
using ExaminationSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Repository.Implementations
{
    public class ExamQuestionRepository : GenericRepository<ExamQuestion>, IExamQuestionRepository
    {
        private readonly AppDbContext _context;

        public ExamQuestionRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<int> GetQuestionCountForExam(int examId)
        {
            return await _context.ExamQuestions.CountAsync(eq => eq.ExamId == examId);
        }

        public async Task<bool> HasExceededQuestionLimit(int examId)
        {
            var exam = await _context.Exams
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == examId);

            var questionCount = await GetQuestionCountForExam(examId);

            return questionCount >= exam.NumberOfQuestions;
        }

        public async Task<bool> IsQuestionAssignedToExam(int examId, int questionId)
        {
            return await _context.ExamQuestions
                .AnyAsync(eq => eq.ExamId == examId && eq.QuestionId == questionId );
        }

        public async Task<ExamQuestion?> GetExamQuestionbyId(int examId, int questionId)
        {
            return await _context.ExamQuestions.FirstOrDefaultAsync(EQ => EQ.ExamId == examId && EQ.QuestionId == questionId);
        }



    }
}
