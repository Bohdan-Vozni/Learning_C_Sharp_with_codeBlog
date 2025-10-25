using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Globalization;
using System.Reflection;
using System.Runtime.ExceptionServices;

namespace LINQ_work_with_colecions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var products = new List<int>();
            for (int i = 0; i < 100; i++)
            {
                products.Add(i); 
            }

            var result = from p in products
                         where p < 11
                         select p;
            var result2 = products.Where(p => p < 11 &&  p % 2 == 0).OrderByDescending( p => p );

            foreach (var item in result2 )
            {
               // Console.WriteLine(item);
            }

            var colectionProducts = new List<Product>();
            var rnd = new Random();

            for (int i = 0; i < 20; i++)
            {
                colectionProducts.Add(new Product() { Name = $"product {i}", Energy = rnd.Next(10, 12) });
            }

            var Prodacts1 = colectionProducts.Where(p => p.Energy < 300);

            var Prodacts2 = from p in colectionProducts where p.Energy < 200 select p;

            var selectProducts1 = colectionProducts.Where(p => p.Energy < 100).Select(p => p.Energy ).OrderBy(p => p) ;

            var selectProducts2 = colectionProducts
                            .OrderBy(p => p.Energy)
                            .ThenByDescending(p => p.Name);

            var selectProducts3 = from p in colectionProducts where p.Energy < 100 orderby p.Energy select p.Energy;

            colectionProducts.Reverse();

            foreach (var item in selectProducts2)
            {
                 Console.WriteLine(item);
            }

            Console.WriteLine();
            var groupProducts1 = colectionProducts.GroupBy(p => p.Energy);

            foreach (var item in groupProducts1)
            {
                Console.WriteLine( "Key: "+ item.Key);
                foreach(var i in item)
                {
                    Console.WriteLine(i.Energy);
                }
            }

            Console.WriteLine();

            Console.WriteLine(colectionProducts.All(p => p.Energy < 100));
            Console.WriteLine(colectionProducts.Any(p => p.Energy == 100));
            Console.WriteLine(colectionProducts.Contains(colectionProducts[1]));

            var array = new int[] { 1, 2, 3, 4 };
            var array2 = new int[] {3, 4, 5, 6 };

            var union = array.Union(array2);
            var intersect = array.Intersect(array2);
            var exept = array.Except(array2);
            var sum = array.Sum();
            var min = array.Min();
            var max = array.Max();
            var aggragate = array.Aggregate((x, y) => x * y);
            var sum_2 = array.Skip(2).Take(2).Sum();
            var first = array.First();
            var firstOrDefault  = array.FirstOrDefault();
            var last = array.Last();
            var single = array.Single( p => p == 2);
            var elementAt = colectionProducts.ElementAt(0);

            foreach (var item in exept)
            {
                Console.WriteLine(item);
            }
        }
    }
}
