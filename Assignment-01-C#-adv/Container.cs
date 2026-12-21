using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_01_C__adv
{
    class ClassContainer<T> where T : class
    {
        public T Value { get; set; }
    }
}
