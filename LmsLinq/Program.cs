using LmsLinq;
using LmsLinq.Data;
using LmsLinq.Models;
using System.Reflection;

// Pure C# (.NET 10) in-memory LMS — practice LINQ against real-shaped data.
var db = LmsDb.CreateSeeded(seed: 42);


// gpa > 2


// selectMany => allow projection
// source => studentProfile
// target => ernrollments

var names = db.DepartmentList
    .Where(d => d.Code == "CS")
    .SelectMany(d => d.Courses)
    .SelectMany(c => c.Sections)
    .Where(s => s.Term.TermCode == "2026-SPRING")
    .SelectMany(s => s.Instructors)
    .Select(t => t.Instructor.User.FirstName)
    .Distinct();


// Q01 method syntax
var today = new DateTime(2026, 3, 15);
var StudentsOfficer1 = db.StudentList
    .Where(Student => Student.AdmissionDate.Year == 2025)
    .Where(user => user.User.LastLoginAtUtc == null || (today - user.User.LastLoginAtUtc.Value).TotalDays >= 30)
    .OrderBy(user => user.User.LastLoginAtUtc.HasValue)
    .ThenBy(user => user.User.LastLoginAtUtc)
    .Select(student => new
    {
        student.StudentNumber,
        Fullname = $"{student.User.FirstName + " " + student.User.LastName}",
        LastLogin = student.User.LastLoginAtUtc.HasValue ? student.User.LastLoginAtUtc.Value.ToString("yyyy-MM-dd") : "never"
    });

foreach (var item in StudentsOfficer1)
    Console.WriteLine($"{item.StudentNumber} {item.Fullname} last login: {item.LastLogin}");
Console.WriteLine("=============================================================================");


// Q01 query syntax
var StudentsOfficer2 =
from student in db.StudentList
where student.AdmissionDate.Year == 2025
&& (student.User.LastLoginAtUtc == null || (today - student.User.LastLoginAtUtc.Value).TotalDays >= 30)
orderby student.User.LastLoginAtUtc.HasValue,
student.User.LastLoginAtUtc
select new
{
    student.StudentNumber,
    Fullname = $"{student.User.FirstName + " " + student.User.LastName}",
    LastLogin = student.User.LastLoginAtUtc.HasValue ? student.User.LastLoginAtUtc.Value.ToString("yyyy-MM-dd") : "never"
};

foreach (var item in StudentsOfficer2)
    Console.WriteLine($"{item.StudentNumber} {item.Fullname} last login: {item.LastLogin}");
Console.WriteLine("=============================================================================");


   



