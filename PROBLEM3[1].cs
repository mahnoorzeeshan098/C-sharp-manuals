using System;
using System.Collections.Generic;

namespace problem3
{
    class Product
    {
        public string name;
        public double price;

        public Product(string n, double p)
        {
            name = n;
            price = p;
        }

        public double CalculateTax()
        {
            return price * 0.10;
        }
    }

    class customer
    {
        public List<Product> products = new List<Product>();
        public string name;
        public string address;

        public customer(string n, string a = "Not Provided")
        {
            name = n;
            address = a;
        }

        public void AddProduct(Product p)
        {
            products.Add(p);
        }

        public double TotalPurchase()
        {
            double total = 0;
            foreach (Product p in products)
            {
                total += p.price;
            }
            return total;
        }

        public double TotalTax()
        {
            double tax = 0;
            foreach (Product p in products)
            {
                tax += p.CalculateTax();
            }
            return tax;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Product p1 = new Product("PASTA", 1000);
            Product p2 = new Product("ATTA", 50);

            customer c1 = new customer("Mahnoor");

            c1.AddProduct(p1);
            c1.AddProduct(p2);

            Console.WriteLine("Customer Name: " + c1.name);
            Console.WriteLine("Total Purchase: " + c1.TotalPurchase());
            Console.WriteLine("Total Tax: " + c1.TotalTax());

            Console.ReadLine();
        }
    }
}