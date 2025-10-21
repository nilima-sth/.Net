using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic_C_
{
    internal class ExceptionHandling
    {
        public void HandlingExceptions()
        {
            try
            {
                int a = 10;
                int b = 0;
                int c = a / b; // diving by 0 problem
                Console.WriteLine(c);

                int[] arr = { 10, 20, 30 };
                Console.WriteLine(arr[5]); // index out of range problem

            }

            catch (DivideByZeroException e1)
            {
                Console.WriteLine("Error: "+e1.ToString());
            }

            catch(IndexOutOfRangeException e2)
            {
                Console.WriteLine("Error: " + e2.ToString());
            }
            finally
            {
                Console.WriteLine("Execution Completed.");
            }
        }
    }
}
