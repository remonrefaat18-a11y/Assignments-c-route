using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_9
{
    public abstract partial class Shipment
    {
        public static int TotalShipmentsCreated;
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;
        public DeliveryAddress Destination { get; set; }
        public string TrackingCode
        {
            get { return _trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _trackingCode = value;
                }
            }
        }
        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value;
                }
            }
        }

        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                {
                    _weight = value;
                }
            }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    _deliveryFee = value;
                }
            }
        }

        public abstract decimal EstimatedCost { get; }

        public Shipment()
        {

        }
        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized\r\n");
        }

        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "unknown";
            Weight = 1;
            DeliveryFee = 50;
            
        }
        public Shipment(string trackingCode, string description, int weight, decimal deliveryFee)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }

        public Shipment(string trackingCode, string description, int weight, decimal deliveryFee, string city, string address, int buildingNumber)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = new DeliveryAddress(city, address, buildingNumber);
        }

        public void UpdateWeight(int newWeight)
        {
            if (newWeight > 0)
            {
                Weight = newWeight;
            }
        }

        public void UpdateWeight(int newWeight, decimal extraWeight)
        {
            if (newWeight > 0)
            {
                Weight = newWeight + extraWeight;
            }
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public abstract void PrintShipment();

        public Shipment ShallowCopy() // the same as  CopyShipment() method.
        {
            return (Shipment)this.MemberwiseClone();
        }

        public Shipment DeepCopy()
        {
            Shipment deepCopy = (Shipment)this.MemberwiseClone();
            deepCopy.Destination = new DeliveryAddress(Destination.City, Destination.Address, Destination.BuildingNumber);
            return deepCopy;

        }

        public static void GetTotalShipmentsCreated()
        {
            Console.WriteLine($"Total Shipments Created : {TotalShipmentsCreated}");
        }

        partial void OnTrackingStatusChanged(string newStatus);




    }
}
