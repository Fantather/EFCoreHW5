using System;
using System.Linq;
using HW5;
using HW5.Models;
using Microsoft.EntityFrameworkCore;

class Program
{
    static void Main()
    {
        using (var db = new AcademyContext())
        {
            if (!db.Faculties.Any())
            {
                var fac1 = new Faculty { Name = "Computer Science" };
                var fac2 = new Faculty { Name = "Факультет 1" };

                db.Faculties.AddRange(fac1, fac2);

                var dep1 = new Department { Name = "Software Development", Building = 1, Financing = 200000m, Faculty = fac1 };
                var dep2 = new Department { Name = "Кафедра 1", Building = 2, Financing = 50000m, Faculty = fac2 };

                db.Departments.AddRange(dep1, dep2);

                var groupD221 = new Group { Name = "D221", Year = 3, Department = dep1 };
                var group1 = new Group { Name = "Группа 1", Year = 5, Department = dep1 };

                db.Groups.AddRange(groupD221, group1);

                var student1 = new Student { Name = "Студент 1", Surname = "Фамилия 1", Rating = 4 };
                var student2 = new Student { Name = "Студент 2", Surname = "Фамилия 2", Rating = 5 };

                db.Students.AddRange(student1, student2);

                db.GroupsStudents.AddRange(
                    new GroupStudent { Group = groupD221, Student = student1 },
                    new GroupStudent { Group = group1, Student = student2 }
                );

                var teacher1 = new Teacher { Name = "Преподаватель 1", Surname = "Фамилия 1", IsProfessor = true, Salary = 30000m };
                var teacher2 = new Teacher { Name = "Преподаватель 2", Surname = "Фамилия 2", IsProfessor = false, Salary = 15000m };

                db.Teachers.AddRange(teacher1, teacher2);

                var subject1 = new Subject { Name = "Дисциплина 1" };
                var subject2 = new Subject { Name = "Дисциплина 2" };

                db.Subjects.AddRange(subject1, subject2);

                var lecture1 = new Lecture { Date = new DateTime(DateTime.Now.Year, 1, 3), Subject = subject1, Teacher = teacher1 };
                var lecture2 = new Lecture { Date = DateTime.Now.AddDays(-2), Subject = subject2, Teacher = teacher2 };

                db.Lectures.AddRange(lecture1, lecture2);

                db.GroupsLectures.AddRange(
                    new GroupLecture { Group = group1, Lecture = lecture1 },
                    new GroupLecture { Group = groupD221, Lecture = lecture2 }
                );

                for (int i = 0; i < 11; i++)
                {
                    var extraLecture = new Lecture { Date = new DateTime(DateTime.Now.Year, 1, 4), Subject = subject1, Teacher = teacher1 };
                    db.Lectures.Add(extraLecture);
                    db.GroupsLectures.Add(new GroupLecture { Group = group1, Lecture = extraLecture });
                }

                var curator1 = new Curator { Name = "Куратор 1", Surname = "Фамилия 1" };
                var curator2 = new Curator { Name = "Куратор 2", Surname = "Фамилия 2" };

                db.Curators.AddRange(curator1, curator2);

                db.GroupsCurators.AddRange(
                    new GroupCurator { Group = groupD221, Curator = curator1 },
                    new GroupCurator { Group = groupD221, Curator = curator2 }
                );

                db.SaveChanges();
            }

            db.Database.ExecuteSqlRaw(@"
                CREATE OR ALTER PROCEDURE GetRichFaculties
                AS
                BEGIN
                    DECLARE @csFinancing MONEY;
                    SELECT @csFinancing = SUM(d.Financing) FROM Departments d JOIN Faculties f ON d.FacultyId = f.Id WHERE f.Name = 'Computer Science';
                    
                    SELECT f.*
                    FROM Faculties f
                    JOIN Departments d ON f.Id = d.FacultyId
                    GROUP BY f.Id, f.Name
                    HAVING SUM(d.Financing) > ISNULL(@csFinancing, 0);
                END");



            var q0 = db.Departments
                .GroupBy(d => d.Building)
                .Where(g => g.Sum(d => d.Financing) > 100000m)
                .Select(g => g.Key)
                .ToList();

            var q1 = db.Groups
                .Where(g => g.Year == 5 && g.Department.Name == "Software Development")
                .Where(g => g.GroupsLectures.Count(gl => gl.Lecture.Date.DayOfYear <= 7) > 10)
                .Select(g => g.Name)
                .ToList();

            var d221Avg = db.Groups
                .Where(g => g.Name == "D221")
                .SelectMany(g => g.GroupsStudents.Select(gs => (double?)gs.Student.Rating))
                .Average() ?? 0.0;

            var q2 = db.Groups
                .Where(g => g.GroupsStudents.Any())
                .Where(g => g.GroupsStudents.Average(gs => (double?)gs.Student.Rating) > d221Avg)
                .Select(g => g.Name)
                .ToList();

            var avgProfSalary = db.Teachers
                .Where(t => t.IsProfessor)
                .Select(t => (decimal?)t.Salary)
                .Average() ?? 0m;

            var q3 = (from t in db.Teachers
                      where t.Salary > avgProfSalary
                      select new { t.Surname, t.Name }).ToList();

            var q4 = db.Groups
                .Where(g => g.GroupsCurators.Count > 1)
                .Select(g => g.Name)
                .ToList();

            var minRating5th = db.Groups
                .Where(g => g.Year == 5 && g.GroupsStudents.Any())
                .Select(g => g.GroupsStudents.Average(gs => (double?)gs.Student.Rating))
                .Min() ?? 0.0;

            var q5 = (from g in db.Groups
                      where g.GroupsStudents.Any() && g.GroupsStudents.Average(gs => (double?)gs.Student.Rating) < minRating5th
                      select g.Name).ToList();

            var q6 = db.Faculties.FromSqlRaw("EXEC GetRichFaculties").ToList();

            var q7 = db.Subjects
                .Select(s => new
                {
                    SubjectName = s.Name,
                    TopTeacher = s.Lectures
                        .GroupBy(l => l.Teacher)
                        .OrderByDescending(g => g.Count())
                        .Select(g => g.Key.Name + " " + g.Key.Surname)
                        .FirstOrDefault()
                }).ToList();

            var q8 = db.Subjects
                .OrderBy(s => s.Lectures.Count)
                .Select(s => s.Name)
                .FirstOrDefault();

            var sdDeptId = db.Departments.Where(d => d.Name == "Software Development").Select(d => d.Id).FirstOrDefault();

            var studentCount = db.GroupsStudents
                .Where(gs => gs.Group.DepartmentId == sdDeptId)
                .Select(gs => gs.StudentId)
                .Distinct()
                .Count();

            var subjectCount = db.GroupsLectures
                .Where(gl => gl.Group.DepartmentId == sdDeptId)
                .Select(gl => gl.Lecture.SubjectId)
                .Distinct()
                .Count();

            db.Database.ExecuteSqlRaw("INSERT INTO Subjects (Name) VALUES ('Test SQL Discipline')");
            db.Database.ExecuteSqlRaw("UPDATE Subjects SET Name = 'Updated SQL Discipline' WHERE Name = 'Test SQL Discipline'");
            db.Database.ExecuteSqlRaw("DELETE FROM Subjects WHERE Name = 'Updated SQL Discipline'");
        }
    }
}