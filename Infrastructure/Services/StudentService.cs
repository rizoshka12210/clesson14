using System;
using System.Security.Cryptography;
using lesson_14.Domain.Model;

namespace lesson_14.Infrastructure.Services;

public class StudentService
{
    private List<Student> students = new List<Student>();

    public void CreateStudent(Student student)
    {
        students.Add(student);
    }

    public void GetStudents()
    {
        foreach (var student in students)
        {
            Console.WriteLine($"{student.Id} - {student.Name}, Age: {student.Age}");
        }
    }

   public void UpdateStudent(Student student,string name,int age,int id)
    {
        if (student.Id == id)
        {
        student.Name = name;
        student.Age = age;
        }
    }

    public void DeleteStudent(int id)
    {
        students.RemoveAll(x=>x.Id==id);
    }
}