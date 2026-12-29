using System.Globalization;
using System.Text;
using static Db;   // чтобы писать Students вместо Db.Students

Console.OutputEncoding = Encoding.UTF8;                  // кириллица в консоли
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture; // дробные числа через точку: 21.2

Console.WriteLine("=== Задача 1 ===");

var students = Students.Where(s => s.City == "Душанбе").ToList();

foreach (var student in students)
{
    Console.WriteLine($"{student.Name}");
}

Console.WriteLine("=== Задача 2 ===");

var older = Students.Where(s => s.Age > 22).ToList();

foreach (var student in older)
{
    Console.WriteLine($"{student.Name} — {student.Age}");
}

Console.WriteLine("=== Задача 3 ===");

var titles = Courses.Where(c => c.Price > 1000).Select(c => c.Title).ToList();

foreach (var title in titles)
{
    Console.WriteLine(title);
}

Console.WriteLine("=== Задача 4 ===");

var noPhone = Students.Where(s => s.Phone == null).ToList();

foreach (var student in noPhone)
{
    Console.WriteLine($"{student.Name}");
}

Console.WriteLine("=== Задача 5 ===");

var online = Groups.Where(g => g.IsOnline).ToList();

foreach (var g in online)
{
    Console.WriteLine($"{g.Name} — {g.StartDate:dd.MM.yyyy}");
}

Console.WriteLine("=== Задача 6 ===");

var teachers = Teachers.Select((t, i) => $"{i + 1}. {t.Name}").ToList();

foreach (var teacher in teachers)
{
    Console.WriteLine(teacher);
}

Console.WriteLine("=== Задача 7 ===");

var names = Students.Where(s => s.Name.StartsWith("С")).ToList();

foreach (var student in names)
{
    Console.WriteLine($"{student.Name}");
}

Console.WriteLine("=== Задача 8 ===");

var prices = Courses.Select(c => new { c.Title, PerHour = (double)c.Price / c.Hours }).ToList();

foreach (var course in prices)
{
    Console.WriteLine($"{course.Title}: {course.PerHour:F1} сомони/час");
}

Console.WriteLine("=== Задача 9 ===");

var young = Students.OrderBy(s => s.Age).Take(5).ToList();

foreach (var student in young)
{
    Console.WriteLine($"{student.Name} — {student.Age}");
}

Console.WriteLine("=== Задача 10 ===");

var courses = Courses.OrderByDescending(c => c.Price).ToList();

foreach (var course in courses)
{
    Console.WriteLine($"{course.Title} — {course.Price}");
}

Console.WriteLine("=== Задача 11 ===");

var sorted = Students.Where(s => s.Age >= 22).OrderBy(s => s.City).ThenBy(s => s.Name).ToList();

foreach (var student in sorted)
{
    Console.WriteLine($"{student.City} — {student.Name} — {student.Age}");
}

Console.WriteLine("=== Задача 12 ===");

int page = 3;
int size = 5;

var pageStudents = Students.OrderBy(s => s.Id).Skip((page - 1) * size).Take(size).ToList();

foreach (var student in pageStudents)
{
    Console.WriteLine($"{student.Id}. {student.Name}");
}

Console.WriteLine("=== Задача 13 ===");

var grades = Grades.Where(g => g.StudentId == 3).OrderByDescending(g => g.Score).ToList();

foreach (var grade in grades)
{
    Console.WriteLine($"{grade.Topic}: {grade.Score}");
}

Console.WriteLine("=== Задача 14 ===");

var experience = Teachers.OrderByDescending(t => t.Experience).Select(t => $"{t.Name} ({t.Experience})");

Console.WriteLine(string.Join(", ", experience));

Console.WriteLine("=== Задача 15 ===");

var first = Students.First(s => s.City == "Бохтар");

Console.WriteLine($"{first.Name}, {first.Age}");

Console.WriteLine("=== Задача 16 ===");

var over40 = Students.FirstOrDefault(s => s.Age > 40);

Console.WriteLine(over40?.Name ?? "Не найден");

Console.WriteLine("=== Задача 17 ===");

var course4 = Courses.Single(c => c.Id == 4);
var single = Students.Single(s => s.City == "Истаравшан");

Console.WriteLine(course4.Title);
Console.WriteLine(single.Name);

Console.WriteLine("=== Задача 18 ===");

try
{
    var kulob = Students.Single(s => s.City == "Куляб");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
}

try
{
    var panjakent = Students.Single(s => s.City == "Пенджикент");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
}

Console.WriteLine("=== Задача 19 ===");

var lastGroup = Groups.OrderBy(g => g.StartDate).Last();
var fifth = Students.ElementAt(4);

Console.WriteLine($"{lastGroup.Name} — {lastGroup.StartDate:dd.MM.yyyy}");
Console.WriteLine(fifth.Name);

Console.WriteLine("=== Задача 20 ===");

Console.WriteLine(Students.Any(s => s.Age < 17));
Console.WriteLine(Students.Any(s => s.City == "Истаравшан" && s.Phone == null));

Console.WriteLine("=== Задача 21 ===");

Console.WriteLine(Courses.All(c => c.Price >= 900));
Console.WriteLine(Courses.All(c => c.Hours >= 40));

Console.WriteLine("=== Задача 22 ===");

var cities = Students.Select(s => s.City).ToList();

Console.WriteLine(cities.Contains("Куляб"));
Console.WriteLine(cities.Contains("Пенджикент"));

Console.WriteLine("=== Задача 23 ===");

foreach (var g in Groups)
{
    var hasStudents = Students.Any(s => s.GroupId == g.Id);
    Console.WriteLine($"{g.Name}: {(hasStudents ? "есть студенты" : "пусто")}");
}

Console.WriteLine("=== Задача 24 ===");

Console.WriteLine(Students.Count(s => s.City == "Душанбе"));
Console.WriteLine(Students.Count(s => s.Age < 18));

Console.WriteLine("=== Задача 25 ===");

Console.WriteLine(Courses.Sum(c => c.Price));
Console.WriteLine(Courses.Sum(c => c.Hours));

