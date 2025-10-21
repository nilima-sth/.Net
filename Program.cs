using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Basic_C_
{
    internal class Program
    {
        static void Main(string[] args)

        {
            Console.Title = "Basic concepts of C# Programming Language";

            /*Console.WriteLine("This is my First C# Program");*/
            //int n1, n2;
            //Console.Write("Please Enter First Number: ");
            //n1 = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Please Enter Second Number: ");
            //n2 = Convert.ToInt32(Console.ReadLine());
            //int sum = n1 + n2;
            //Console.WriteLine("The sum is:" + sum);
            //Console.WriteLine("The sum of " + n1 + " and " + n2 + " is " + sum);
            //Console.WriteLine("The sum of {0} and {1} is: {2}", n1, n2, sum);
            //Console.ReadKey();

            //--------------------------------------------------------------------------------//

            /*Conditional statement running*/
            //Basics obj1 = new Basics();
            //obj1.ConditionalStmt(args);

            //--------------------------------------------------------------------------------//


            /*Switch case statement running*/
            //Basics.SwitchCaseStmnt(args);

            //--------------------------------------------------------------------------------//


            /*Loops*/
            //Console.WriteLine("For Loop");
            //Basics.ForLoop(args);

            //Console.WriteLine("While Loop");
            //Console.WriteLine("Checks condition first, then executes the block of code.");
            //Basics.WhileLoop(args);

            //Console.WriteLine("Do While Loop");
            //Console.WriteLine("Executes the block of code once, then checks the condition.");
            //Basics.DoWHileLoop(args);

            //--------------------------------------------------------------------------------//


            /*String manipulations*/
            //Console.WriteLine("String Manipulations in C#");
            //Basics.Strings(args);

            //--------------------------------------------------------------------------------//


            /*Function Overloading*/
            //Console.WriteLine("Function Overloading in C#");

            //Console.WriteLine("Min: " + Basics.Minimum(10, 20));
            //Console.WriteLine("Min: " + Basics.Minimum("c sharp", "python"));

            //--------------------------------------------------------------------------------//


            /*OOP-Basic*/
            //Point p1 = new Point();
            //p1.x = 10;
            //p1.y = 100;
            //p1.Show();
            //Console.ReadKey();


            /*OOP-Property*/
            //Point1 p2 = new Point1();
            //p2.SetX = 100;
            //p2.SetY = 20;

            //Console.WriteLine(p2.SetX);
            //Console.WriteLine(p2.SetY);

            /*OOP-Constructor*/
            //Point2 p3 = new Point2();
            //p3.x = 100;
            //p3.y = 20;
            //Point2 p4 = new Point2(200, 40);
            //Console.WriteLine("Point 3 (using default constructor) x:{0}, y:{1}", p3.x, p3.y);
            //Console.WriteLine("Point 4 (using parameterized constructor) x:{0}, y:{1}", p4.x, p4.y);

            /*Task*/
            //Employee emp = new Employee("Ram", "Bahadur", 20000);
            //emp.ShowFullName();
            //emp.IncrementSalary(5000);

            //emp.FirstName = "Hari";
            //emp.ShowFullName();
            //emp.IncrementSalary(500);

            /*Inheritance*/
            //ChildClass childName = new ChildClass();
            //childName.Print();

            //ChildClassABC abc = new ChildClassABC();
            //abc.Print();

            //--------------------------------------------------------------------------------//

            /*Indexers*/
            /*Creating two students with marks of their each subject*/
            //Student Nilima = new Student();
            //Nilima.Roll = 20;
            //Nilima[0] = 29;
            //Nilima[1] = 40;
            //Nilima[2] = 39;
            //Nilima[3] = 40;
            //Nilima[4] = 40;
            //Console.WriteLine("Percentage of Nilima:"+Nilima.GetPercentage());

            //Student Wotshala = new Student();
            //Wotshala.Roll = 25;
            //Wotshala[0] = 39;
            //Wotshala[1] = 20;
            //Wotshala[2] = 30;
            //Wotshala[3] = 40;
            //Wotshala[4] = 40;
            //Console.WriteLine("Percentage of Wotshala:" + Wotshala.GetPercentage());

            //--------------------------------------------------------------------------------//
            /*Sealed class & abstract class*/
            //ConcreteClass c = new ConcreteClass();
            //c.NonAbstractMethod();
            //c.AbstractMethod();

            //--------------------------------------------------------------------------------//

            ///*Interface*/
            //Ivehicles myCar = new Car();
            //Ivehicles myMotor=new motorcycle();


            //myCar.StartEngine();
            //myMotor.StartEngine();

            //--------------------------------------------------------------------------------//

            /*Partial Class*/
            //Circle1 circle=new Circle1();
            //circle.CalculateArea(40);
            //circle.DisplayRadius(40);

            //--------------------------------------------------------------------------------//

            /*Exception Handling*/
            //ExceptionHandling e=new ExceptionHandling();
            //e.HandlingExceptions();

            //--------------------------------------------------------------------------------//

            /*Delegate*/
            //DelegateTest.MyDelegate d = new DelegateTest.MyDelegate(DelegateTest.aFxn);
            //d();

            //Console.WriteLine("---- Multicasting Delegate ----");
            //MyDelegate d1 = DelegateTest.aFxn;
            //d1();
            //d1 += DelegateTest.Hello;
            //d1();

            //MyDelegate del = ClassA.MethodA;
            //del("Class A Message");

            //del = ClassB.MethodB;
            //del("Class B message");

            //del = (string msg) => Console.WriteLine("This is an anonymous method called by delegate and"+msg);
            //del(" Anonymous");


            //--------------------------------------------------------------------------------//
            /*EVent*/
            //Button btn = new Button();
            //User user = new User();

            //btn.onClick += user.ButtonResponse;


            //btn.Click();


            //--------------------------------------------------------------------------------//

            /*Call back example
             Here: Passing delegate d ref to a fxn to a function as an argument*/
            //MyDelegate duh = DelegateTest.ArgumentFunction;
            //ClassA.callBackExample(duh);

            //--------------------------------------------------------------------------------//

            /*Collection Types*/
            /*System.Collections*/
            //ArrayList al = new ArrayList();
            //al.Add(1);
            //al.Add("hari");
            //Console.WriteLine("ArrayList elements:"+al);
            //foreach (var i in al)
            //{
            //    Console.WriteLine(i);

            //}
            /*System.Collections.Generic*/
            //List<string> names = new List<string>();
            //names.Add("Nilima Shrestha");
            //names.Add("Wotshala Singh");
            //names.Add("Tejina Pathak");
            //Console.WriteLine("List elements:" + names);
            //foreach(string n in names)
            //{
            //    Console.WriteLine(n);
            //}

            //--------------------------------------------------------------------------------//

            /*LINQ*/

            //Students[] studentArray =
            //{
            //    new Students() {ID=1, name="Nilima Shrestha", age=21 },
            //    new Students() {ID=2, name="Wotshala Singh", age=21},
            //    new Students() {ID=3, name="Nischa Sharma", age=21 },
            //    new Students() {ID=4,name="Pawan Kharel",age=22},
            //    new Students() {ID=5,name="Prajit Thapa",age=25}

            //};
            /*Without LINQ*/
            //Students[] filteredStudents = new Students[5];
            //int i = 0;
            //foreach (Students s in studentArray)
            //{
            //    if (s.age>10 && s.age <= 24)
            //    {
            //        filteredStudents[i] = s;
            //        i++;
            //    }
            //}

            //Console.WriteLine("Students: ");
            //foreach(Students s in filteredStudents)
            //{
            //    Console.WriteLine(s.name);
            //}
            //Console.ReadKey();

            /*With LINQ*/
            //Students[] anotherFilteredStudents = studentArray.Where(s => s.age > 12 && s.age < 24).ToArray();
            //Students nilima = studentArray.Where(c => c.name == "Nilima Shrestha").FirstOrDefault();

            //foreach(Students s in anotherFilteredStudents)
            //{
            //    Console.WriteLine(s.name);
            //}
            //Console.WriteLine("Student found: "+nilima.name+" "+nilima.ID);


            /*With LINQ Query SYntax*/

            //IList<Students> studentList = new List<Students>()
            //{
            //    new Students() {ID=1, name="Nilima Shrestha", age=21 },
            //    new Students() {ID=2, name="Wotshala Singh", age=21},
            //    new Students() {ID=3, name="Nischa Sharma", age=21 },
            //    new Students() {ID=4,name="Pawan Kharel",age=22},
            //    new Students() {ID=5,name="Prajit Thapa",age=25}

            //};

            //var querySyntaxResult = from s in studentList
            //                        where s.age > 12 && s.age < 24
            //                        select s;
            //foreach (var s in querySyntaxResult)
            //{
            //    Console.WriteLine(s.name);

            //}

            /*Method syntax*/
            //IList<string> stringList = new List<string>()
            //{
            //    "C#",
            //    "HTML",
            //    "Python programming",
            //    "Java"
            //};

            //var res = stringList.Where(s => s.Contains("Python")).FirstOrDefault();
            //Console.WriteLine(res);

            /*Attributes*/

            //Console.WriteLine(Attributes.OldMethod()); //Generateserr0r


        }
    }
}
