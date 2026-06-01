using project1.Models;
using System;

namespace SmartTaxiService
{
    class Program
    {
        static Driver[] drivers = new Driver[30];
        static Customer[] customers = new Customer[100];
        static Order[] orders = new Order[200];

        static int driverCount = 0;
        static int customerCount = 0;
        static int orderCount = 0;

        static void Main(string[] args)
        {
            drivers[driverCount++] = new Driver()
            {
                Id = 1,
                FullName = "Vahovob Ali",
                PhoneNumber = "+998998877665",
                CarModel = "Cobalt",
                CarType = CarType.Econom
            };

            drivers[driverCount++] = new Driver()
            {
                Id = 2,
                FullName = "Vali Aliyev",
                PhoneNumber = "+998902223344",
                CarModel = "Gentra",
                CarType = CarType.Comfort
            };

            customers[customerCount++] = new Customer()
            {
                CustomerId = 1,
                FullName = "Aziz",
                PhoneNumber = "+998909999999"
            };

            while (true)
            {
                Console.Clear();

                Console.WriteLine("SMART TAXI UZBEKISTAN");
                Console.WriteLine("1. Drivers");
                Console.WriteLine("2. Customers");
                Console.WriteLine("3. Orders");
                Console.WriteLine("4. Statistics");
                Console.WriteLine("5. Exit");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        foreach (var d in drivers)
                        {
                            if (d != null)
                                d.ShowInfo();
                        }
                        Console.ReadKey();
                        break;

                    case "2":
                        foreach (var c in customers)
                        {
                            if (c != null)
                                c.ShowCustomerInfo();
                        }
                        Console.ReadKey();
                        break;

                    case "3":
                        foreach (var o in orders)
                        {
                            if (o != null)
                                o.ShowOrderInfo();
                        }
                        Console.ReadKey();
                        break;

                    case "4":
                        Console.WriteLine($"Drivers: {Driver.DriverCounter}");
                        Console.WriteLine($"Customers: {Customer.CustomerCounter}");
                        Console.WriteLine($"Orders: {Order.OrderCounter}");
                        Console.WriteLine($"Income: {Order.CompanyIncome}");
                        Console.ReadKey();
                        break;

                    case "5":
                        return;
                }
            }
        }
    }
}