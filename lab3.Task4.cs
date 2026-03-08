using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3.Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Astronaut astronaut = new Astronaut("John", 80, 50, true);
            int[] events = { 1, 2, 3, 4, 5 };
            foreach (int eventID in events)
            {
                astronaut.ProcessEvent(eventID);
                Console.WriteLine($"Current Status: Oxygen Level = {astronaut.AoxygenLevel}, Stamina Level = {astronaut.AstaminaLevel}, Conscious = {astronaut.AisConscious}");
                Console.WriteLine();
            }
        }
    }
}
