using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_ex2
{
    public class Drone : DeliveryService
    {
        public decimal ratePerKm = 5;

        public Drone (decimal distance) : base(distance)
        {
        }

        public override void CalculateCost()
        {
            decimal TotalCost = Distance * ratePerKm;
            
            Console.WriteLine($"Delivery cost for Drone: {TotalCost} JOD");
        }
    }
}
