using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_ex2
{
    public abstract class DeliveryService : IDeliveryService
    {
        private decimal _Distance;
        public decimal Distance
        {
            get
            {
                return _Distance;
            }
            set
            {
                if (value < 1)
                {
                    throw new Exception("Invalid Distance");
                }
                else
                {
                    _Distance = value;
                }
            }
        }
        public DeliveryService(Decimal distance)
        {
            Distance = distance;
        }

        public abstract void CalculateCost();
    }

}
