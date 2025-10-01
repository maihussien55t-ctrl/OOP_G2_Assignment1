using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_G2_Assignment1.UserDefineDataType
{
    internal struct Person
    {
        public string Name;
        public int Age;

      
        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }
}
