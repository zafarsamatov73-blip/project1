using System;

namespace SmartTaxiService
{
    public enum DriverStatus
    {
        Free,
        Busy,
        Resting,
        Offline
    }

    public enum OrderStatus
    {
        Waiting,
        Accepted,
        OnTheWay,
        Completed,
        Canceled
    }

    public enum CarType
    {
        Econom,
        Comfort,
        Business,
        Premium
    }

    public enum DriverRank
    {
        Normal,
        Silver,
        Gold,
        Platinum
    }

    public struct Location
    {
        public string Region;
        public string District;
        public string Street;
        public int HouseNumber;

        public void ShowAddress()
        {
            Console.WriteLine($"{Region}, {District}, {Street} {HouseNumber}");
        }
    }

    public class Driver
    {
        public static string CompanyName = "SMART TAXI UZBEKISTAN";
        public static int DriverCounter = 0;

        public int Id { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string CarModel { get; set; }
        public DriverStatus Status { get; set; }
        public CarType CarType { get; set; }
        public DriverRank Rank { get; set; }

        private double _salary;
        private int _completedOrders;
        private double _rating;

        public Driver()
        {
            DriverCounter++;
            Status = DriverStatus.Free;
            Rank = DriverRank.Normal;
        }

        public Driver(int id, string fullName, string phoneNumber,
            string carModel, CarType carType)
        {
            this.Id = id;
            this.FullName = fullName;
            this.PhoneNumber = phoneNumber;
            this.CarModel = carModel;
            this.CarType = carType;
            this.Status = DriverStatus.Free;
            this.Rank = DriverRank.Normal;

            DriverCounter++;
        }

        public void AcceptOrder()
        {
            Status = DriverStatus.Busy;
        }

        public void FinishOrder()
        {
            Status = DriverStatus.Free;
            _completedOrders++;

            if (_completedOrders >= 1000)
                Rank = DriverRank.Platinum;
            else if (_completedOrders >= 500)
                Rank = DriverRank.Gold;
            else if (_completedOrders >= 100)
                Rank = DriverRank.Silver;
        }

        public void TakeBreak()
        {
            Status = DriverStatus.Resting;
        }

        public void BackToWork()
        {
            Status = DriverStatus.Free;
        }

        public void IncreaseSalary(double amount)
        {
            _salary += amount;
        }

        public int GetCompletedOrders()
        {
            return _completedOrders;
        }

        public void ShowInfo()
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Name: {FullName}");
            Console.WriteLine($"Phone: {PhoneNumber}");
            Console.WriteLine($"Car: {CarModel}");
            Console.WriteLine($"Status: {Status}");
            Console.WriteLine($"Type: {CarType}");
            Console.WriteLine($"Rank: {Rank}");
            Console.WriteLine("--------------------------------");
        }

        ~Driver()
        {
            Console.WriteLine("Driver object removed from memory...");
        }
    }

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