using ExaminationSystem.data;
using ExaminationSystem.Entities;
using ExaminationSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Repository.Implementations
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByEmail(string email)
        {
          return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);   
        }

    }
}
