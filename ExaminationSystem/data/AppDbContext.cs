using ExaminationSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> dbContextOptions) :base(dbContextOptions) 
        { 
        
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Exam>()
                        .HasOne(e => e.Course)
                        .WithMany(c => c.Exams)
                        .HasForeignKey(e => e.CourseId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ExamQuestion>()
                        .HasIndex(eq => new { eq.ExamId, eq.QuestionId })
                        .IsUnique();

            modelBuilder.Entity<StudentCourse>()
                        .HasIndex(sq => new { sq.StudentId, sq.CourseId })
                        .IsUnique();

            modelBuilder.Entity<StudentExam>()
                        .HasIndex(se => new { se.StudentId, se.ExamId })
                        .IsUnique();

            modelBuilder.Entity<User>()
                        .HasIndex(i => i.Email)
                        .IsUnique();

            var cascadeFks = modelBuilder.Model.GetEntityTypes()
                        .SelectMany(t => t.GetForeignKeys())
                        .Where(fk => fk.DeleteBehavior == DeleteBehavior.Cascade && !fk.IsOwnership)
                        .ToList();

            foreach (var fk in cascadeFks)
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }

        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Choice> Choices { get; set; }
        public DbSet<StudentCourse> StudentCourse { get; set; }
        public DbSet<ExamQuestion> ExamQuestions { get; set; }
        public DbSet<StudentExam> StudentExams { get; set; }
        public DbSet<StudentCourseRequest> StudentCourseRequests { get; set; }
        public DbSet<User> Users { get; set; }
        


    }
}
