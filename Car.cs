using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_ex2
{
    public class Car : DeliveryService
    {
        public decimal ratePerKm = 3;

        public Car(decimal distance) : base(distance)
        {
        }

        public override void CalculateCost()
        {
            decimal TotalCost = Distance * ratePerKm;
            Console.WriteLine($"Delivery cost for Car: {TotalCost} JOD");
        }
    }
}
