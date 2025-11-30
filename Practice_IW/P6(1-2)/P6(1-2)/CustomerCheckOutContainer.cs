using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P6_1_2_
{
    internal class CustomerCheckOutContainer
    {
        const int CMax = 100;     // maximum number of customer checkouts
        private CustomerCheckout[] CustomerCheckouts;   // customer checkout data
        public int N { get; private set; } // Auto-property: count customer checkouts  
        /// Default constructor (initializat
        /// ion)    
        public CustomerCheckOutContainer()
        {
            N = 0;
            CustomerCheckouts = new CustomerCheckout[CMax];     // memory allocation
        }
        //----------------------Interface methods in 1D container------------          
        public CustomerCheckout Get(int i) { return CustomerCheckouts[i]; }
        public void Add(CustomerCheckout customerCheckout)
        {
            CustomerCheckouts[N++] = customerCheckout;
        }


        //public int CountDaysNotWorked(int cashRegisterIndex)
        //{
        //    int count = 0;
        //    for (int i = 0; i < N; i++)
        //    {
        //        if (CustomerCheckouts[i].Get(cashRegisterIndex) == 0)
        //        {
        //            count++;
        //        }
        //    }
        //    return count;
        //}
    }
}
