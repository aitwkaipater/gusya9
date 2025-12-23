using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Group group = new Group { Name = "CS-101" };
        group.AddStudent(new Student { Name = "Ivan" });
        group.AddStudent(new Student { Name = "Anna" });

        group.PrintAllStudents();
    }
}

class Student
{
    public string Name { get; set; }
}

class Group
{
    public string Name { get; set; }
    public List<Student> Students { get; set; }

    public Group()
    {
        Students = new List<Student>();
    }

    public void AddStudent(Student s)
    {
        Students.Add(s);
    }

    public void PrintAllStudents()
    {
        foreach (var s in Students)
            Console.WriteLine(s.Name);
    }
}
