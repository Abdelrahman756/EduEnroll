using EduEnroll.Application.Features.Enrollments.Commands;
using EduEnroll.Domain;
using EduEnroll.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Data; 

namespace EduEnroll.Infrastructure.Handlers
{
    public class EnrollStudentCommandHandler : IRequestHandler<EnrollStudentCommand, bool>
    {
        private readonly AppDbContext _context;

        public EnrollStudentCommandHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(EnrollStudentCommand request, CancellationToken cancellationToken)
        {
            
            using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

            try
            {
                var course = await _context.Courses
                    .FirstOrDefaultAsync(c => c.Id == request.CourseId, cancellationToken);

                if (course == null)
                    throw new Exception("The requested course is not available.");

                var isAlreadyEnrolled = await _context.Enrollments
                    .AnyAsync(e => e.StudentId == request.StudentId && e.CourseId == request.CourseId, cancellationToken);

                if (isAlreadyEnrolled)
                    throw new Exception("Student is already enrolled in this course.");

                var currentEnrolledCount = await _context.Enrollments
                    .CountAsync(e => e.CourseId == request.CourseId, cancellationToken);

                if (currentEnrolledCount >= course.MaxCapacity)
                    throw new Exception("CourseFull");

                var enrollment = new Enrollment
                {
                    StudentId = request.StudentId,
                    CourseId = request.CourseId,
                    DateEnrolled = DateTime.UtcNow
                };

                _context.Enrollments.Add(enrollment);
                await _context.SaveChangesAsync(cancellationToken);

                
                await transaction.CommitAsync(cancellationToken);

                return true;
            }
            catch (Exception)
            {
                
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}