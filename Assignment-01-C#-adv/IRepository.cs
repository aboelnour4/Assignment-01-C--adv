using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_01_C__adv
{
    interface IRepository<T>
    {
        void Add(T item);
        T Get(int id);
        void Delete(int id);
    }
}
