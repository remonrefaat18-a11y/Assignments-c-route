using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_6
{
    internal class InternationalShipment:Shipment
    {

        private decimal _customsFee;
        private string _destinationCountry;
        public InternationalShipment(string trackingCode, string description, int weight, decimal deliveryFee, DeliveryAddress deliveryAddress)
                                 : base(trackingCode, description, weight, deliveryFee, deliveryAddress)
        {
        }   
        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrEmpty(value))
                {
                    _destinationCountry = value;

                }
            }
        }

        public decimal CustomsFee
        {
            get { return _customsFee; } 
            set
            {
                if (value >= 0)
                {
                    _customsFee = value;

                }
            }
        }
         public override decimal EstimatedCost
         {
            get
            {
                return DeliveryFee + (Weight *5) +CustomsFee;

            }
        }





    
    }
}
