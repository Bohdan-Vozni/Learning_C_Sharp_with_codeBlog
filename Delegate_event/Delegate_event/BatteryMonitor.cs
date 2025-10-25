using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegate_event
{
    public class BatteryMonitor
    {
        //public delegate void battaryMonitor(int level);

        //public event battaryMonitor battaryEvent;

        public event Action<int> battaryEvent;

        public int poverty { get; set; } = 60;

        public void checkPowerty (int level)
        {
            Console.WriteLine($"Поточний рiвень заряду: {level}%");
            if (poverty > level) battaryEvent?.Invoke(level);
        }
    }
}
