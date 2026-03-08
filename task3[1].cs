using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ATM atm = new ATM(1000);
            atm.Deposit(500);
            atm.Withdraw(500);
            atm.CheckBalance();
            atm.ShowHistory();
        }
    }
}
