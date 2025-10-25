using System.Net.WebSockets;

namespace GC_IDisposable
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine( GC.GetTotalMemory(false) );

            for( int i = 0; i < 1000000; i++ )
            {
                var obj = (object)i;
                int j = (int)obj; 
            }

            Console.WriteLine( GC.GetTotalMemory(false));

            GC.Collect();

            Console.WriteLine( GC.GetTotalMemory(false));

            using(var a = new GC_class())
            {

            }
        }
    }
}
