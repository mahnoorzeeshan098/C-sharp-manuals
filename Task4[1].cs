using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s = new Student("ali",19,50,59,42);
            s.AddStudent();
            s.ShowStudent();
            s.CalculateAverage();

        }
    }
}
