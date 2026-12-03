using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_6
{
    internal class ExpressShipment:Shipment
    {
        private decimal _extraFee;
        public ExpressShipment(string trackingCode, string description, int weight,decimal deliveryFee, DeliveryAddress deliveryAddress)
                                   : base(trackingCode, description, weight, deliveryFee, deliveryAddress)
        {
        }
        public decimal ExtraFee {
            get { return _extraFee; }
            set
            {
                if (value >= 0)
                {
                    _extraFee = value;

                }
            }
         }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;

            }
        }
    }
}
