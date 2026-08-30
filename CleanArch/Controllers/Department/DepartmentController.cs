using CleanArch.Api.Controllers.Base;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CleanArch.Data.Routing;
using CleanArch.Data.Dtos.Department_s;
using CleanArch.Core.Features.Department_s.Queries.Models;
namespace CleanArch.Api.Controllers.Department
{
    public class DepartmentController : AppControllerBase
    {
        public DepartmentController(IMediator mediator) : base(mediator)
        {
        }
        [HttpGet(Router.Version1.Department.GetById)]
        public async Task<IActionResult> GetDepartmentById(int id,  int pageNumber=1, int pageSize=3)
        {
            return NewResult(await _mediator.Send(new GetDepartmentByIdQuery(id,pageNumber,pageSize)));
        }

       
    }
}
