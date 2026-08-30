using CleanArch.Core.Wrappers;
using CleanArch.Data.Dtos;
using CleanArch.Data.Entities;
using CleanArch.Data.Helpers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArch.Core.Features.Student_s.Queries.Models
{
    public class GetStudentsPagedQuery : IRequest<PagedList<GetStudentsPagenatedDto>>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public bool Order {  get; set; }
        public bool Desc { get; set; }
        public StudentOrdering OrderBy { get; set; } 
        public string? Search { get; set; } 
    }
}
