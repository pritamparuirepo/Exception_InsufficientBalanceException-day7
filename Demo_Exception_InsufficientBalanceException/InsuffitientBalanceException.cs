using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Exception_InsufficientBalanceException
{
    internal class InsuffitientBalanceException : Exception

    {
        // Step 1: Create a class that inherits from Exception
        public InsuffitientBalanceException(string message) : base(message)
        {

        }
    }
}