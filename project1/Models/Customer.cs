using System;
using System.Collections.Generic;
using System.Text;

namespace project1.Models
{
    public class Customer
    {
        public static int CustomerCounter = 0;

        public int CustomerId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Customer()
        {
            CustomerCounter++;
        }

        public void ShowCustomerInfo()
        {
            Console.WriteLine($"{CustomerId} - {FullName} - {PhoneNumber}");
        }
    }
}
