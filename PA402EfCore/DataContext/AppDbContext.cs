using Microsoft.EntityFrameworkCore;
using PA402EfCore.DataContext.Entities;

namespace PA402EfCore.DataContext
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Group> Groups { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers {  get; set; }
        public DbSet<TeacherGroup> TeachersGroup { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.\\SqlExpress;Database=PA402AcademyDemo;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
