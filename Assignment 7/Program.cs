namespace Assignment_7
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Theoretical Questions
            //Q1
            //a)Method Overloading: Defining multiple methods with the same name but different parameters in the same class.
            //Method Overriding: Redefining a base class method in a derived class using override with the same signature.
            //b)Static Binding (Early Binding): The method call is determined at compile time.
            //Dynamic Binding (Late Binding): The method call is determined at runtime based on the actual object type, using virtual and override.

            //Q2
            //a)It prevents the class from being inherited by other classes.
            //b)Sealed Class: Prevents inheritance.
            //Sealed Method: Prevents further overriding in derived classes.
            //c)No.A sealed method cannot be overridden because it prevents derived classes from changing its implementation. It must be an override method that is marked sealed to prevent further overriding.


            #endregion
            #region practical questions
            Driver driver = new Driver()
            {
                FullName = "Ahmed Mohamed",
                DriverId = "D12345",
                PhoneNumber = 1234567890
            };

            DeliveryCenter deliveryCenter = new DeliveryCenter();
            deliveryCenter.Driver = driver;

            StandardShipment standardShipment = new StandardShipment("SH001", "Laptop", 3, 80);
            deliveryCenter.AddShipment(standardShipment);

            ExpressShipment expressShipment = new ExpressShipment("SH002", "Mobile Phone", 2, 60);
            expressShipment.ExtraFee = 30;
            deliveryCenter.AddShipment(expressShipment);

            InternationalShipment internationalShipment = new InternationalShipment("SH003", "Televison", 8, 120);
            internationalShipment.DestinationCountry = "Germany";
            internationalShipment.CustomsFee = 100;
            deliveryCenter.AddShipment(internationalShipment);

            Console.WriteLine("===============================================");
            Console.WriteLine(" ");
            Console.WriteLine("Delivery Center");
            Console.WriteLine(" ");
            Console.WriteLine("===============================================");
            Console.WriteLine(" ");
            Console.WriteLine(" ");
            Console.WriteLine("Driver: " + deliveryCenter.Driver.FullName);
            Console.WriteLine(" ");
            Console.WriteLine(" ");
            Console.WriteLine("-----------------------------------------------");

            deliveryCenter.PrintAllShipments();

            Console.WriteLine("===============================================");
            Console.WriteLine(" ");
            Console.WriteLine("Printing using delivery helper....");
            Console.WriteLine(" ");
            DeliveryHelper.PrintShipmentDetails(standardShipment);
            Console.WriteLine(" ");
            DeliveryHelper.PrintShipmentDetails(expressShipment);
            Console.WriteLine(" ");
            DeliveryHelper.PrintShipmentDetails(internationalShipment);
            Console.WriteLine(" ");
            Console.WriteLine("===============================================");

            //version one for update methood that takes the updated weight only and updates the original weight.
            //version two for update methood that takes the updated weight and extra weight and updates the original weight by summing them.
            Console.WriteLine("Updating shipment weights...");
            Console.WriteLine(" ");
            Console.WriteLine("original weight: " + standardShipment.Weight);
            Console.WriteLine(" ");
            standardShipment.UpdateWeight(5);
            Console.WriteLine("updated weight: " + standardShipment.Weight);
            Console.WriteLine(" ");
            standardShipment.UpdateWeight(5,0.5m);
            Console.WriteLine("Updated Weight After Packing : " + standardShipment.Weight);
            Console.WriteLine("===============================================");

            Console.WriteLine("Printing Using Shipment[]...");
            Console.WriteLine(" ");
            Shipment[] shipments = new Shipment[] { standardShipment, expressShipment, internationalShipment };
            foreach(Shipment shipment in shipments)
            {
                shipment.PrintShipment();
                Console.WriteLine(" ");
            }

            //A sealed class cannot be inherited by another class.
            //A sealed method prevents derived classes from overriding it again. It must be an override method.





            #endregion
        }
    }
}
