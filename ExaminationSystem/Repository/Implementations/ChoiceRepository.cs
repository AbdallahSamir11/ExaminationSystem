using ExaminationSystem.data;
using ExaminationSystem.Dtos.ChoiceDtos;
using ExaminationSystem.Entities;
using ExaminationSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Repository.Implementations
{
    public class ChoiceRepository : GenericRepository<Choice>, IChoiceRepository
    {
        private readonly AppDbContext _context;
        public ChoiceRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Choice?> GetCorrectChoice(int questionId)
        {
            return await _context.Choices
                .FirstOrDefaultAsync(c => c.IsCorrect == true && c.QuestionId == questionId && c.IsDeleted == false);
        }

        //public async Task AddChoiceAndEnsureCorrectness(Choice choice)
        //{
        //    using var transaction = await _context.Database.BeginTransactionAsync();

        //    try
        //    {
        //        if (choice.IsCorrect)
        //        {
        //            var ExistingCorrectChoice = await GetCorrectChoice(choice.QuestionId);
        //            if (ExistingCorrectChoice != null)
        //            {
        //                ExistingCorrectChoice.IsCorrect = false;
        //                await Update(ExistingCorrectChoice);
        //            }
        //        }

        //        choice.CreatedDate = DateTime.Now;

        //        await Add(choice);

        //        await transaction.CommitAsync();


        //    }
        //    catch 
        //    {
        //        await transaction.RollbackAsync();
        //       throw ;
        //    }
        //}

        public async Task<Choice?> GetWithQuestionById(int choiceId)
        {
            return await _context.Choices
                .Include(c => c.Question)
                .FirstOrDefaultAsync(c => c.Id == choiceId && c.IsDeleted == false);
        }

    }
}
