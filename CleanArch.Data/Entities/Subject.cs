using CleanArch.Data.Localization;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace CleanArch.Data.Entities;

public class Subject : GlobalLocalization
{
    public int Id { get; set; }

    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;
    public int? Period { get; set; }
    public int DepartmentId { get; set; }

    [ForeignKey(nameof(DepartmentId))]

    [InverseProperty("Subjects")]
    public Department Department { get; set; } = null!;

    [InverseProperty("Subject")]
    public ICollection<StudentSubject> StudentSubjects { get; set; } = new List<StudentSubject>();
}
