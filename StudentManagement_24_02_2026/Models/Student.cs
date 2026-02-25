using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement_24_02_2026.Models
{
    public class Student : Person
    {
        private int RollNo; // Encapsulations

        public Dictionary<string, int> MarksDictionary { get; private set; }
        private int[] MarksArray;
        private int markIndex = 0;

        public static string SchoolName = "ABC School";

        public Student(string name, int age, int rollNo) : base(name, age)
        {
            RollNo = rollNo;
            MarksDictionary = new Dictionary<string, int>();
            MarksArray = new int[10];
        }

        public int GetRollNo()
        {
            return RollNo;
        }

        public void AddMarks(string subject, int marks)
        {
            MarksDictionary[subject] = marks;

            if (markIndex < MarksArray.Length)
            {
                MarksArray[markIndex++] = marks;
            }
        }

        public double GetAverage()
        {
            if (markIndex == 0) return 0;

            int sum = 0;
            for (int i = 0; i < markIndex; i++)
            {
                sum += MarksArray[i];
            }

            return (double)sum / markIndex;
        }

        public override string GetDetails() // Polymorphism
        {
            return $"Name: {Name}, Age: {Age}, Roll No: {RollNo}";
        }
    }
}
