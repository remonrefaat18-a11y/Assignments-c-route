using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_9
{
    public class DeliveryAddress
    {
        public string City { get; set; }
        public string Address { get; set; }
        public int BuildingNumber { get; set; }

        public DeliveryAddress(string city, string address, int buildingNumber)
        {
            City = city;
            Address = address;
            BuildingNumber = buildingNumber;
        }
        public string GetFullAddress()
        {
            return $"The City is {City} , The Address is {Address} and The building number is {BuildingNumber}";
        }

    }
}
