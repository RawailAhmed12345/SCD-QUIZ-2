using Microsoft.EntityFrameworkCore;
using SCD_QUIZ_2.Models;

namespace SCD_QUIZ_2.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Question> Questions { get; set; }
        public DbSet<StudentQuiz> StudentQuizzes { get; set; }
    }
}
