using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_01_C__adv
{
    class Container<T>
    {
        private T value;

        public void Add(T item)
        {
            value = item;
        }

        public T Get()
        {
            return value;
        }
    }
}
