using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3.task3
{
    internal class ClockType
    {
        public int hours;
        public int minutes;
        public int seconds;
        public  ClockType(int h, int m, int s)
        {
            hours = h;
            minutes = m;
            seconds = s;
        }
        public int ElapsedSeconds()
        {
            return hours * 3600 + minutes * 60 + seconds;
        }
        public int RemainingSeconds()
        {
            return 24 * 3600 - ElapsedSeconds();
        }
        public void DisplayTime()
        {
            Console.WriteLine($"{hours}:{minutes}:{seconds}");
        }

    }
}
