namespace Base_Class_Object
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int i = 5;
            int j = 5;


            Console.WriteLine( i.Equals(j) );

            Console.WriteLine( Object.Equals(j, i) );

            var a = new Point();
            var b = new Point();

            Console.WriteLine(a.Equals(b));
            Console.WriteLine(Object.ReferenceEquals(a,b));

           


        }
    }
}
