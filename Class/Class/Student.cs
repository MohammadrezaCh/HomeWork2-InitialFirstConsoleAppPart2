using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class
{
    public class Student
    {
        public Student(string name, int age)
        {
            _name = name;
            _age = age;
        }
        private string _name;
        private int _age;
        public string Name { get { return _name; } set { _name = value; } }
        public int Age { get { return _age; } set { _age = value; } }
        public void Introduce()
        {
            Console.WriteLine($"Hello , my name is {Name} and I am {Age} years old");
        }
    }
}
