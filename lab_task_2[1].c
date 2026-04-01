using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_TASK_2
{
    class Product
    {
        public string name;
       public int PRICE;
        public void Show()
        {
            Console.WriteLine("product name:", name);
            Console.WriteLine("Price:", PRICE);
        }
        public float returnprice()
        {
            PRICE * 0.1f;

        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Product p = new Product();
            p.name = " milk";
            p.PRICE = 1000;
            p.Show();
            p.returnprice();
            Console.WriteLine(" the tax price is:", returnprice());
        }
    }
}
