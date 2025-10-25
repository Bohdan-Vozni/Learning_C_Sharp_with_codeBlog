using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GC_IDisposable
{
    internal class GC_class : IDisposable
    {
        public GC_class() { }

        ~GC_class() { }

        public void Dispose()
        {
            Console.WriteLine("working IDisposable");
            GC.Collect();// можна визвати GC
        }
    }
}
