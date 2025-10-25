namespace Exceptions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 3;
            int b = 0;
            int c;

            try
            {
                //throw new MyException("My Exeption");
                //throw new Exception();
                c = a / b;
            }
            catch (MyException ex)
            {
                Console.WriteLine("My exception apear");
                Console.WriteLine(ex.Message);
            }
            catch (DivideByZeroException ex) when (a == 2)
            {
                Console.WriteLine("DivideByZeroException apear");
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception apear");
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Finished work");
            }
        }
    }
}
