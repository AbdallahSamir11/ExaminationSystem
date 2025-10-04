using ExaminationSystem.Entities;

namespace ExaminationSystem.Repository.Interfaces
{
    public interface IChoiceRepository : IGenericRepository<Choice>
    {
        Task<Choice?> GetCorrectChoice(int QuestionId);


        Task<Choice?> GetWithQuestionById(int choiceId);


    }
}
