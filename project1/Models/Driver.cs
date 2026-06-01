using SmartTaxiService;
using System;
using System.Collections.Generic;
using System.Text;

namespace project1.Models
{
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
}
