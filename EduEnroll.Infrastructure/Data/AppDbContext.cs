using EduEnroll.Domain;
using Microsoft.EntityFrameworkCore;

namespace EduEnroll.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }

        public DbSet<Course> Courses { get; set; }

        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, Name = "Ahmed Developer", Email = "ahmed@test.com", PasswordHash = "123456" }
            );


            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Title = ".NET Core Advanced", MaxCapacity = 2, StartDate = DateTime.Now, EndDate = DateTime.Now.AddMonths(2) },
                new Course { Id = 2, Title = "Clean Architecture", MaxCapacity = 30, StartDate = DateTime.Now, EndDate = DateTime.Now.AddMonths(3) }
            );

        }
    }
}
