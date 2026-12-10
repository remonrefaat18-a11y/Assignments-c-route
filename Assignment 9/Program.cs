using Assignment_9;
namespace Assignment_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Questions
            #region Q1 Object Copying
            //a) it copies the reference of the object.
            //b)No, it does not create a new object in memory. It only copies the reference of the object.
            //c)Coping an object itself means creating a new object in memory and copying the values of the original object to the new object.
            #endregion

            #region Q2 Shallow Copy vs Deep Copy
            //a)Shallow copy :it takes a copy of the subject itself and the references of the objects it refers to.
            //b)Deep copy: it takes a copy of the subject itself and creates new copies of the objects it refers to.
            //c)it takes a copy of the reference of them.
            //d)it creates new refernces of them.
            //e)when we want to create an object is similar to the original object that has a refernce to anything and we need to change the value of that refernce.
            #endregion

            #region Q3 Static Members
            //a)A static field is a variable that is shared among all instances of a class and can be accessed without creating an instance of the class.
            //b)A static method is a method that belongs to the class itself rather than an instance of the class. It can be called without creating an instance of the class.
            //c)A static constructor is a special method that is called automatically when the class is first loaded into memory. It is used to initialize static fields or perform other one-time setup tasks for the class.
            //d)A static class is a class that can only contain static members and cannot be instantiated. It is used to group related static methods and fields together.
            #endregion
            #endregion

            #region Practical Questions
            DeliveryUtilities.PrintSeparator();
            DeliveryUtilities.PrintSystemTitle();
            DeliveryUtilities.PrintSeparator();

            DeliveryCenter deliveryCenter = new DeliveryCenter();

            StandardShipment standardShipment1 = new StandardShipment("SH001", "Laptop", 3, 80, "Cairo", "Egypt",5);
            Shipment.TotalShipmentsCreated++;

            //the assignment is to make two references to the same object so any change will affect both.
            //create an actual copy is to make another object with the same values as the original object so any change will not affect the other.
            // create a reference to the same object
            StandardShipment standardShipment2 = standardShipment1;
            Console.WriteLine(standardShipment1.TrackingCode);
            Console.WriteLine(standardShipment2.TrackingCode);
            Console.WriteLine(standardShipment2==standardShipment1);

            // create an actual copy of the object
            StandardShipment standardShipment3 = (StandardShipment)standardShipment1.ShallowCopy();
            Console.WriteLine(standardShipment1.Destination.City);
            Console.WriteLine(standardShipment3.Destination.City);
            standardShipment3.Destination.City = "Giza";
            Console.WriteLine(standardShipment1.Destination.City);
            Console.WriteLine(standardShipment3.Destination.City);

            Console.WriteLine(standardShipment3.Destination==standardShipment1.Destination);


            // create an actual copy of the object and new references of the objects it refers to.
            standardShipment1.Destination.City = "Cairo";

            StandardShipment standardShipment4 = (StandardShipment)standardShipment1.DeepCopy();
            Console.WriteLine(standardShipment1.Destination.City);
            Console.WriteLine(standardShipment4.Destination.City);
            standardShipment4.Destination.City = "Giza";
            Console.WriteLine(standardShipment1.Destination.City);
            Console.WriteLine(standardShipment4.Destination.City);

            Console.WriteLine(standardShipment4.Destination == standardShipment1.Destination);


            ExpressShipment expressShipment = new ExpressShipment("SH002", "Mobile Phone", 2, 60);
            expressShipment.ExtraFee = 30;
            deliveryCenter.AddShipment(expressShipment);
            Shipment.TotalShipmentsCreated++;

            InternationalShipment internationalShipment = new InternationalShipment("SH003", "Televison", 8, 120);
            internationalShipment.DestinationCountry = "Germany";
            internationalShipment.CustomsFee = 100;
            deliveryCenter.AddShipment(internationalShipment);
            Shipment.TotalShipmentsCreated++;





            #endregion
        }
    }
}
