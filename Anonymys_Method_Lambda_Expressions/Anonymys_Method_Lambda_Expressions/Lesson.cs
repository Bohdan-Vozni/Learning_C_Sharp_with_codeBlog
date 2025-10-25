using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Anonymys_Method_Lambda_Expressions
{
    internal class Lesson
    {
        public string Name { get; set; }

        public DateTime Begin { get; private set; }

        public event EventHandler<DateTime> Started;

        public Lesson(string Name)
        {
            this.Name = Name;
        }

        public void Start ()
        {
            Begin = DateTime.Now;
            Started?.Invoke(this, Begin);
        }

        public override string ToString ()
        {  
            return Name; 
        }
    }
}
