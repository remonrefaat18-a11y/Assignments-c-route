using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_7
{

    internal class DeliveryCenter
    {
        private Shipment[] shipments = new Shipment[20];

        public Driver Driver { get; set; }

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
            for (int i = 0; i < countOfShipments; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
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
        public void PrintAllShipments()
        {
           foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    Console.WriteLine("--------------------");
                }
            }
        }


    }
}
