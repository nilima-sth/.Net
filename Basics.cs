using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic_C_
{
    internal class Basics
    {
        public void ConditionalStmt(string[] args)
        {
            Console.WriteLine("Conditional Statements in C#");
            Console.WriteLine("if..else Statement");
            Console.Write("Enter a number: ");
            int n = Convert.ToInt32(Console.ReadLine());
            string res = "";
            if (n > 0)
                res = "greater than 0";
            else if (n < 0)
                res = "less than 0";
            else
                res = "equal to 0";
            Console.WriteLine("The result is: " + res);
            Console.ReadKey();
        }

        public static void SwitchCaseStmnt(string[] args)
        {
            Console.WriteLine("Switch Case Statement in C#");
            string day = "";
            Console.Write("Which day do you like? (in lowercase): ");
            day = Console.ReadLine();
            switch (day)
            {
                case "sunday":
                    Console.WriteLine("I see you like Sunday.");
                    break;
                case "monday":
                    Console.WriteLine("I see you like Monday.");
                    break;
                case "tuesday":
                    Console.WriteLine("I see you like Tuesday.");
                    break;
                case "wednesday":
                    Console.WriteLine("I see you like Wednesday.");
                    break;
                case "thursday":
                    Console.WriteLine("I see you like Thursday.");
                    break;
                case "friday":
                    Console.WriteLine("I see you like Friday.");
                    break;
                case "saturday":
                    Console.WriteLine("I see you like Saturday.");
                    break;
                default:
                    Console.WriteLine("I see you don't know days of the week. My bad!");
                    break;


            }
        }

        public static void ForLoop(string[] args)
        {
            Console.WriteLine("This is For Loop");
            int[] arr = { 10, 20, 30 };
            int sum = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine("array{i}:" + arr[i]);
             
            }

            foreach (int el in arr)
            {
                sum += el;
            }
            Console.WriteLine("The sum of array elements is: {0}",sum);

        }

        public static void WhileLoop(string[] args)
        {
            Console.WriteLine("Output of While Loop is:");
            int i = 1;
            while (i < 10)
            {
                Console.WriteLine("i:" + i);
                i++;
            }
        }

        public static void DoWHileLoop(string[] args)
        {
            Console.WriteLine("Output of Do While Loop is:");
            int i = 1;
            do
            {
                Console.WriteLine("i:" + i);
                i++;

            } while (i < 10);
        }

        public static void Strings(string[] args)
        {
            Console.WriteLine("Strings in C#");
            string s = "javaScript";
            Console.WriteLine("The string is: " + s);
            Console.WriteLine("Length" + s.Length);
            Console.WriteLine("Uppercase:" + s.ToUpper());
            Console.WriteLine("Lowercase:" + s.ToLower());
            Console.WriteLine("Index of va" + s.IndexOf("va"));
        }

        public static int Minimum(int n1,int n2)
        {
            if (n1 < n2)
            {
                return n1;
            }
            else
            {
                return n2;
            }

        }
        public static string Minimum(string s1,string s2)
        {
            if (s1.Length < s2.Length)
            {
                return s1;
            }
            else
            {
                return s2;
            }
        }
    }
}
