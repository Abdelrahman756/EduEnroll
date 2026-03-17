using EduEnroll.Application.Features.Enrollments.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduEnroll.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public EnrollmentsController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        public async Task<IActionResult> Enroll([FromBody] EnrollStudentCommand command)
        {
            var result = await _mediator.Send(command);
            if (!result) return BadRequest("Enrollment failed (Course full or invalid IDs)");
            return Ok("Student enrolled successfully");
        }
    }
}