using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CleanArch.Infrastructure.Migrations;

public partial class SeedSampleData : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Departments",
            columns: new[] { "Id", "Name" },
            values: new object[,] { { 1, "Computer Science" }, { 2, "Business Administration" } });

        migrationBuilder.InsertData(
            table: "Subjects",
            columns: new[] { "Id", "Code", "DepartmentId", "Name" },
            values: new object[,] {
                { 1, "CS101", 1, "Introduction to Programming" },
                { 2, "CS205", 1, "Database Systems" },
                { 3, "BA101", 2, "Principles of Management" }
            });

        migrationBuilder.InsertData(
            table: "Students",
            columns: new[] { "Id", "DateOfBirth", "DepartmentId", "Email", "FirstName", "LastName" },
            values: new object[,] {
                { 1, new DateOnly(2003, 5, 14), 1, "maya.hassan@example.com", "Maya", "Hassan" },
                { 2, new DateOnly(2002, 11, 3), 1, "omar.ali@example.com", "Omar", "Ali" },
                { 3, new DateOnly(2003, 8, 22), 2, "salma.youssef@example.com", "Salma", "Youssef" }
            });

        migrationBuilder.InsertData(
            table: "StudentSubjects",
            columns: new[] { "StudentsId", "SubjectsId" },
            values: new object[,] { { 1, 1 }, { 1, 2 }, { 2, 1 }, { 3, 3 } });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(table: "StudentSubjects", keyColumns: new[] { "StudentsId", "SubjectsId" }, keyValues: new object[] { 1, 1 });
        migrationBuilder.DeleteData(table: "StudentSubjects", keyColumns: new[] { "StudentsId", "SubjectsId" }, keyValues: new object[] { 1, 2 });
        migrationBuilder.DeleteData(table: "StudentSubjects", keyColumns: new[] { "StudentsId", "SubjectsId" }, keyValues: new object[] { 2, 1 });
        migrationBuilder.DeleteData(table: "StudentSubjects", keyColumns: new[] { "StudentsId", "SubjectsId" }, keyValues: new object[] { 3, 3 });
        migrationBuilder.DeleteData(table: "Students", keyColumn: "Id", keyValue: 1);
        migrationBuilder.DeleteData(table: "Students", keyColumn: "Id", keyValue: 2);
        migrationBuilder.DeleteData(table: "Students", keyColumn: "Id", keyValue: 3);
        migrationBuilder.DeleteData(table: "Subjects", keyColumn: "Id", keyValue: 1);
        migrationBuilder.DeleteData(table: "Subjects", keyColumn: "Id", keyValue: 2);
        migrationBuilder.DeleteData(table: "Subjects", keyColumn: "Id", keyValue: 3);
        migrationBuilder.DeleteData(table: "Departments", keyColumn: "Id", keyValue: 1);
        migrationBuilder.DeleteData(table: "Departments", keyColumn: "Id", keyValue: 2);
    }
}
