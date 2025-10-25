using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Base_Class_Object
{
    internal class Point
    {
        public int x { get; set; } = 5;

        public override bool Equals(object? obj)
        {
            if (obj is Point point)
            {
                return x == point.x ;
            }
            return false;
        }

        public override string ToString()
        {
            return x.ToString();
        }
    }
}
