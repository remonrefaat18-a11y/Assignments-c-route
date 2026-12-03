using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_7
{
    public struct DeliveryAddress
    {
        public string City;
        public string Address;
        public int BuildingNumber;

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
