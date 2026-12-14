using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_10
{
    public class StructConstraint<T> where T : struct
    {
        public T Value { get; set; }
    }
}
