
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3.Task5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book[] Library = new Book[5];
            Library[0] = new Book("The Great Gatsby", "F. Scott Fitzgerald", "Self Help", 4.5f);
            Library[1] = new Book("To Kill a Mockingbird", "Harper Lee", "Fiction", 4.8f);
            Library[2] = new Book("1984", "George Orwell", "Dystopian", 4.6f);
            Library[3] = new Book("The Catcher in the Rye", "J.D. Salinger", "Fiction", 4.2f);
            Library[4] = new Book("The Lord of the Rings", "J.R.R. Tolkien", "Fantasy", 4.9f);
            Console.WriteLine("---------Library System---------");
            Console.WriteLine(" Top Rated Books in the library:");
            foreach (Book Book in Library)
            {
                if(Book.Rating >4.5f)
                {
                    Console.WriteLine($" Title: {Book.Title}, Author: {Book.Author}, Genre: {Book.Genre}, Rating: {Book.Rating}");


                }
            }
            string searchGenre = "Fiction";
            Console.WriteLine($"\n Books in the genre '{searchGenre}':");
            foreach (Book Book in Library)
            {
                if (Book.Genre == searchGenre)
                {
                    Console.WriteLine($" Title: {Book.Title}, Author: {Book.Author}, Genre: {Book.Genre}, Rating: {Book.Rating}");
                }
            }
            List<Book> recommendedList = new List<Book>();
            foreach (Book Book in Library)
            {
                if (Book.Rating > 4.5f)
                {
                    recommendedList.Add(Book);
                }
            }
            Book highestRated = Library[0];
            for (int i = 0; i < Library.Length; i++)
            {
                if (Library[i].Rating > highestRated.Rating)
                {
                    highestRated = Library[i];
                }
            }
            recommendedList.Add(new Book(highestRated.Author, highestRated.Title, highestRated.Genre, highestRated.Rating));
            Console.WriteLine("\nRecommended Book Added:");
            Console.WriteLine("\n-------Library System Updated-------");


        }
    }
}
