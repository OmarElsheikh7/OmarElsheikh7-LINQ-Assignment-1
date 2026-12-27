using LmsLinq;
using LmsLinq.Data;
using LmsLinq.Models;
using System.Reflection;
using static System.Net.WebRequestMethods;

// Pure C# (.NET 10) in-memory LMS — practice LINQ against real-shaped data.
var db = LmsDb.CreateSeeded(seed: 42);


// Q01 method syntax
Console.WriteLine("\n--- Q01 (method syntax) ---");
var today = new DateTime(2026, 3, 15);
var StudentsOfficer1 = db.StudentList
    .Where(student => student.AdmissionDate.Year == 2025
        && (student.User.LastLoginAtUtc == null || student.User.LastLoginAtUtc < today.AddDays(-30)))
    .OrderBy(student => student.User.LastLoginAtUtc)
    .Select(student => new
    {
        student.StudentNumber,
        Fullname = $"{student.User.FirstName + " " + student.User.LastName}",
        LastLogin = student.User.LastLoginAtUtc.HasValue ? student.User.LastLoginAtUtc.Value.ToString("yyyy-MM-dd") : "never"
    });

foreach (var item in StudentsOfficer1)
    Console.WriteLine($"{item.StudentNumber} {item.Fullname} last login: {item.LastLogin}");


// Q01 query syntax
Console.WriteLine("\n--- Q01 (query syntax) ---");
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


// Q02 method syntax
Console.WriteLine("\n--- Q02 (method syntax) ---");
var CourseDesigner = db.CourseModuleList
    .Where(courseMod => courseMod.Course.Code == "CS101")
    .OrderBy(courseMod => courseMod.SortOrder)
    .Take(1)
    .SelectMany(courseMod => courseMod.Lessons)
    .OrderBy(courseMod => courseMod.SortOrder)
    .Select(lesson => new
    {
        lesson.SortOrder,
        lesson.Title,
        Minutes = lesson.EstimatedMinutes
    });

foreach (var item in CourseDesigner)
    Console.WriteLine($"{item.SortOrder} {item.Title}  {item.Minutes}");


// Q02 query syntax
Console.WriteLine("\n--- Q02 (query syntax) ---");

// Q03
Console.WriteLine("\n--- Q03 ---");
var Register = db.SectionList
    .Where(section => section.Term.TermCode == "2026-SPRING"
        && section.Enrollments.Count == 0);
    
foreach(var item in Register)
    Console.WriteLine($"{item.SectionCode}  {item.Course.Title}  (Capacity {item.Capacity})");

// Q04
Console.WriteLine("\n--- Q04 ---");
var HrManager = db.DepartmentList
    .Where(dep => dep.Code == "SE")
    .SelectMany(dep => dep.Instructors)
    .OrderBy(inst => inst.HireDate)
    .Take(5);

foreach (var item in HrManager)
    Console.WriteLine($"{item.HireDate}  {item.User.FirstName} {item.User.LastName},  {item.AcademicTitle}");


// Q05
Console.WriteLine("\n--- Q05 ---");
var StudentApp = db.StudentList
    .Where(student => student.StudentNumber == "S202500108")
    .SelectMany(student => student.Enrollments)
    .Where(enrol => enrol.Section.Term.TermCode == "2026-SPRING")
    .SelectMany(enrol => enrol.Section.MeetingSlots)
    .OrderBy(slot => slot.DayCode)
    .ThenBy(slot => slot.StartTime);

foreach (var slot in StudentApp)
    Console.WriteLine($"{slot.DayCode} {slot.StartTime:HH\\:mm}-{slot.EndTime:HH\\:mm} {slot.Section.Course.Code} {slot.Section.Course.Title} @ {slot.Section.Location}");

// Q06
Console.WriteLine("\n--- Q06 ---");
var instructorDashboard = db.SectionInstructorList
    .Where(Secinstructor => Secinstructor.Instructor.EmployeeNumber == "EMP-2015-1000"
        && Secinstructor.Section.Term.TermCode == "2026-SPRING")
    .Select(Secinstructor => new
    {
        Secinstructor.Section.SectionCode,
        enrolls = Secinstructor.Section.Enrollments.Count,
        Secinstructor.Section.Capacity,
        fill = Secinstructor.Section.Enrollments.Count * 100 / Secinstructor.Section.Capacity,
        waitlist = Secinstructor.Section.Enrollments.Count(enrollment => enrollment.EnrollmentStatus.Code == "WAITLIST")
    })
    .OrderByDescending(Secinstructor => Secinstructor.fill);

foreach (var item in instructorDashboard)
    Console.WriteLine($"{item.SectionCode}  {item.enrolls}/{item.Capacity}  ({item.fill}%) waitlist {item.waitlist}");


// Q07
Console.WriteLine("\n--- Q07 ---");
var cfo = db.PaymentMethodList
    .Select(pay => new
    {
        pay.Name,
        amount = pay.Payments.Sum(p => p.Amount),
        max = pay.Payments.Max(p => p.Amount)
    })
    .OrderByDescending(pay => pay.amount);

foreach (var item in cfo)
    Console.WriteLine($"{item.Name} {item.amount:N0} EGP largest {item.max:N0}");


// Q08
Console.WriteLine("\n--- Q08 ---");
var DeptSched = db.InstructorList
    .Where(inst => !inst.SectionAssignments
            .Any(sec => sec.Section.Term.TermCode == "2026-SPRING"));

foreach (var item in DeptSched)
    Console.WriteLine($"{item.Department.Code} {item.User.FirstName} {item.User.LastName} ({item.AcademicTitle})");

// Q09
Console.WriteLine("\n--- Q09 ---");
var SearchPage = db.CourseList
    .Where(course => course.Title.Contains("data", StringComparison.OrdinalIgnoreCase))
    .Concat<object>(db.ProgramList.Where(program => program.Name.Contains("data", StringComparison.OrdinalIgnoreCase)))
    .Concat(db.DepartmentList.Where(dep => dep.Name.Contains("data", StringComparison.OrdinalIgnoreCase)));

Console.WriteLine($"{SearchPage.Count()} results; Courses tab:");
foreach (var item in SearchPage.OfType<Course>())
    Console.WriteLine($"{item.Code} {item.Title}");

// Q10
Console.WriteLine("\n--- Q10 ---");
var WaitlistPromote = db.SectionList
    .Where(section => section.Term.TermCode == "2026-SPRING"
        && section.Enrollments.Count(enrol => enrol.EnrollmentStatus.Code == "ENROLLED") < section.Capacity)
    .Select(section => new
    {
        section.SectionCode,
        enrols = section.Enrollments
        .Where(enrol => enrol.EnrollmentStatus.Code == "WAITLIST")
        .OrderBy(enrollment => enrollment.WaitlistPosition)
        .FirstOrDefault()

    })
    .Where(section => section.enrols != null);

foreach (var item in WaitlistPromote)
    Console.WriteLine($"{item.SectionCode}: promote {item.enrols!.Student.StudentNumber} (waitlist #{item.enrols.WaitlistPosition})");

// Q11
Console.WriteLine("\n--- Q11 ---");
int page = 2, size = 10;
var pageData = db.EnrollmentList
    .Where(enroll => enroll.Section.SectionCode == "CS101-T6-S1" 
        && enroll.EnrollmentStatus.Code == "ENROLLED")
    .Skip(page - 1 * size)
    .Take(size);

foreach (var item in pageData)
    Console.Write($" {item.Student.User.LastName}, {item.Student.User.FirstName} |");

Console.WriteLine();


// Q12
Console.WriteLine("\n--- Q12 ---");
var StudentAccount = db.InvoiceList
    .Where(inv => inv.InvoiceNumber == "INV-2026-SPRING-S202100014");


foreach (var item in StudentAccount)
{
    foreach (var line in item.Items)
        Console.WriteLine($"{line.Description}              {line.LineAmount}");
    Console.WriteLine($"Total {item.TotalAmount} Paid {item.PaidAmount} Remaining {item.TotalAmount - item.PaidAmount}");
}

// Q13
Console.WriteLine("\n--- Q13 ---");
var Automation = db.StudentList
    .Where(student => student.Invoices.Any(inv => inv.TotalAmount > inv.PaidAmount))
    .OrderBy(student => student.User.Email)
    .Distinct()
    .Chunk(100);

foreach (var item in Automation)
    Console.WriteLine($"batch of {item.Length}: {item[0].User.Email} .. {item[item.Length - 1].User.Email}");

// Q14
Console.WriteLine("\n--- Q14 ---");
