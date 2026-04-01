using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    class Student
    {
        public string name;
        public int rollNo;
        public float cgpa;
        public int matricmarks;
        public int intermarks;
        public string hometown;
        public bool ishostelite;
        public bool scholarship;
        public int ECAT;
        public float merit;

        public void ShowStudent()
        {
            Console.WriteLine("NAME: " + name);
            Console.WriteLine("ROLL NO: " + rollNo);
            Console.WriteLine("CGPA: " + cgpa);
            Console.WriteLine("MATRIC MARKS: " + matricmarks);
            Console.WriteLine("INTER MARKS: " + intermarks);
            Console.WriteLine("HOMETOWN: " + hometown);
            Console.WriteLine("ECAT MARKS: " + ECAT);

            if (ishostelite)
            {
                Console.WriteLine("Status: Hostelite");
            }
            else
            {
                Console.WriteLine("Status: Not Hostelite");
            }
        }

        public void CalculateMerit()
        {
            merit = (60f * intermarks / 1100f) + (40f * ECAT / 400f);
            Console.WriteLine("THE TOTAL MERIT IS: " + merit + "%");
        }

        public void Eligibility()
        {
            if (merit > 80 && ishostelite)
            {
                scholarship = true;
                Console.WriteLine("Result: Eligible for scholarship");
            }
            else
            {
                scholarship = false;
                Console.WriteLine("Result: Not eligible");
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student();

            s1.name = "mahnoor";
            s1.rollNo = 101;
            s1.intermarks = 950;
            s1.ECAT = 320;
            s1.ishostelite = true;
            s1.hometown = "Lahore";
            s1.cgpa = 3; 

            s1.ShowStudent();
            s1.CalculateMerit();
            s1.Eligibility();

            Console.ReadLine();
        }
    }
}