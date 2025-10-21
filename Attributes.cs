using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic_C_
{
    internal class Attributes
    {
        [Obsolete("Use NewMethod instead",true)]
        public static void OldMethod()
        {
            Console.WriteLine("THis is old Method");
        }

        public static void NewMethod()
        {
            Console.WriteLine("This is New Method");
        }
    }
}
