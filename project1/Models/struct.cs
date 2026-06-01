using System;
using System.Collections.Generic;
using System.Text;

namespace project1.Models
{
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
}
