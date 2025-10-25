namespace Indexer_yield_IEnumerable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Parking parking = new Parking();

            var car = new List<Car>()
            {
                new Car { name = "Ford", number = "KA0000BR" },
                new Car { name = "BMW", number = "KA0001BR" },
                new Car { name = "Mersedes", number = "KA0002BR" }
            };

            foreach (var item in car)
            {
                parking.AddCar(item);
            }

          

           // parking["KA0000BR"] = null;

            Console.WriteLine( parking[0]?.ToString() ?? "Null" ); 
            Console.WriteLine( parking[1]?.ToString() ?? "Null"); 
            Console.WriteLine( parking[2]?.ToString() ?? "Null"); 
            Console.WriteLine( parking[3]?.ToString() ?? "Null" );


            Console.WriteLine("\n\n");
            foreach (var item in parking)
            {
                Console.WriteLine($"IEnumerable: {item}");
            }

            int sum = 0;
            foreach (int item in parking.GetNulmber()) 
            {
                 sum += item;
            }

            Console.WriteLine($"Count: {sum}");

        }
    }

    public record a { int name = 0; }
}
