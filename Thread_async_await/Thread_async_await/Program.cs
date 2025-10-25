using System.Net.NetworkInformation;
using System.Threading;

namespace Thread_async_await
{
    internal class Program
    {
        public static string path = @"D:\learning_the_С_sharp_language\Learning_code_blog\Thread_async_await\FileInput.txt";

        static async Task DoWorkAsync()
        {
            await Task.Run(() => DoWork());
        }

        static async Task<bool> TestWriteInFileWith_Async(string path) 
        {
            await Task<bool>.Run(() => TestWriteInFileWithForAsync(path));
            return true;
        }

        static void Main(string[] args)
        {
            #region Thread output console

            //Thread thread = new Thread(new ThreadStart(DoWork));
            ////thread.Priority = ThreadPriority.Highest;
            //thread.Start();


            //Thread threadWithParams = new Thread(new ParameterizedThreadStart(DoWorkWithParams));
            //threadWithParams.Start(12);

            //for (int i = 0; i < 100; i++)
            //{
            //    Console.WriteLine("Main");
            //}
            #endregion

            #region Thread input in file and at the same time read from console

            //Thread threadFile = new Thread(new ParameterizedThreadStart(TestWriteInFileWitjThread));
            //threadFile.Start(path);

            //var strRead = Console.ReadLine();
            #endregion

            #region Async await output console

            /*DoWorkAsync();

            for (int i = 0; i < 10000; i++)
            {
                Console.WriteLine("Main");
            }*/
            #endregion

            #region Async await  input in file and at the same time read from console

            TestWriteInFileWith_Async(path); // меод з потоком

            //TestWriteInFileWithThread(path); // прорсто метод без потоків 
             var strRead = Console.Read();

            #endregion
        }

        static void DoWork()
        {
            for (int i = 0; i < 10000; i++)
            {
                Console.WriteLine("DoWork");
            }
        }

        static void DoWorkWithParams(object a)
        {
            for (int i = 0; i < 100; i++)
            {
                Console.WriteLine("DoWork: " + a);
            }
        }

        static void TestWriteInFileWithThread(object pathObj)
        {
            var path = pathObj as string; 

            if (path == null) { return; }

            using (StreamWriter sw = new StreamWriter(path: path, append: false))
            {
                Random rand = new Random();

                for (int i = 0; i < 50; i++)
                {
                    var str = "";

                    str += rand.Next();

                    sw.WriteLine(str);
                }
                
            }
        }
        
        static void TestWriteInFileWithForAsync(string path)
        { 
 
            using (StreamWriter sw = new StreamWriter(path: path, append: false))
            {
                Random rand = new Random();
                var str = "";
                for (int i = 0; i < 1000; i++)
                {

                    str += rand.Next();

                    sw.WriteLine(str);
                }
                
            }
            Console.WriteLine("File is wrote");

        }

    }
}
