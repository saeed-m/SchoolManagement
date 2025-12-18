using MediatR;
using SchoolManagement.Application.DTOs;
using SchoolManagement.Application.Queries;
using SchoolManagement.Domain.Repositories;

namespace SchoolManagement.Application.Handlers.Queries
{
    public class GetStudentByIdHandler : IRequestHandler<GetStudentByIdQuery, StudentDto?>
    {
        private readonly IStudentRepository _studentRepository;

        public GetStudentByIdHandler(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<StudentDto?> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetByIdAsync(request.Id);
            return student == null
                ? null
                : new StudentDto(student.Id, student.Name, student.Email);
        }
    }
}