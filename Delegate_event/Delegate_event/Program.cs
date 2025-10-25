using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegate_event
{
    internal class Program
    {
        delegate void output(int i);

        static void Main(string[] args)
        {
            #region Delegete action,func,predicate
            //Action<int> acti;
            //acti = output1;
            //acti.Invoke(100);

            //Func<int, int> fsgd;
            //Predicate<int> predicate;

            //Console.WriteLine();
            //output delegate1 = output1;
            //delegate1 += output2;
            //delegate1 += output3;

            //delegate1(1);
            //delegate1?.Invoke(1);
            #endregion

            var messege = new BatteryMonitor();

            messege.battaryEvent += throwMessege;

            messege.checkPowerty(10);

        }

        static void throwMessege(int level)
        {
            Console.WriteLine("Less powerty: " + level);
        }
        #region method for delegate
        static void output1 (int i)
        {
            Console.WriteLine(i);
        }
        static void output2 (int i)
        {
            Console.WriteLine(i+1);
        }static void output3 (int i)
        {
            Console.WriteLine(i+2);
        }
        #endregion
    }
}
