namespace Assignment_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region therotical part
            // Q1. Abstraction

            // a)Abstraction is hiding implementation details and showing only the essential features of an object.

            // b) Because it reduces complexity, hides unnecessary details, and makes code easier to maintain.

            // Q2. Abstract Classes vs. Interfaces

            // a) Abstract Class: Can contain abstract and non-abstract methods, fields, properties, and constructors.
            // Interface: Defines a contract that classes must implement.

            // b)When different classes need to share the same behavior without sharing a common base class.

            // c)A class cannot inherit from multiple classes in C#.
            // A class can implement multiple interfaces.


            #endregion



            #region practical part
            DeliveryCenter deliveryCenter = new DeliveryCenter();

            StandardShipment standardShipment = new StandardShipment("SH001", "Laptop", 3, 80);
            deliveryCenter.AddShipment(standardShipment);

            ExpressShipment expressShipment = new ExpressShipment("SH002", "Mobile Phone", 2, 60);
            expressShipment.ExtraFee = 30;
            deliveryCenter.AddShipment(expressShipment);

            InternationalShipment internationalShipment = new InternationalShipment("SH003", "Televison", 8, 120);
            internationalShipment.DestinationCountry = "Germany";
            internationalShipment.CustomsFee = 100;
            deliveryCenter.AddShipment(internationalShipment);

            deliveryCenter.PrintAllShipments();

            Console.WriteLine("=========================================");

            deliveryCenter.PrintTrackingStatuses();

            Console.WriteLine("=========================================");

            deliveryCenter.PrintInsurances();

            Console.WriteLine("=========================================");

            Console.WriteLine("printing tracking status from  ITrackable[]....\n");

            ITrackable[] trackables = { standardShipment, expressShipment, internationalShipment };

            foreach(ITrackable trackable in trackables)
            {
                if (trackable != null)
                {
                    Console.WriteLine(trackable.GetTrackingStatus() + " \n");
                }
            }
            Console.WriteLine("=========================================");

            Console.WriteLine("printing tracking status from   IInsurable[]....\n");

            IInsurable[] insurables = { standardShipment, expressShipment, internationalShipment };

            foreach (IInsurable insurable in insurables)
            {
                if (insurable != null)
                {
                    Console.WriteLine(insurable.GetType().Name + " Insurance: " + insurable.CalculateInsurance() + " EGP\n");
                }
            }
            #endregion


        }
    }
}
