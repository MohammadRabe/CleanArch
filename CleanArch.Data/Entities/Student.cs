using CleanArch.Data.Localization;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace CleanArch.Data.Entities;

public class Student : GlobalLocalization
{
    public int Id { get; set; }

    public string FirstNameEn { get; set; } = string.Empty;
    public string FirstNameAr { get; set; } = string.Empty;
    public string LastNameEn { get; set; } = string.Empty;
    public string LastNameAr { get; set; } = string.Empty;


    public string Email { get; set; } = string.Empty;

    public DateOnly DateOfBirth { get; set; }

    public int DepartmentId { get; set; }

    [ForeignKey(nameof(DepartmentId))]
    [InverseProperty("Students")]
    public Department Department { get; set; } = null!;


    [InverseProperty("Student")]
    public ICollection<StudentSubject> StudentSubjects { get; set; } = new List<StudentSubject>();
}
