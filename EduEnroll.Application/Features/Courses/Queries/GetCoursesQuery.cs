using EduEnroll.Domain;
using MediatR;
using System.Collections.Generic;

namespace EduEnroll.Application.Features.Courses.Queries
{
    public class GetCoursesQuery : IRequest<IEnumerable<Course>>
    {
    }
}