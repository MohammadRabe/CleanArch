using CleanArch.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CleanArch.Infrastructure.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();

    public DbSet<Subject> Subjects => Set<Subject>();

    public DbSet<Department> Departments => Set<Department>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);


        modelBuilder.Entity<Student>(entity =>
        {
            entity.Property(student => student.Email).HasMaxLength(256).IsRequired();
            entity.HasIndex(student => student.Email).IsUnique();

            entity.HasOne(student => student.Department)
                .WithMany(department => department.Students)
                .HasForeignKey(student => student.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(student => student.StudentSubjects)
                .WithOne(stdSub => stdSub.Student);
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.Property(subject => subject.Code).HasMaxLength(20).IsRequired();
            entity.HasIndex(subject => subject.Code).IsUnique();

            entity.HasOne(subject => subject.Department)
                .WithMany(department => department.Subjects)
                .HasForeignKey(subject => subject.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(student => student.StudentSubjects)
                .WithOne(stdSub => stdSub.Subject);
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasOne(d => d.Manager)
            .WithOne(i => i.ManagedDepartment)
            .HasForeignKey<Department>(d => d.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);

            entity.Property(department => department.NameAr).HasMaxLength(150).IsRequired();
            entity.Property(department => department.NameEn).HasMaxLength(150).IsRequired();
            entity.HasIndex(department => department.NameAr).IsUnique();
            entity.HasIndex(department => department.NameEn).IsUnique();
        });
    

        modelBuilder.Entity<Instructor>()
            .HasOne(i => i.Department)
            .WithMany(d => d.Instructors)
            .HasForeignKey(i => i.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<StudentSubject>()
            .HasKey(stdSub => new {stdSub.StudentId, stdSub.SubjectId});
    }
}
