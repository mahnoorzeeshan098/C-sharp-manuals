using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace problem_2
{
    class book
    {
        public string title;
        public string authorName;
        public List<string> chapters = new List<string>();
        public int numberOfPages;
        public double price;
        public bool isAvailable;
        public int bookmarkPage;

        //constructors
        public book(string t, string A, int n, double p)
        {
            title = t;
            authorName = A;
            numberOfPages = n;
            price = p;
        }
        public void checkAvailabilty()
        {
            if (isAvailable = true)
            {
                Console.WriteLine(" Book is availabe");
            }
            else
            {
                Console.WriteLine("book not available");
            }
        }
        public void borrowBook()
        {
            if (isAvailable = true)
            {
                Console.WriteLine("book not borrowed");
            }
            else
            {
                Console.WriteLine("book is not borrowed");
            }
        }
        public void returnBook()
        {
            if (isAvailable = true)
                Console.WriteLine("book is returned");
        }
        public void setBookmark(int page)
        {
            bookmarkPage = page;
        }
        public void viewbookmark()
        {
            Console.WriteLine("Bookmark is on page: " + bookmarkPage);
        }
        public void getChapterName(int index)
        {
            if (index >= 0 && index < chapters.Count)
                Console.WriteLine("Chapter: " + chapters[index]);
            else
                Console.WriteLine("Invalid chapter number.");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            book b1 = new book("OOPs", "Mahnoor Zesshan", 3000, 500);

            b1.chapters.Add("Introduction");
            b1.chapters.Add("Classes and Objects");
            b1.chapters.Add("Constructors");

            b1.checkAvailabilty();
            b1.borrowBook();
            

            b1.setBookmark(45);
            b1.viewbookmark();

            b1.getChapterName(1);

            b1.returnBook();
            
        }
    }
}
