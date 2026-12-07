using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_8
{
    public class Driver
    {
        private string _fullName;
        private string _driverId;
        private int _phoneNumber;

        public string FullName
        {
            get { return _fullName; }
            set { _fullName = value; }
        }
        public string DriverId
        {
            get { return _driverId; }
            set { _driverId = value; }
        }
        public int PhoneNumber
        {
            get { return _phoneNumber; }
            set { _phoneNumber = value; }
        }
    }
}

