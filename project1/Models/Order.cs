using SmartTaxiService;
using System;
using System.Collections.Generic;
using System.Text;

namespace project1.Models
{
    public class Order
    {
        public static int OrderCounter = 0;
        public static double CompanyIncome = 0;

        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public string DriverName { get; set; }
        public Location StartLocation { get; set; }
        public Location EndLocation { get; set; }
        public OrderStatus Status { get; set; }
        public double Price { get; set; }
        public DateTime CreatedDate { get; set; }

        public Order()
        {
            OrderCounter++;
            CreatedDate = DateTime.Now;
            Status = OrderStatus.Waiting;
        }

        public void AssignDriver(string driverName)
        {
            DriverName = driverName;
            Status = OrderStatus.Accepted;
        }

        public void StartTrip()
        {
            Status = OrderStatus.OnTheWay;
        }

        public void CompleteTrip()
        {
            Status = OrderStatus.Completed;
            CompanyIncome += Price;
        }

        public void CancelTrip()
        {
            Status = OrderStatus.Canceled;
        }

        public void ShowOrderInfo()
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Order ID: {OrderId}");
            Console.WriteLine($"Customer: {CustomerName}");
            Console.WriteLine($"Driver: {DriverName}");
            Console.WriteLine($"Price: {Price}");
            Console.WriteLine($"Status: {Status}");
            Console.WriteLine("--------------------------------");
        }
    }
}
