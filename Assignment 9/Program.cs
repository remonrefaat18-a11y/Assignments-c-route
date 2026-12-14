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

            #region Q4 Extension Methods
            //a)An extension method is a special kind of static method that allows you to add new methods to an existing class without modifying the original class or creating a new derived class.
            //b)this
            //c)in a static class that is accessible to the class being extended.
            //d)no, it cannot access private members of the class being extended.
            #endregion

            #region Q5 Partial Classes and Partial Methods
            //a)A partial class is a class that can be split into multiple files
            //b)to allow multiple developers to work on the same class simultaneously or to organize large classes into smaller, more manageable files.
            //c)partial methods are methods that can be defined in one part of a partial class and implemented in another part of the same class. They allow for more flexible and modular code organization.
            //d)ti will be removed in compile time.
            #endregion
            #endregion

            #region Practical Questions
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Smart Delivery Management System");
            DeliveryUtilities.PrintSeparator();


            DeliveryCenter deliveryCenter = new DeliveryCenter();


            DeliveryUtilities.PrintSeparator();
            StandardShipment standardShipment1 = new StandardShipment("SH001", "Laptop", 3, 80, "Cairo", "Egypt",5);
            DeliveryUtilities.PrintSeparator();
            Shipment.TotalShipmentsCreated++;

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Creating Shipments...");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Standard Shipment Created");

            ExpressShipment expressShipment = new ExpressShipment("SH002", "Mobile Phone", 2, 60);
            expressShipment.ExtraFee = 30;
            deliveryCenter.AddShipment(expressShipment);
            Shipment.TotalShipmentsCreated++;
            Console.WriteLine("Express Shipment Created");

            InternationalShipment internationalShipment = new InternationalShipment("SH003", "Televison", 8, 120);
            internationalShipment.DestinationCountry = "Germany";
            internationalShipment.CustomsFee = 100;
            deliveryCenter.AddShipment(internationalShipment);
            Shipment.TotalShipmentsCreated++;
            Console.WriteLine("International Shipment Created\n");

            Shipment.GetTotalShipmentsCreated();



            //the assignment is to make two references to the same object so any change will affect both.
            //create an actual copy is to make another object with the same values as the original object so any change will not affect the other.
            // create a reference to the same object

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Object Copying");
            DeliveryUtilities.PrintSeparator();

            StandardShipment standardShipment2 = standardShipment1;
            Console.WriteLine("Original Shipment :" + standardShipment1.TrackingCode);
            Console.WriteLine("Assigned Shipment :" + standardShipment2.TrackingCode);
            Console.WriteLine($"Same Object : {standardShipment2 == standardShipment1}");

            // create an actual copy of the object
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Shallow Copy");
            DeliveryUtilities.PrintSeparator();

            StandardShipment standardShipment3 = (StandardShipment)standardShipment1.ShallowCopy();
            Console.WriteLine("Original Shipment Destination :" + standardShipment1.Destination.City);
            Console.WriteLine("Shallow Copied Shipment Destination :" + standardShipment3.Destination.City);
            Console.WriteLine("Changing copied shipment address...");
            standardShipment3.Destination.City = "Giza";
            Console.WriteLine("Original Shipment Destination :" + standardShipment1.Destination.City);
            Console.WriteLine("Shallow Copied Shipment Destination :" + standardShipment3.Destination.City);

            Console.WriteLine($"Same Destination : {standardShipment3.Destination == standardShipment1.Destination}");

            standardShipment1.Destination.City = "Cairo";
            // create an actual copy of the object and new references of the objects it refers to.

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Deep Copy");
            DeliveryUtilities.PrintSeparator();

            StandardShipment standardShipment4 = (StandardShipment)standardShipment1.DeepCopy();
            Console.WriteLine("Original Shipment Destination :" + standardShipment1.Destination.City);
            Console.WriteLine("Deep Copied Shipment Destination :" + standardShipment4.Destination.City);
            Console.WriteLine("Changing copied shipment address...");
            standardShipment4.Destination.City = "Giza";
            Console.WriteLine("Original Shipment Destination :" + standardShipment1.Destination.City);
            Console.WriteLine("Deep Copied Shipment Destination :" + standardShipment4.Destination.City);

            Console.WriteLine($"Same Destination : {standardShipment4.Destination == standardShipment1.Destination}");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Extension Methods");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine(standardShipment1.GetSummary());
            Console.WriteLine(expressShipment.GetSummary());
            Console.WriteLine(internationalShipment.GetSummary());

            Console.WriteLine($"{standardShipment1.TrackingCode} is Delivered: {standardShipment1.IsDelivered()}");
            Console.WriteLine($"{internationalShipment.TrackingCode} is Delivered: {internationalShipment.IsDelivered()}");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Tracking Status");
            DeliveryUtilities.PrintSeparator();

            internationalShipment.UpdateTrackingStatus();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Static Utilities");
            DeliveryUtilities.PrintSeparator();

            DeliveryUtilities.PrintSeparator();
            DeliveryUtilities.PrintSystemTitle();
            DeliveryUtilities.PrintSeparator();

            Shipment.GetTotalShipmentsCreated();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Assignment Completed");
            DeliveryUtilities.PrintSeparator();








            #endregion
        }
    }
}
