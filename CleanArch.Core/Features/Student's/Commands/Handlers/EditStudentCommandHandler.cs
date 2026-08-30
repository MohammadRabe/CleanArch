using CleanArch.Core.Bases;
using CleanArch.Core.Features.Student_s.Commands.Models;
using CleanArch.Data.Entities;
using CleanArch.Data.Localization;
using CleanArch.Service.Abstract;
using CleanArch.Service.StudentServices;
using Mapster;
using MediatR;
using Microsoft.Extensions.Localization;


namespace CleanArch.Core.Features.Student_s.Commands.Handlers
{
    public class EditStudentCommandHandler :StudentHandler, IRequestHandler<EditStudentCommand, Response<Student>>
    {
        public EditStudentCommandHandler(IStudentService stdService, IStringLocalizer<SharedResource> localizer) : base(stdService, localizer)
        {
            
        }
        public async Task<Response<Student>> Handle(EditStudentCommand request, CancellationToken cancellationToken)
        {
            var oldStudent = _studentService.GetStudentById(request.Id,null);
            if (oldStudent == null)
                return NotFound(request.Adapt<Student>(), new() { "The stduent doesn't exist " });
            var result = await _studentService.EditStudentAsync(request.Adapt<Student>());
            return result.IsSuccess? Success(result.Data) : UnprocessableEntity<Student>(new() { result.Errors! });
        }
    }
}
