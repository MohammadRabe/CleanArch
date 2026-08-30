using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CleanArch.Data.Entities
{
    public class StudentSubject
    {
        public int StudentId { get; set; }

        [ForeignKey(nameof(StudentId))]
        [InverseProperty("StudentSubjects")]
        public Student Student { get; set; }

        public int SubjectId   { get; set; }

        [ForeignKey(nameof(SubjectId))]
        [InverseProperty("StudentSubjects")]
        public Subject Subject { get; set; }

        public float? Grade { get; set; }
    }
}
