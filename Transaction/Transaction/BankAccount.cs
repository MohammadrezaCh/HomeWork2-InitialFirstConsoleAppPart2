using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transaction
{
    public class BankAccount
    {
        private int _balance;

        public void Deposit(double amount)
        {
            _balance += (int)amount;
        }
        public void Withdraw(double amount)
        {
            if (amount > _balance)
            {
                Console.WriteLine("The bank balance is not sufficient.");
            }
            else
            {
                _balance -= (int)amount;
            }
        }
        public void ShowBalance()
        {
            Console.WriteLine($"Your Bank balance is : {_balance}$");
        }
    }
}
