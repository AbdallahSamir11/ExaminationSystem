using ExaminationSystem.data;
using ExaminationSystem.Entities;
using ExaminationSystem.Repository.Interfaces;

namespace ExaminationSystem.Repository.Implementations
{
    public class StudentRepository : GenericRepository<Student> , IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }


    }
}
