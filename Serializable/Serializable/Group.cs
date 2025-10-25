using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Serializable
{
    [DataContract]
    [Serializable]
    public class Group
    {
        public Group() { }

        public Group(int name) 
        {
            Name = name;
        }

        public int Name { get; set; }

        public override string ToString ()
        {
            return $"Name: {Name }";
        }

    }
}
