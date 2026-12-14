using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_10
{
    public class ClassConstraint<T> where T : class
    {
        public T Value { get; set; }
    }
}
