using StudentManagement_24_02_2026.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement_24_02_2026.Interfaces
{
    public interface IStudentService
    {
        void AddStudent(Student student);
        Student GetStudentByRollNo(int rollNo);
        List<Student> GetAllStudents();
    }
}
