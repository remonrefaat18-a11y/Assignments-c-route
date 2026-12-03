namespace Assignment_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Questions
            //Q1)
            //a) a class is a reference type and a struct is a value type
            //b)they support inheritance, polymorphism, and reference types, making code easier to reuse, organize, maintain, and extend.

            //Q2)
            //a)shipment
            //b)ExpressShipment
            //c)TrachingCode
            //d)it allows code reuse and prevents duplicates
            #endregion

            #region  Practical Questions
            DeliveryCenter deliveryCenter = new DeliveryCenter();
            Console.WriteLine("Enter the Center Name");
            deliveryCenter.CenterName = Console.ReadLine();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter the shipment {i + 1} data");
                Console.WriteLine(" choose the number of The type of Shipment\n 1-StandardShipment \n 2-ExpressShipment \n 3-InternationalShipment");
                string thechoiceOfShipment = Console.ReadLine();

                Console.Write("Traching Code :");
                string trackingCode = Console.ReadLine();
                Console.Write("Discription :");
                string discription = Console.ReadLine();
                Console.Write("Weight :");
                int weight = int.Parse(Console.ReadLine());
                Console.Write("Delivery Fee :");
                decimal deliveryFee = decimal.Parse(Console.ReadLine());

                DeliveryAddress deliveryAddress = new DeliveryAddress();
                Console.Write("City:");
                deliveryAddress.City = Console.ReadLine();
                Console.Write("Address: ");
                deliveryAddress.Address = Console.ReadLine();
                Console.Write("Building Number: ");
                deliveryAddress.BuildingNumber = int.Parse(Console.ReadLine());

                
                if (thechoiceOfShipment == "1")
                {
                    Shipment shipment = new Shipment(trackingCode, discription, weight, deliveryFee, deliveryAddress);
                    bool isAdded = deliveryCenter.AddShipment(shipment);
                    if (isAdded == false)
                    {
                        Console.WriteLine("The Delivery center is full");
                    }

                }
                else if(thechoiceOfShipment == "2")
                {
                    ExpressShipment expressShipment = new ExpressShipment(trackingCode, discription, weight, deliveryFee, deliveryAddress); 
                    Console.Write("Extra Fee :");
                    expressShipment.ExtraFee = decimal.Parse(Console.ReadLine());
                    bool isAdded = deliveryCenter.AddShipment(expressShipment);
                    if (isAdded == false)
                    {
                        Console.WriteLine("The Delivery center is full");
                    }
                }

                else if (thechoiceOfShipment == "3")
                {
                    InternationalShipment internationalShipment = new InternationalShipment(trackingCode, discription, weight, deliveryFee, deliveryAddress);

                    Console.Write("Destination Country");
                    internationalShipment.DestinationCountry = Console.ReadLine();

                    Console.Write("CustomsFee");
                    internationalShipment.CustomsFee = decimal.Parse(Console.ReadLine());

                    bool isAdded = deliveryCenter.AddShipment(internationalShipment);
                    if (isAdded == false)
                    {
                        Console.WriteLine("The Delivery center is full");
                    }
                }

                Console.WriteLine("shipment added succseefully");
                Console.WriteLine("========================================");
            }

            deliveryCenter.PrintAllMethods();

            Console.Write("Enter a tracking code to search:");
            string inputTrackingCode = Console.ReadLine();
            Shipment searchedShipment = deliveryCenter[inputTrackingCode];

            if (searchedShipment.TrackingCode == null)
            {
                Console.WriteLine("shipment is not found");
            }
            else
            {
                Console.WriteLine("shipment is found : " + searchedShipment.TrackingCode + " - " + searchedShipment.Description);
            }

            Console.WriteLine("Enter the Tracking code to be removed :");
            string trackingCodeToRemove = Console.ReadLine();

            deliveryCenter.RemoveShipment(trackingCodeToRemove);

            deliveryCenter.PrintAllMethods();




            #endregion
        }
    }
}
