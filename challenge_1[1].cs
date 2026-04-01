using System;
using System.Collections.Generic;

namespace BookstoreApp
{
    class Book
    {
        public string title;
        public string isbn;
        public double price;
        public int stock;

        public Book(string t, string i, double p, int s)
        {
            title = t;
            isbn = i;
            price = p;
            stock = s;
        }
    }

    class Member
    {
        public string name;
        public int memberID;
        public int booksBought = 0;
        public double totalSpent = 0;

        public Member(string n, int id)
        {
            name = n;
            memberID = id;
        }
    }

    class Program
    {
        static List<Book> inventory = new List<Book>();
        static List<Member> members = new List<Member>();
        static double totalStoreSales = 0;

        static void Main(string[] args)
        {
            string choice = "";
            while (choice != "exit")
            {
                Console.WriteLine("\n--- BOOKSTORE MENU ---");
                Console.WriteLine("1. Add a Book");
                Console.WriteLine("2. Add a Member");
                Console.WriteLine("3. Buy a Book");
                Console.WriteLine("4. View Sales Stats");
                Console.WriteLine("Type 'exit' to close");
                Console.Write("Choice: ");
                choice = Console.ReadLine();

                if (choice == "1") AddBook();
                else if (choice == "2") AddMember();
                else if (choice == "3") BuyBook();
                else if (choice == "4") ShowStats();
            }
        }

        static void AddBook()
        {
            Console.Write("Book Title: "); string t = Console.ReadLine();
            Console.Write("ISBN: "); string i = Console.ReadLine();
            Console.Write("Price: "); double p = double.Parse(Console.ReadLine());
            Console.Write("Stock: "); int s = int.Parse(Console.ReadLine());

            inventory.Add(new Book(t, i, p, s));
            Console.WriteLine("Book saved!");
        }

        static void AddMember()
        {
            Console.Write("Name: "); string n = Console.ReadLine();
            Console.Write("ID (0 for non-member): "); int id = int.Parse(Console.ReadLine());

            members.Add(new Member(n, id));
            Console.WriteLine("Member added!");
        }

        static void BuyBook()
        {
            Console.Write("Enter Book Name: "); string bName = Console.ReadLine();
            Console.Write("Enter Your Name: "); string mName = Console.ReadLine();

            Book foundBook = null;
            Member foundMember = null;

            foreach (Book b in inventory)
            {
                if (b.title == bName) foundBook = b;
            }

            foreach (Member m in members)
            {
                if (m.name == mName) foundMember = m;
            }

            if (foundBook != null && foundMember != null)
            {
                if (foundBook.stock > 0)
                {
                    double priceToPay = foundBook.price;

                    if (foundMember.memberID != 0)
                    {
                        priceToPay = priceToPay * 0.95;
                    }

                    foundMember.booksBought++;
                    if (foundMember.memberID != 0 && foundMember.booksBought == 11)
                    {
                        priceToPay = 0;
                        foundMember.booksBought = 0;
                        Console.WriteLine("11th book is FREE!");
                    }

                    foundBook.stock--;
                    foundMember.totalSpent += priceToPay;
                    totalStoreSales += priceToPay;

                    Console.WriteLine("Success! Paid: " + priceToPay);
                }
                else { Console.WriteLine("No stock!"); }
            }
            else { Console.WriteLine("Not found!"); }
        }

        static void ShowStats()
        {
            Console.WriteLine("Total Sales: " + totalStoreSales);
            Console.WriteLine("Total Members: " + members.Count);
        }
    }
}
    
