using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_9
{
    public class InternationalShipment : Shipment, IInsurable, ITrackable
    {
        private decimal _customsFee;
        private string _destinationCountry;

        public InternationalShipment() : base()
        {

        }

        public InternationalShipment(string trackingCode) : base(trackingCode)
        {

        }
        public InternationalShipment(string trackingCode, string description, int weight, decimal deliveryFee)
                                 : base(trackingCode, description, weight, deliveryFee)
        {

        }

        public InternationalShipment(string trackingCode, string description, int weight, decimal deliveryFee, string city, string address, int buildingNumber)
                                   : base(trackingCode, description, weight, deliveryFee, city, address, buildingNumber)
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
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }

        public override string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        public decimal CalculateInsurance()
        {
            return (decimal)0.12 * EstimatedCost;
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Customs Report");
            Console.WriteLine($"The TrackingCode is {TrackingCode}\n" +
                $"The Description is {Description} \n" +
                $"The Weight is {Weight} \n" +
                $"The DeliveryFee is {DeliveryFee} \n" +
                $"The Destination is : \n" +
                $"The city is {Destination.City}\n" +
                $"The addreess is {Destination.Address}\n" +
                $"The building number is {Destination.BuildingNumber} " +
                $"The DestinationCountry is {DestinationCountry} " +
                $"The CustomsFee is {CustomsFee} " +
                $"The EstimatedCost is {EstimatedCost}");
        }


        public override void PrintShipment()
        {
            Console.WriteLine(" ");
            Console.WriteLine("InternationalShipment");
            Console.WriteLine(" ");
            Console.WriteLine($"The TrackingCode is {TrackingCode}\n" +
                $"The Description is {Description} \n" +
                $"The Weight is {Weight} KG \n" +
                $"The DeliveryFee is {DeliveryFee} EGP \n" +
                $"The DestinationCountry is {DestinationCountry} \n" +
                $"The CustomsFee is {CustomsFee} EGP \n" +
                $"The EstimatedCost is {EstimatedCost} EGP ");
            Console.WriteLine(" ");
        }
    }
}
