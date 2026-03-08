using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace manuals.Lab2
{

    internal class Program
    {
        static void Main(string[] args)
        {
            Transaction t1 = new Transaction(1, "laptop", 50000, DateTime.Now);
            Transaction t2 = new Transaction(t1);   
            Console.WriteLine("Transaction 1:"); t1.Display();
            Console.WriteLine("Transaction 1:"); t2.Display();


        }
    }
}
