using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace Serializable
{
    [DataContract]
    [Serializable]
    public class Student
    {
        public Student() { }

        public Student(string name, int age ) 
        {
            Name = name;
            Age = age;
        }

        public Student (string name, int age, Group group)
        {
            Name = name;
            Age = age;
            Group = group;
        }

        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public int Age { get; set; }

        [DataMember]
        public Group Group { get; set; }

        public override string ToString()
        {
            return $"Name: {Name} Age: {Age} Group {Group?.Name ?? -1}";
        }

    }
}
