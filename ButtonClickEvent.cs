using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic_C_
{
    internal class Button

    {
        public delegate void ClickHandler(string msg);
        public event ClickHandler onClick;

        public void Click()
        {
            Console.WriteLine("Button was clicked.");

            //MEssage will be sent to User
            if (onClick != null)
            {
                onClick("Button CLick event triggered");
            }
        }
    }

    internal class User
    {
        public void ButtonResponse(string message)
        {
            Console.WriteLine("User received  event: " + message);
        }
    }
}
