using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_9
{
    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment) {

            string summary = $" {shipment.TrackingCode} |{shipment.GetType().Name} |{shipment.Weight} kg | {shipment.GetTrackingStatus()}";
            return summary;
        }
        public static bool IsDelivered(this Shipment shipment)
        {
            if (shipment.GetTrackingStatus().Contains("Delivered"))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}
