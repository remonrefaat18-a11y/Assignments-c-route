using Assignment_6;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_6
{
    internal class DeliveryCenter
    {
        private Shipment[] shipments = new Shipment[20];

        public string CenterName { get; set; }
        public Shipment this[int index]
        {
            get
            {
                if (index >= shipments.Length || index < 0)
                {
                    return default;
                }
                else { return shipments[index]; }
            }
            set
            {
                if (index >= shipments.Length || index < 0)
                {
                    return;
                }
                else { shipments[index] = value; }
            }

        }

        public Shipment this[string trachingCode]
        {
            get
            {
                Shipment shipment = new Shipment();
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i].TrackingCode == trachingCode)
                    {
                        shipment = shipments[i];
                        break;
                    }
                }
                if (shipment.TrackingCode is null)
                {
                    return default;
                }
                else
                {
                    return shipment;
                }
            }
        }

        public DeliveryCenter()
        {
        }

        private int countOfShipments = 0;
        public bool AddShipment(Shipment shipment)
        {
            if (countOfShipments == 20)
            {
                return false;
            }
            else
            {
                shipments[countOfShipments] = shipment;
                countOfShipments++;
                return true;
            }
        }
        public bool RemoveShipment(string trackingCode)
        {
            for(int i = 0; i < countOfShipments; i++)
            {
                if (shipments[i].TrackingCode== trackingCode)
                {
                    for (int j = i; j < countOfShipments - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }
                    countOfShipments--;
                    return true;
                }
            }
            return false;
        }
        public void PrintAllMethods()
        {
            for(int i=0;i< countOfShipments; i++)
            {
                
                if(shipments[i] is ExpressShipment expressShipment)
                {
                    Console.WriteLine("Express Shipment:");
                    expressShipment.PrintShipment();
                    Console.WriteLine($"Extra Fee: {expressShipment.ExtraFee}");
                    Console.WriteLine($"Estimated Cost: {expressShipment.EstimatedCost}");
                    Console.WriteLine("========================================================");
                }
                else if (shipments[i] is InternationalShipment internationalShipment)
                {
                    Console.WriteLine("International Shipment:");
                    internationalShipment.PrintShipment();
                    Console.WriteLine($"Destination Country: {internationalShipment.DestinationCountry}");
                    Console.WriteLine($"Customs Fee: {internationalShipment.CustomsFee}");
                    Console.WriteLine($"Estimated Cost: {internationalShipment.EstimatedCost}");
                    Console.WriteLine("========================================================");
                }
                else
                {
                    Console.WriteLine("Standard Shipment:");
                    shipments[i].PrintShipment();
                    Console.WriteLine($"Estimated Cost: {shipments[i].EstimatedCost}");
                    Console.WriteLine("========================================================");
                }
            }
        }


    }
}