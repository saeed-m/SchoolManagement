using MediatR;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Application.Commands;
using SchoolManagement.Application.DTOs.SchoolManagement.Application.DTOs;
using SchoolManagement.Application.Queries; // We'll define these next
using System;
using System.Threading.Tasks;

namespace SchoolManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StudentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // POST api/students
        // Create a new student
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateStudentCommand command)
        {
            var studentId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id = studentId }, new { id = studentId });
        }

        // GET api/students/{id}
        // Get student by ID (without enrollments)
        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var student = await _mediator.Send(new GetStudentByIdQuery { Id = id });
            return Ok(student);
        }

        // GET api/students/{id}/details
        // Get student with full enrollment details (courses enrolled)
        [HttpGet("{id:guid}/details")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetStudentDetails(Guid id)
        {
            var studentDetails = await _mediator.Send(new GetStudentDetailsQuery { StudentId = id });
            return Ok(studentDetails);
        }

        // GET api/students
        // Get all students (basic list)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var students = await _mediator.Send(new GetAllStudentsQuery());
            return Ok(students);
        }

        // PUT api/students/{id}
        // Update student name/email
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateStudentCommand command)
        {
            if (id != command.Id)
                return BadRequest("ID in route must match ID in body.");

            await _mediator.Send(command);
            return NoContent();
        }

        // DELETE api/students/{id}
        // Delete a student (careful: consider soft delete in real apps)
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _mediator.Send(new DeleteStudentCommand { Id = id });
            return NoContent();
        }

        // POST api/students/enroll
        // Enroll student in a course
        [HttpPost("enroll")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Enroll([FromBody] EnrollStudentCommand command)
        {
            await _mediator.Send(command);
            return Ok(new { Message = "Student successfully enrolled in course." });
        }

        // DELETE api/students/{studentId}/enrollments/{courseId}
        // Unenroll student from a course
        [HttpDelete("{studentId:guid}/enrollments/{courseId:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Unenroll(Guid studentId, Guid courseId)
        {
            await _mediator.Send(new UnenrollStudentCommand
            {
                StudentId = studentId,
                CourseId = courseId
            });
            return NoContent();
        }
    }
}