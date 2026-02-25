// See https://aka.ms/new-console-template for more information
using StudentManagement_24_02_2026.Interfaces;
using StudentManagement_24_02_2026.Models;
using StudentManagement_24_02_2026.Services;

namespace StudentManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            IStudentService studentService = new StudentService();

            while (true)
            {
                ShowMenu();  // Menu kept inside Program.cs

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddStudent(studentService);
                        break;

                    case "2":
                        AddMarks(studentService);
                        break;

                    case "3":
                        DisplayStudents(studentService);
                        break;

                    case "4":
                        return;

                    default:
                        Console.WriteLine("Invalid Choice!");
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("\n---- Student Management System ----");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Add Marks");
            Console.WriteLine("3. Display Students");
            Console.WriteLine("4. Exit");
            Console.Write("Enter choice: ");
        }

        static void AddStudent(IStudentService service)
        {
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Age: ");
            int age = int.Parse(Console.ReadLine());

            Console.Write("Enter Roll No: ");
            int roll = int.Parse(Console.ReadLine());

            var student = new Student(name, age, roll);
            service.AddStudent(student);

            Console.WriteLine("Student Added Successfully!");
        }

        static void AddMarks(IStudentService service)
        {
            Console.Write("Enter Roll No: ");
            int roll = int.Parse(Console.ReadLine());

            var student = service.GetStudentByRollNo(roll);

            if (student == null)
            {
                Console.WriteLine("Student Not Found!");
                return;
            }

            Console.Write("Enter Subject: ");
            string subject = Console.ReadLine();

            Console.Write("Enter Marks: ");
            int marks = int.Parse(Console.ReadLine());

            student.AddMarks(subject, marks);
            Console.WriteLine("Marks Added!");
        }

        static void DisplayStudents(IStudentService service)
        {
            var students = service.GetAllStudents();

            foreach (var s in students)
            {
                Console.WriteLine("\n----------------------");
                Console.WriteLine(s.GetDetails());

                foreach (var item in s.MarksDictionary)
                {
                    Console.WriteLine($"{item.Key}: {item.Value}");
                }

                Console.WriteLine($"Average: {s.GetAverage()}");
            }
        }
    }
}
