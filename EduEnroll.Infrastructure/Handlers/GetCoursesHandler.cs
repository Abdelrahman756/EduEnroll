using Dapper;
using EduEnroll.Application.Features.Courses.Queries;
using EduEnroll.Domain;
using EduEnroll.Domain;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace EduEnroll.Infrastructure.Handlers
{
    public class GetCoursesHandler : IRequestHandler<GetCoursesQuery, IEnumerable<Course>>
    {
        private readonly IConfiguration _configuration;

        public GetCoursesHandler(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<IEnumerable<Course>> Handle(GetCoursesQuery request, CancellationToken cancellationToken)
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (IDbConnection db = new SqlConnection(connectionString))
            {
                // الـ SQL اللي بيحسب عدد المسجلين (EnrolledCount) لكل كورس
                var sql = @"
                    SELECT 
                        c.Id, c.Title, c.MaxCapacity, c.StartDate, c.EndDate,
                        COUNT(e.Id) AS EnrolledCount
                    FROM Courses c
                    LEFT JOIN Enrollments e ON c.Id = e.CourseId
                    GROUP BY c.Id, c.Title, c.MaxCapacity, c.StartDate, c.EndDate";

                return await db.QueryAsync<Course>(sql);
            }
        }
    }
}