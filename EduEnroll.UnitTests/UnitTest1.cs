using Microsoft.EntityFrameworkCore;
using EduEnroll.Application.Features.Enrollments.Commands;
using EduEnroll.Domain;
using EduEnroll.Infrastructure.Data;
using EduEnroll.Infrastructure.Handlers;

namespace EduEnroll.UnitTests
{
    public class EnrollStudentTests
    {
        [Fact]
        public async Task Handle_ShouldThrowException_WhenStudentIsAlreadyEnrolled()
        {
            
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "EduEnrollTestDb")
                .Options;

            using (var context = new AppDbContext(options))
            {
                
                var course = new Course { Id = 1, MaxCapacity = 10, Title = "C# Course" };
                context.Courses.Add(course);
                context.Enrollments.Add(new Enrollment { StudentId = 1, CourseId = 1 });
                context.SaveChanges();

                var handler = new EnrollStudentCommandHandler(context);
                var command = new EnrollStudentCommand { StudentId = 1, CourseId = 1 };

                
                var exception = await Assert.ThrowsAsync<Exception>(() =>
                    handler.Handle(command, CancellationToken.None));

                Assert.Equal("Student is already enrolled in this course.", exception.Message);
            }
        }
    }
}