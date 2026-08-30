using CleanArch.Core.Bases;
using CleanArch.Core.Features.Student_s.Commands.Models;
using CleanArch.Data.Localization;
using CleanArch.Service.Abstract;
using CleanArch.Service.StudentServices;
using MediatR;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArch.Core.Features.Student_s.Commands.Handlers
{
    public class DeleteStudentCommandHandler :StudentHandler, IRequestHandler<DeleteStudentCommand, Response<string>>
    {
        public DeleteStudentCommandHandler(IStudentService stdServ, IStringLocalizer<SharedResource> localizer) : base(stdServ, localizer)
        {
        }

        public async Task<Response<string>> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
        {
            var result = await _studentService.DeleteStudentAsync(request.Id);
            if (!result.IsSuccess)
                return  UnprocessableEntity<string>(new() { result.Errors!});
            return Deleted(result.Data);
        }
    }
}
