using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Product p = new Product(10,"Laptop", 50000, "Dell", "USA", "Electronics");
            p.AddProduct();
            p.ShowProduct();
        }
    }
}
