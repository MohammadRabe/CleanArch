using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CleanArch.Data.Entities
{
    public class Instructor
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;

        [InverseProperty("Manager")]
        public Department? ManagedDepartment { get; set; }

        public int? SupervisorId { get; set; }

        [ForeignKey(nameof(SupervisorId))]
        public Instructor? Supervisor { get; set; }

        [InverseProperty("Supervisor")]
        public ICollection<Instructor> ManagedInstructors = new List<Instructor>();
        public decimal Salary { get; set; }

        public int DepartmentId { get; set; }

        public Department Department { get; set; }

        [InverseProperty("Instructor")]
        public ICollection<InstructorSubject> InstructorSubjects = new List<InstructorSubject>();

        
    }
}
