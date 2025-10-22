using System;
using System.Collections.Generic;
using System.Linq;

class Course
{
    public int CourseId { get; set; }
    public string CourseName { get; set; }
}

class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public Course Course { get; set; } 
}

class StudentManager
{
    private List<Student> students = new List<Student>();

    public void AddStudent(Student student)
    {
        students.Add(student);
        Console.WriteLine(" Student added successfully!\n");
    }

    public void ViewStudents()
    {
        if (!students.Any())
        {
            Console.WriteLine("No students found.\n");
            return;
        }

        Console.WriteLine("---- Student List ----");
        foreach (var s in students)
        {
            Console.WriteLine($"ID: {s.Id}, Name: {s.Name}, Age: {s.Age}, Course: {s.Course.CourseName}");
        }
        Console.WriteLine();
    }

    public void UpdateStudent(int id, string newName, int newAge)
    {
        var student = students.FirstOrDefault(s => s.Id == id);
        if (student != null)
        {
            student.Name = newName;
            student.Age = newAge;
            Console.WriteLine("✅ Student updated successfully!\n");
        }
        else
        {
            Console.WriteLine("❌ Student not found.\n");
        }
    }

    public void DeleteStudent(int id)
    {
        var student = students.FirstOrDefault(s => s.Id == id);
        if (student != null)
        {
            students.Remove(student);
            Console.WriteLine(" Student deleted successfully!\n");
        }
        else
        {
            Console.WriteLine(" Student not found.\n");
        }
    }

    public void FindStudentsAboveAge(int age)
    {
        var result = students.Where(s => s.Age > age).ToList();

        Console.WriteLine($"\nStudents above age {age}:");
        foreach (var s in result)
        {
            Console.WriteLine($"{s.Name} ({s.Age} years)");
        }
        Console.WriteLine();
    }

    public void FindStudentsInCourse(string courseName)
    {
        var result = students.Where(s => s.Course.CourseName == courseName).ToList();

        Console.WriteLine($"\nStudents enrolled in {courseName}:");
        foreach (var s in result)
        {
            Console.WriteLine($"{s.Name}, Age: {s.Age}");
        }
        Console.WriteLine();
    }
}

class CourseManager
{
    private List<Course> courses = new List<Course>();

    public void AddCourse(Course course)
    {
        courses.Add(course);
        Console.WriteLine("✅ Course added successfully!\n");
    }

    public void ViewCourses()
    {
        if (!courses.Any())
        {
            Console.WriteLine("No courses available.\n");
            return;
        }

        Console.WriteLine("---- Course List ----");
        foreach (var c in courses)
        {
            Console.WriteLine($"Course ID: {c.CourseId}, Course Name: {c.CourseName}");
        }
        Console.WriteLine();
    }

    public Course GetCourseByName(string name)
    {
        return courses.FirstOrDefault(c => c.CourseName == name);
    }
}

class Program
{
    static void Main()
    {
        CourseManager courseManager = new CourseManager();
        StudentManager studentManager = new StudentManager();

        var course1 = new Course { CourseId = 1, CourseName = "C#" };
        var course2 = new Course { CourseId = 2, CourseName = "JavaScript" };
        var course3 = new Course { CourseId = 3, CourseName = "Python" };
        courseManager.AddCourse(course1);
        courseManager.AddCourse(course2);
        courseManager.AddCourse(course3);

        studentManager.AddStudent(new Student { Id = 1, Name = "Alice", Age = 22, Course = course1 });
        studentManager.AddStudent(new Student { Id = 2, Name = "Bob", Age = 28, Course = course2 });
        studentManager.AddStudent(new Student { Id = 3, Name = "Charlie", Age = 30, Course = course1 });
        studentManager.AddStudent(new Student { Id = 4, Name = "David", Age = 24, Course = course3 });

        studentManager.ViewStudents();
        courseManager.ViewCourses();

        studentManager.UpdateStudent(1, "Alicia", 23);

        studentManager.DeleteStudent(4);

        studentManager.FindStudentsAboveAge(25);
        studentManager.FindStudentsInCourse("C#");
    }
}
