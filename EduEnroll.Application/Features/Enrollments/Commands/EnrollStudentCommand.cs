using MediatR;

namespace EduEnroll.Application.Features.Enrollments.Commands
{
    public class EnrollStudentCommand : IRequest<bool>
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
    }
}