using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_8
{
    public class DeliveryCenter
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

        public void PrintTrackingStatuses()
        {
            Console.WriteLine("Tracking Status\n");

            foreach (ITrackable trackable in shipments)
            {
                if (trackable != null)
                {
                    Console.WriteLine(trackable.GetTrackingStatus()+" \n");
                }
                
                
            }
        }

        public void PrintInsurances()
        {
            Console.WriteLine("Insurance\n");

            foreach (IInsurable insurable in shipments)
            {
                if (insurable != null)
                {
                    Console.WriteLine(insurable.GetType().Name + " Insurance: " + insurable.CalculateInsurance() + " EGP\n");
                }
                
            }
        }

        
    }
}
