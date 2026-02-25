using StudentManagement_24_02_2026.Interfaces;
using StudentManagement_24_02_2026.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement_24_02_2026.Services
{
    public class StudentService : IStudentService
    {
        private readonly List<Student> students = new List<Student>();

        public void AddStudent(Student student)
        {
            students.Add(student);
        }

        public Student GetStudentByRollNo(int rollNo)
        {
            return students.FirstOrDefault(s => s.GetRollNo() == rollNo);
        }

        public List<Student> GetAllStudents()
        {
            return students;
        }
    }
}
