using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement_24_02_2026.Models
{
    public abstract class Person
    {
        protected string Name;
        protected int Age;

        protected Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public abstract string GetDetails();
    }
}
