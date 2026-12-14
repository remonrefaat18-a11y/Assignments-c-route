using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_10
{
    public class NewConstraint<T> where T : new()
    {
        public T CreateObject()
        {
            return new T();
        }
    }
}
