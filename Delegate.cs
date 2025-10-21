using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic_C_
{
    public delegate void MyDelegate(string msg);
    internal class DelegateTest
    {
        //Declaring a delegate
        
        public static void aFxn()
        {
            Console.WriteLine("This is a method called by delegate");
        }

        public static void Hello()
        {
            Console.WriteLine("Hello");
        }
        public static void ArgumentFunction(string mess)
        {
            foreach(char c in mess)
            {
                Console.Write(c);
            }
        }

    }
    internal class ClassA
    {
        public static void MethodA(string msg)
        {
            Console.WriteLine("Called Class A.MethodA(): "+msg);
        }

        public static void callBackExample(MyDelegate d)
        {
            Console.WriteLine("Inside callBackExample method");
            d(" - Message from callBackExample");

        }

    }
    internal class ClassB
    {
        public static void MethodB(string msg)
        {
            Console.WriteLine("Called Class B.MethodB(): "+msg);
        }

    }
}
