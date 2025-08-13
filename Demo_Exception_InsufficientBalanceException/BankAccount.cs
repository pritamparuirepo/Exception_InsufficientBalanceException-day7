using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Exception_InsufficientBalanceException
{
    internal class BankAccount
    {


     
        
            public double balance { get;   private set ; }
            public BankAccount(double initialBalance) 
            {
                if (initialBalance < 0)
                {
                    throw new ArgumentException("Initial balance cannot be negative.");
                }
            Console.WriteLine("Account created with initial balance: "+ initialBalance);
            balance = initialBalance;
            }
            public void Withdraw(double amount)
            {
                if (amount > balance)
                {
                    throw new InsuffitientBalanceException("Insufficient balance for withdrawal.");
                }
            else if (amount > 0)
                {
                   Console.WriteLine("debited amount: " + amount);
                    
                }
            balance -= amount;
            }
            public void Deposit(double amount)
            {
                if (amount < 0)
                {
                    throw new ArgumentException("Deposit amount cannot be negative.");
                }
                Console.WriteLine("credited amount: " + amount);
            balance += amount;
             }
        
        }
}


