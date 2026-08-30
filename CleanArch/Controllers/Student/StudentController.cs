using CleanArch.Api.Controllers.Base;
using CleanArch.Core.Features.Student_s.Commands.Models;
using CleanArch.Core.Features.Student_s.Queries.Models;
using CleanArch.Data.Dtos;
using CleanArch.Data.Helpers;
using CleanArch.Data.Routing;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CleanArch.Api.Controllers.Student
{
    [ApiController]
    public class StudentController : AppControllerBase
    {

        public StudentController(IMediator mediator) : base(mediator) { }


        [HttpGet(Router.Version1.Student.GetAll)]
        public async Task<IActionResult> GetAllStudents()
        {
            var result = await _mediator.Send(new GetAllStudentsQuery());
            return NewResult(result);
        }


        [HttpGet(Router.Version1.Student.GetById)]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var result = await _mediator.Send(new GetStudentByIdQuery(id, new() { std => std.Department }));
            return NewResult(result);
        }

        [HttpPost(Router.Version1.Student.CreateStudent)]
        public async Task<IActionResult> CreateStudent([FromBody] CreateStudentCommand std)
        {
            var result = await _mediator.Send(std);
            return NewResult(result);
        }

        [HttpPut(Router.Version1.Student.EditStudent)]
        public async Task<IActionResult> EditStudent([FromForm] EditStudentCommand std)
        {
            var result = await _mediator.Send(std);
            return NewResult(result);
        }

        [HttpDelete(Router.Version1.Student.DeleteStudent)]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            return NewResult(await _mediator.Send(new DeleteStudentCommand() { Id=id}));
        }


        //public int PageNumber { get; set; }
        //public int PageSize { get; set; }
        //public bool Order { get; set; }
        //public string OrderBy { get; set; } = string.Empty;
        //public string Search { get; set; } = string.Empty;

        [HttpGet(Router.Version1.Student.Paged)]
        public async Task<IActionResult> GetStudentsPaged
            ( int pageNumber = 1,int pageSize=10,bool order = false,StudentOrdering orderBy=StudentOrdering.StdId,bool desc=false,string? search=null)
        {
            return Ok(await _mediator.Send(new GetStudentsPagedQuery()
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Order = order,
                OrderBy = orderBy,
                Desc = desc,
                Search = search
            }));
        }

    }
}   
