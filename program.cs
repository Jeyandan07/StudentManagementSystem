using System;
using System.Collections.Generic;

class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
}

class Program
{
    static List<Student> students = new List<Student>();

    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\n--- Student Management System ---");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. View Students");
            Console.WriteLine("3. Exit");
            Console.Write("Enter your choice: ");

            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    AddStudent();
                    break;

                case 2:
                    ViewStudents();
                    break;

                case 3:
                    Console.WriteLine("Exiting Program...");
                    return;

                default:
                    Console.WriteLine("Invalid Choice!");
                    break;
            }
        }
    }

    static void AddStudent()
    {
        Student student = new Student();

        Console.Write("Enter Student ID: ");
        student.Id = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Student Name: ");
        student.Name = Console.ReadLine();

        Console.Write("Enter Student Age: ");
        student.Age = Convert.ToInt32(Console.ReadLine());

        students.Add(student);

        Console.WriteLine("Student Added Successfully!");
    }

    static void ViewStudents()
    {
        Console.WriteLine("\n--- Student List ---");

        if (students.Count == 0)
        {
            Console.WriteLine("No students found.");
            return;
        }

        foreach (Student student in students)
        {
            Console.WriteLine($"ID: {student.Id}, Name: {student.Name}, Age: {student.Age}");
        }
    }
}