using CleanArch.Core.Features.Student_s.Commands.Models;
using CleanArch.Data.Dtos.Department_s;
using CleanArch.Data.Entities;
using Mapster;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArch.Core.Mapping.Registers.Department_s
{
    public class GetDepartmentByIdRegister : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {

            var newConfig = config
            .NewConfig<Department, GetDepartmentByIdDto>()
            .Map(dest => dest.InstructorsNames, src => src.Instructors.Select(ins => ins.Name))
            .Map(dest => dest.SubjectsNames, src => src.Subjects.Select(ins => ins.NameEn));

        }
    }
}
