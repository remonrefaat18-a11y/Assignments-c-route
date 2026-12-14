using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_9
{
    public class StandardShipment : Shipment, IInsurable, ITrackable
    {
        public StandardShipment() : base()
        {

        }

        public StandardShipment(string trackingCode) : base(trackingCode)
        {

        }
        public StandardShipment(string trackingCode, string description, int weight, decimal deliveryFee)
                                 : base(trackingCode, description, weight, deliveryFee)
        {

        }

        public StandardShipment(string trackingCode, string description, int weight, decimal deliveryFee, string city, string address, int buildingNumber)
                                     : base(trackingCode, description, weight, deliveryFee, city, address, buildingNumber)
        {

        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }

        public decimal CalculateInsurance()
        {
            return (decimal)0.05 * EstimatedCost;
        }

        public override string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready.";
        }

        public override void PrintShipment()
        {
            Console.WriteLine(" ");
            Console.WriteLine("StandardShipment");
            Console.WriteLine(" ");
            Console.WriteLine($"The TrackingCode is {TrackingCode}\n" +
                $"The Description is {Description} \n" +
                $"The Weight is {Weight} KG \n" +
                $"The DeliveryFee is {DeliveryFee} EGP \n" +
                $"The EstimatedCost is {EstimatedCost} EGP");
            Console.WriteLine(" ");


        }

    }
}
