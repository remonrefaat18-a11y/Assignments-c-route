using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_10
{
    public class InterfaceConstraint<T> where T : IComparable<T>
    {
        public bool Compare(T a, T b)
        {
            return a.CompareTo(b) > 0;
        }
    }
}
