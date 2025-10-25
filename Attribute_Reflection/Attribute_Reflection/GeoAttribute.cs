using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Attribute_Reflection
{
    internal class GeoAttribute : Attribute
    {
        public string Name { get; set; }

        public int Age { get; set; }

        public GeoAttribute() { }

        public GeoAttribute(string name, int age)
        {
            // Провіряти дані 
            this.Name = name;
            this.Age = age;
        }

        public override string ToString()
        {
            return $"Name: {Name}  Age {Age}";
        }
    }
}
