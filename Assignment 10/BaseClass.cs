using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_10
{
    public class BaseClass<T> where T : Animal
    {
        public void MakeSound(T animal)
        {
            animal.Eat();
        }
    }
}
