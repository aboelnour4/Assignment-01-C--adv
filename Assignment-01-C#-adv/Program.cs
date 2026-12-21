using System.Data;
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


            #region Q7
            //Q7: What is the 'struct' constraint? Write an example 

            //struct constraint allows only value types such as int, double and bool

            //StructContainer<int> c1 = new StructContainer<int>();
            //c1.Value = 100;

            //StructContainer<double> c2 = new StructContainer<double>();
            //c2.Value = 11.5;

            //Console.WriteLine(c1.Value);
            //Console.WriteLine(c2.Value);


            #endregion


            #region Q8


            //ClassContainer<string> c1 = new ClassContainer<string>();

            //c1.Value = "Mahmoud";

            //Console.WriteLine(c1.Value);



            #endregion


            #region Q9
            //Q9: What is the 'new()' constraint? Write an example. 


            //  The new() constraint requires the type to have a public parameterless constructor

            //    class Factory<T> where T : new()
            //{
            //    public T Create()
            //    {
            //        return new T();
            //    }
            //}

            #endregion


            #region Q13
            // Q13: What does the 'default' keyword do in generics ?

            //  The default keyword returns the default value of a specified type

            #endregion


            #region Q14


        //Q14: Write a SafeList < T > that returns default when the index is
        //       invalid.
        //SafeList<int> numbers = new SafeList<int>();

        //    numbers.Add(10);
        //    numbers.Add(20);
        //    numbers.Add(30);

        //    Console.WriteLine(numbers.Get(0)); 
        //    Console.WriteLine(numbers.Get(1));  
        //    Console.WriteLine(numbers.Get(5));  
           
            #endregion















        }
    }
}