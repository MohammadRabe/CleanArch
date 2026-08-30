using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CleanArch.Data.Entities
{
    public class InstructorSubject
    {
        [Key]
        public int InstructorId { get; set; }

        [ForeignKey(nameof(InstructorId))]
        [InverseProperty("InstructorSubjects")]
        public Instructor Instructor {  get; set; }


        [Key]
        public int SubjectId { get; set; }

        [ForeignKey(nameof(SubjectId))]
        [InverseProperty("InstructorSubjects")]
        public Subject Subject {  get; set; }

    }
}
