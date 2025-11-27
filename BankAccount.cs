using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop_5
{
    public class BankAccount
    {
        private string accountNumber;
        private double balance;


        public string AccountNumber => accountNumber;
        public double Balance { get; private set; }


        public BankAccount(string accountNumber, double initialBalance)
        {
            this.accountNumber = accountNumber;
            Balance = initialBalance > 0 ? initialBalance : 1;
        }


        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                Console.WriteLine($"Deposited: {amount}");
            }
            else
                Console.WriteLine("Deposit amount must be greater than 0.");
        }


        public void Withdraw(double amount)
        {
            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;
                Console.WriteLine($"Withdrawn: {amount}");
            }
            else
                Console.WriteLine("Invalid withdraw amount.");
        }
    }
}