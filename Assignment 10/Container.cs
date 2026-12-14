using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_10
{
    public class Container<T>
    {
        public void Add(T item)
        {
            Console.WriteLine($"Item: {item}");
        }

        public T Get(T item)
        {
            return item;
        }
    }
}
