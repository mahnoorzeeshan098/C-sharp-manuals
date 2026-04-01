using System;
using System.Collections.Generic;

namespace labtask3
{
    class product
    {
        public string name;
        public int price;

        public float taxPrice()
        {
            return price * 0.1f;
        }
    }

    class Customer
    {
        public string name;
        public List<product> products = new List<product>();

        public void AddProduct(product p)
        {
            products.Add(p);
        }

        public float Bill()
        {
            float total = 0;

            foreach (product p in products)
            {
                total += p.price + p.taxPrice();
            }

            return total;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Customer c = new Customer();
            c.name = "Ali";

            product p1 = new product();
            p1.name = "Milk";
            p1.price = 1000;

            product p2 = new product();
            p2.name = "Bread";
            p2.price = 80;

            c.AddProduct(p1);
            c.AddProduct(p2);

            Console.WriteLine("Total Bill: " + c.Bill());
        }
    }
}
