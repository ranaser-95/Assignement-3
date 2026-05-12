using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_ex2
{
    public class Bike : DeliveryService
    {
        public decimal ratePerKm = 2;
        public Bike(decimal distance) : base(distance)
        {
        }

        public override void CalculateCost()
        {
            decimal TotalCost = Distance * ratePerKm;
            Console.WriteLine($"Delivery cost for Bike: {TotalCost} JOD");
        }
    }
}
