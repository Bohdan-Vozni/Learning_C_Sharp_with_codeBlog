using System.Runtime.InteropServices.Marshalling;

namespace Anonymys_Method_Lambda_Expressions
{
    internal class Program
    {
        public delegate int MyHandler(int i);

        static void Main(string[] args)
        {
            var lesson = new Lesson("Programing C#");

            lesson.Started += (sender, date) =>
            {
                Console.WriteLine(sender);
                Console.WriteLine(date);
            };

            lesson.Start();


            var list = new List<int>();

            for (int i = 0; i < 10; i++)
            {
                list.Add(i);
            }

            var res = list.Aggregate((x, y) => x + y);
            //Console.WriteLine(res);

            var result1 = Agr(list, delegate (int i)
            {
                var r = i * i;
                Console.WriteLine("result: " + r);
                return r;
            });

            var result2 = Agr(list, Method); 

            var result3 = Agr(list, x => x * x * x);

            #region Anonymys Method
            if (int.TryParse(Console.ReadLine(), out int result))
            {
                

               
                MyHandler handler = delegate (int i)
                { 
                    var r = i * i;
                    Console.WriteLine(r);
                    return i;
                };

                

               //handler += Method;

                handler?.Invoke(result);

                MyHandler lambdaHandler = (i) => //i * i;
                {
                    var r = i * i;
                    Console.WriteLine(r);
                    return r;
                };

                lambdaHandler?.Invoke(result);
               
            }
            #endregion
        }

        static int Agr (List<int> list, MyHandler handler)
        {
            int result = 0;

            foreach (var item in list)
            {
                result += handler(item);
            }

            return result;
        }

        static int Method (int i )
        {
            var r = i * i * i;
            Console.WriteLine(r);
            return r;
        }
    }
}
