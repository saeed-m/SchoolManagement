using MediatR;
using SchoolManagement.Application.DTOs;
using SchoolManagement.Application.Queries;
using SchoolManagement.Domain.Repositories;

namespace SchoolManagement.Application.Handlers.Queries
{
    public class GetAllStudentsHandler : IRequestHandler<GetAllStudentsQuery, List<StudentDto>>
    {
        private readonly IStudentRepository _studentRepository;

        public GetAllStudentsHandler(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<List<StudentDto>> Handle(GetAllStudentsQuery request, CancellationToken cancellationToken)
        {
            var students = await _studentRepository.GetAllAsync();
            return students.Select(s => new StudentDto(s.Id, s.Name, s.Email)).ToList();
        }
    }
}