using Microsoft.EntityFrameworkCore;
using src.Models;

namespace src.Data
{
    public class DataContext(DbContextOptions opt) : DbContext(opt)
    {
        public DbSet<Team> Teams { get; set; } = null!;
        public DbSet<QuizPage> Pages { get; set; } = null!;
        public DbSet<Quiz> Quizes { get; set; } = null!;
    }
}
