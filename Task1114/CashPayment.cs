using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1114
{
    internal class CashPayment : IPayment
    {
        public int Balance { get; set; }

        public CashPayment(int balance)
        {
            this.Balance = balance;
        }
        void IPayment.GetPaymentInfo()
        {
            Console.WriteLine($"Your Balance: {Balance}");
        }

        void IPayment.Pay(int amount)
        {
            
            Balance = Balance - amount;
                
        }
    }
}
