using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_01_C__adv
{
    class StructContainer<T> where T : struct
    {
        public T Value { get; set; }
    }
}
