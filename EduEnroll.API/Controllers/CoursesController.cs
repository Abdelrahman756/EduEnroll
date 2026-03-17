using MediatR;
using Microsoft.AspNetCore.Mvc;
using EduEnroll.Application.Features.Courses.Queries;

namespace EduEnroll.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CoursesController(IMediator mediator) => _mediator = mediator;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            // بنبعت الطلب والميديتور هيدور على الـ Handler اللي فيه الدبر
            var result = await _mediator.Send(new GetCoursesQuery());
            return Ok(result);
        }
    }
}