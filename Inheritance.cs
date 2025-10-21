using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic_C_
{
    internal class ParentClass
    {

        public ParentClass() {
            Console.WriteLine("This is Parent Class Constructor");

        }
        public void Print()
        {
            Console.WriteLine("THis is Parent CLass");
        }
    }
    internal class ChildClass: ParentClass
    {
        public ChildClass()
        {
            Console.WriteLine("This is Child Class Constructor");
        }
    }




    // By using Base keyword we can call the parent class constructor from child class
    internal class ParentClassABC
    {
        public string Name = "Nilima";
        public ParentClassABC()
        {
            Console.WriteLine("Parent Class ABC constructor");
        }
        public void Print()
        {
            Console.WriteLine("This is Parent Class Print method");
        }
        
    }

    internal class  ChildClassABC: ParentClassABC
    {
        public ChildClassABC() : base()
        {
            Console.WriteLine("Child Class ABC Constructor");
            base.Print();
            Console.WriteLine(base.Name);
        }
    }
}
