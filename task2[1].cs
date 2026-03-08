using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator c = new Calculator ();
            c.num1 = 10;
            c.num2 = 20;
           
            c.Add();
            c.Subtract();
            c.Multiply();
            c.Divide();
        }
    }
}
