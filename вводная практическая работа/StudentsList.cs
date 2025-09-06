using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace вводная_практическая_работа
{
    class StudentsList
    {
        public string Name { get; set; }

        public int Age { get; set; }

        public StudentsList() { }

        public StudentsList(string name, int age)
        {
            Name = name;
            Age = age;
        }

       public override string ToString()
        {
            return $"{Name} - {Age}";
        }
    }
}
