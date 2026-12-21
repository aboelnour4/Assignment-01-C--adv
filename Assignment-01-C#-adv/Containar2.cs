using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_01_C__adv
{
    class Container2<T> where T : struct
    {
        public T Value { get; set; }
    }
}
