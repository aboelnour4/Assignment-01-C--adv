using System.Reflection.Metadata;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment_01_C__adv
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1

            //  Q1: What is a generic class? Why use generics?

            //A Generic Class is a class that works with different data types using a type parameter T
            //We use Generics for
            //Code reusability
            //Type safety
            //Reducing code duplication.

            //------------------------------------------------

            #endregion

            #region Q2


            //Q2: Write a generic class Container<T> with Add and Get methods


            //Container<int> container = new Container<int>();

            //container.Add(100);

            //Console.WriteLine(container.Get());


            #endregion


            #region Q3
            //Pair<int, string> pair = new Pair<int, string>();

            //pair.Key = 1;
            //pair.Value = "AboElnour";

            //Console.WriteLine(pair.Key);
            //Console.WriteLine(pair.Value);










            #endregion


            #region Q4


            // Q4: What is a generic method? Write Swap<T> method

            // generic method is a method that works with different data types using a type parameter T
            //static void Swap<T>(ref T a, ref T b)
            //{
            //    T temp = a;
            //    a = b;
            //    b = temp;
            //}










            #endregion


            #region Q5
            //static T FindMax<T>(T a, T b) where T : IComparable<T>
            //{
            //    return a.CompareTo(b) > 0 ? a : b;
            //}

            //Console.WriteLine(FindMax(10, 20));
            //Console.WriteLine(FindMax(50, 30));




            #endregion

            #region Q6
            //Q6: What is a generic interface? Write IRepository<T>.  

            // generic Interface is an interface that uses a type parameter T to work with different data types




            #endregion



















        }
    }
}
