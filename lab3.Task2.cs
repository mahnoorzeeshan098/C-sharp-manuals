using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3.Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            product[] p = new product[5];
            Console.WriteLine("-------store system started-------");
            for(int i =0;i <5; i++)
            {
                p[i] = new product();
                Console.WriteLine("Enter the name of the product:");
                p[i].Name = Console.ReadLine();
                Console.WriteLine("Enter the price of the product:");
                p[i].Price = double.Parse(Console.ReadLine());
                Console.WriteLine("Enter the stock of the product:");
                p[i].stock = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter the tax rate of the product:");
                p[i].taxRate = double.Parse(Console.ReadLine());

            }
            double totaltax = 0;
            double maxtax = 0;
            string expensiveproduct = "";
            for (int i = 0; i < 5; i++)
            {
                totaltax += p[i].tax();
                if (p[i].tax() > maxtax)
                {
                    maxtax = p[i].tax();
                    expensiveproduct = p[i].Name;
                }
            }
            Console.WriteLine("The Total tax of the product is: " + totaltax);
            Console.WriteLine("\n low stock products:");
            for (int i = 0; i < 5; i++)
            {
                if (p[i].stock < 10 && p[i].stock >0)
                {
                    Console.WriteLine(p[i].Name);
                }
            }
            Console.WriteLine("most expensive product:");
            Console.WriteLine(expensiveproduct + "(tax:" + maxtax + ")");
            Console.WriteLine("-------store system ended-------");
        }
    }
}
