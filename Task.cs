using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic_C_
{
    internal class Employee
    {
        private string firstName, lastName;
        private double salary;

        public Employee(string fName,string lName,double sal)
        {
            FirstName = fName;
            LastName = lName;
            Salary = sal;
        }

        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }
        public string LastName
        {
            get { return lastName; }
            set { lastName = value; }
        }

        public double Salary
        {
            get { return salary; }
            set
            {
                if ( value <0)
                                        salary = 0;
                else
                    salary = value; 
            }
        }

        public void ShowFullName()
        {
            Console.WriteLine("Full Name is: " + firstName + " " + lastName);
        }

        public void IncrementSalary(double s)
        {
            Console.WriteLine("Salary before increment: " + salary);
            salary += s;
            Console.WriteLine("Salary after increment: " + salary);
        }
    }
}
