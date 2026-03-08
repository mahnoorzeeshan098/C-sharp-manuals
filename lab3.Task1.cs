using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3.Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            character warrior = new character("warrior", 100, 20);
            character ninja = new character("ninja", 90, 15);
            character CloneWarrior = new character(warrior);
            Console.WriteLine("-----------BATTLE STARTED-----------");
            warrior.AttackEnemy(ninja);
            ninja.AttackEnemy(warrior);
            Console.WriteLine("\nClone warrior joins battle");
            int round = 3;
            while (ninja.health > 0)
            {
                Console.WriteLine("round " + round);
                CloneWarrior.AttackEnemy(ninja);
                round++;
                if(ninja.health<=0)
                {
                    Console.WriteLine("\nninja is defeated");
                    Console.WriteLine("winner is " + CloneWarrior.Name);
                    break;
                }
            }
        }
    }
}
