using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic_C_
{
    internal class Student
    {
        private int roll;
        public int Roll
        {
            get { return roll; }
            set { roll = value; }

        }

        private int[] marks = new int[5];  //array creation from index 0 to 4

        public int this[int index] //indexer declaration
        {
            get { return marks[index]; }
            set { marks[index] = value; }
        }

        public double GetPercentage()
        {
            double total = 0.0;
            for (int i = 0; i < marks.Length; i++)
            {
                total += marks[i];
            }
            return (total / marks.Length);
        }
    }
}
