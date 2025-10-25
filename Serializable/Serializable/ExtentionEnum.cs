using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Serializable
{
    internal static class ExtentionEnum
    {
        /// <summary>
        /// Зсуває імя в enum на певну позицію
        /// </summary>
        /// <param name="enu"></param>
        /// <returns></returns>
        public static EnumName PlusEnumToInt (this EnumName enu,int index)
        {
            enu = (EnumName)1;
            int length = Enum.GetValues(typeof(EnumName)).Length;

           if (Math.Abs(index) < length )
           {
                return enu + index;

           }
           else
           {
                
                return enu + index % length;
           }

        }
    }
}
