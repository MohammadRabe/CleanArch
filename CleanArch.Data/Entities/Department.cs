using CleanArch.Data.Localization;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace CleanArch.Data.Entities;

public class Department : GlobalLocalization
{
    public int Id { get; set; }

    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;

    public int? ManagerId { get; set; }


    [ForeignKey(nameof(ManagerId))]
    [InverseProperty("ManagedDepartment")]
    public Instructor Manager { get; set; }


    [InverseProperty("Department")]
    public ICollection<Student> Students { get; set; } = new List<Student>();

    [InverseProperty("Department")]
    public ICollection<Subject> Subjects { get; set; } = new List<Subject>();


    public ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();

}
