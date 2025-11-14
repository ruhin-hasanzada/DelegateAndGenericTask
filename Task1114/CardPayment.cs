using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1114
{
    internal class CardPayment : IPayment
    {
        public int CardBalance { get; set; }

        public CardPayment(int cardBalance)
        {
            CardBalance = cardBalance;
        }
        public void GetPaymentInfo()
        {
            Console.WriteLine("CardBalance:" +  CardBalance);
        }

        public void Pay(int amount)
        {
            CardBalance = CardBalance - amount;
        }
    }
}
