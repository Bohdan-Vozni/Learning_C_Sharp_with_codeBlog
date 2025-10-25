using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Indexer_yield_IEnumerable
{
    internal class Car
    {
        public string name { get; set; }

        public string number { get; set; }

        public override string ToString()
        {
            return $"Name: {name}  Number: {number}";
        }

    }
}
