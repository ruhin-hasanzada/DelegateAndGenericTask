using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1114
{
    internal interface IPayment
    {
        void Pay(int amount);
        void GetPaymentInfo();

    }
}
