using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic_C_
{
    internal sealed class SealedClass
    {
        public void Show()
        {
            Console.WriteLine("This is a sealed class");
        }
    }
    internal class DerivedClass //: SealedClass  // This will give error as sealed class cannot be inherited
    {
    }

    internal abstract class AbstractClass 
    {
        public abstract void AbstractMethod();
        public void NonAbstractMethod()
        {
            Console.WriteLine("This is a non-abstract method in abstract class");
        }

    }

    internal class ConcreteClass : AbstractClass
    {
        public override void AbstractMethod()
        {
            Console.WriteLine("This is the implementation of abstract method");
        }
    }

    internal interface Ivehicles
    {
        void StartEngine();
        void StopEngine();
    }

    internal class Car: Ivehicles
    {
        public void StartEngine()
        {
            Console.WriteLine("Car engine started");
        }
        public void StopEngine()
        {
            Console.WriteLine("Car engine stopped");
        }
    }
    internal class motorcycle: Ivehicles
    {
        public void StartEngine()
        {
            Console.WriteLine("Motorcycle engine started");
        }
        public void StopEngine()
        {
            Console.WriteLine("Motorcycle engine stopped");
        }
    }
}
