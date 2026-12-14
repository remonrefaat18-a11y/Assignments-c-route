using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_9
{
    public abstract partial class Shipment
    {
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine(newStatus);
        }
    }
}
