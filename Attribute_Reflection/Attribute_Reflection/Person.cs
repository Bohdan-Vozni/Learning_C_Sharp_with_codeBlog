using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Attribute_Reflection
{
    [Geo("Людина",18)]
    internal class Person
    {
        public Person() { } 
        public Person(int id , int age, string name) 
        {
            this.Age = age;
            this.Name = name;
            this.Id = id;
        }

        [Geo("Людина", 19)]
        public int Id { get; set; }

        [Geo("Людина", 20)]
        public int Age { get; set; }

        public string Name { get; set; }

        public void GetFullInfo()
        {
        
        }

    }
}
