using System.Numerics;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;
using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            // generic class is a class that works with different data types using type parameters.
            //1. Code reusability: Write one class that works with multiple data types.
            //2. Type safety: Prevents type errors at compile time.
            //3. Avoids casting: No need for explicit type conversions.
            //4. Flexibility: Allows the same class to handle different data types.
            #endregion

            #region Q2
            Container<int> container = new Container<int>();
            container.Add(5);
            container.Get(5);
            #endregion

            #region Q3
            //Multiple type parameters mean using more than one generic type in a class or method
            //allowing it to work with different data types.
            #endregion

            #region Q4
            int x = 9;
            int y = 7;
            Swap<int>(ref x,ref  y);
            //A generic method is a method that uses a type parameter to work with
            //different data types without writing separate methods for each type.
            #endregion

            #region Q5
            Console.WriteLine(FindMax<int>(5, 3));
            #endregion

            #region Q6
            //A generic interface is an interface that uses type parameters
            //to define methods or properties that can work with different data types.
            #endregion

            #region Q7
            //The struct constraint ensures that a generic type parameter accepts only value types
            //A(such as int, double, and bool), and does not accept reference types.
            StructConstraint<int> obj1 = new StructConstraint<int>();
            #endregion

            #region Q8
            //The class constraint ensures that a generic type parameter accepts
            //only reference types (such as string, arrays, and classes).
            ClassConstraint<string> obj2 = new ClassConstraint<string>();
            #endregion

            #region Q9
            //The new() constraint ensures that the generic type
            //has a public parameterless constructor, allowing us to create objects using new T().
            NewConstraint<Student> obj3 = new NewConstraint<Student>();
            Student student = obj3.CreateObject();
            #endregion

            #region Q10
            //The interface constraint ensures that a generic type parameter
            //implements a specific interface, allowing us to use its methods and properties.
            InterfaceConstraint<int> interfaceConstraint = new InterfaceConstraint<int>();
            Console.WriteLine(interfaceConstraint.Compare(5, 2));
            #endregion

            #region Q11
            //The base class constraint ensures that a generic type parameter
            //must inherit from a specific base class, allowing us to use its inherited members.
            BaseClass<Dog> baseClass1 = new BaseClass<Dog>();
            BaseClass<Animal> baseClass2 = new BaseClass<Animal>();
            #endregion

            #region Q12
            //Multiple constraints can be applied to a generic type parameter
            //using the where keyword, separating each constraint with a comma.
            #endregion

            #region Q13
            //The default keyword returns the default value of a generic type
            //The value depends on the type ( 0 for int, null for reference types).
            #endregion

            #region Q14
            //I do it in class.
            #endregion

            #region Q15
            //Covariance allows using a more derived type instead of a less derived type
            //The out keyword is used to enable covariance in generic interfaces
            #endregion

            #region Q16
            //Contravariance allows using a less derived type instead of a more derived type.
            //The in keyword is used to enable contravariance in generic interfaces
            #endregion

            #region Q17
            //Covariance (out)       	        Contravariance (in)
            //Works with output types.	        Works with input types.
            //Allows more derived types.	    Allows less derived types.
            //Converts from derived to base.    Converts from base to derived
            #endregion

            #region Q18
            //Static members in generic types belong to each constructed type separately.
            //Each type argument has its own copy of the static member.
            #endregion

            #region Q19
            //You can inherit from a generic class by specifying its type parameter or
            //providing a specific data type when declaring the derived class.
            #endregion

            #region Q20
            GenericCache<string, int> cache = new GenericCache<string, int>();

            cache.Add("Age", 22, 10);

            Console.WriteLine(cache.Get("Age"));      
            Console.WriteLine(cache.Contains("Age")); 

            cache.Remove("Age");
            #endregion

        }
        //Generic method creation
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }

        public static T FindMax<T>(T a, T b) where T : IComparable<T>
        {
            return a.CompareTo(b) > 0 ? a : b;
        }



    }
}
