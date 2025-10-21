using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic_C_
{
    internal class Point
    {
        public int x, y;
        public void Show()
        {
            Console.WriteLine("x:{0},y:{1}", x, y);

        }
    }

    internal class Point1 
    {
        private int x, y;

        public int SetX
        {
            get { return x; }
            set { x = value; }
        }

        public int SetY
        {
            get { return y; }
            set { y = value; }
        }
        public void Show()
        {
            Console.WriteLine("x:{0},y:{1}", x, y);
        }
        
    }

    internal class Point2
    {
        public int x, y;
        public Point2() { } //Default Constructor
        public Point2(int a,int b) //Parameterized Constructor
        {
            this.x = a;
            this.y = b;
        }
    }


}
