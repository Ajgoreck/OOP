using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P6
{
    /// <summary>
    /// Class to store many customer checkouts (1D container)
    /// </summary>
    class CustomerCheckOutContainer
    {
        const int CMax = 100; // maximum number of customer checkouts
        private CustomerCheckout[] CustomerCheckouts; // customer checkout data
        public int N { get; private set; } // Auto-property: count customer checkouts
        /// Default constructor (initialization)
        public CustomerCheckOutContainer()
        {
            N = 0;
            CustomerCheckouts = new CustomerCheckout[CMax]; // memory allocation
        }
        //----------------------Interface methods in 1D container------------

        /// Returns the customer checkout from container by index
        public CustomerCheckout Get(int i) { return CustomerCheckouts[i]; }
        /// Add a customer checkout to the end of array
        public void Add(CustomerCheckout customerCheckout)
        {
            CustomerCheckouts[N++] = customerCheckout;
        }
    }

}