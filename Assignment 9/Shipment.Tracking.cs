using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_9
{
    public abstract partial class Shipment {
        public virtual string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready.";
        }

        public void UpdateTrackingStatus()
        {
            OnTrackingStatusChanged($"Tracking status changed to: Out For Delivery");
        }

    }


}
