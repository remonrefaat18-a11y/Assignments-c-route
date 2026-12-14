using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_9
{
    public class ExpressShipment : Shipment, IInsurable, ITrackable
    {
        private decimal _extraFee;

        public ExpressShipment() : base()
        {

        }

        public ExpressShipment(string trackingCode) : base(trackingCode)
        {

        }
        public ExpressShipment(string trackingCode, string description, int weight, decimal deliveryFee)
                                   : base(trackingCode, description, weight, deliveryFee)
        {

        }

        public ExpressShipment(string trackingCode, string description, int weight, decimal deliveryFee, string city, string address, int buildingNumber)
                                    : base(trackingCode, description, weight, deliveryFee, city, address, buildingNumber)
        {

        }

        public decimal ExtraFee
        {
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

        public decimal CalculateInsurance()
        {
            return (decimal)0.08 * EstimatedCost;
        }

        public override string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }

        public override void PrintShipment()
        {
            Console.WriteLine(" ");
            Console.WriteLine("ExpressShipment");
            Console.WriteLine(" ");
            Console.WriteLine($"The TrackingCode is {TrackingCode}\n" +
                $"The Description is {Description} \n" +
                $"The Weight is {Weight} KG \n" +
                $"The DeliveryFee is {DeliveryFee} EGP \n" +
                $"The ExtraFee is {ExtraFee} EGP \n" +
                $"The EstimatedCost is {EstimatedCost} EGP ");
            Console.WriteLine(" ");

        }

    }
}
