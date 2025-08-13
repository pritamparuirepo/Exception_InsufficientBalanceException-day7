using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Exception_InsufficientBalanceException
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //here we want to handle a n exception for insufficient balance in a bank account
            // you have to follow folllowing step for above implementation 
            //Step 1: Create a class that inherits from Exception
            //Step 2: Create a constructor that takes a message parameter and passes it to the base class constructor
            //Step 3: Optionally, you can add additional properties or methods if needed
            //Step 4: Use the custom exception in your code where you want to validate balance
            //Create a class with bank Account and a method to withdraw money
            //You r class shoul dhave Balance property with getter and  private setter
            try
            {
                Console.WriteLine("Ente amount to deposit:");
                double depositAmount = Convert.ToDouble(Console.ReadLine());
                BankAccount person = new BankAccount(depositAmount); // Initial balance of 1000
                Console.WriteLine("Ente amount to withdraw:");
                double withdrawAmount = Convert.ToDouble(Console.ReadLine());
                person.Withdraw(withdrawAmount);

            }
            catch (InsuffitientBalanceException ex){ 
            Console.WriteLine(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("An unexpected error occurred: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Thank you for using our banking service.");
            }

        }
    }
}
