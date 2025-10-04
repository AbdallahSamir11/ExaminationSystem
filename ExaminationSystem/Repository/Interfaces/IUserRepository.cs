using ExaminationSystem.Entities;

namespace ExaminationSystem.Repository.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetUserByEmail(string email);
    }
}
