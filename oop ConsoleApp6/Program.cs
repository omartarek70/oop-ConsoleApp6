using oop_ConsoleApp6.Model;

namespace oop_ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Part1_Q1();
            Part1_Q2();
            Part2_DeliveryAddressCopyDemo();
            RunDeliveryCenterConsoleApp();
        }
        #region Part 1 - Question 1: What happens when a DeliveryAddress/Customer variable is copied?
        static void Part1_Q1()
        {
            Console.WriteLine("==== Part 1 - Question 1 ====");
            Console.WriteLine("a) DeliveryAddress is a struct (value type). Copying it into another");
            Console.WriteLine("   variable copies ALL of its fields into a brand-new, independent value.");
            Console.WriteLine("   Modifying the copy does NOT change the original, since the two");
            Console.WriteLine("   variables no longer share any memory.");
            Console.WriteLine();
            Console.WriteLine("b) Customer is a class (reference type). Copying it only copies the");
            Console.WriteLine("   reference, not the object. Both variables end up pointing at the SAME");
            Console.WriteLine("   object, so a change made through one variable is visible through the");
            Console.WriteLine("   other variable too.");
            Console.WriteLine();
        }
        #endregion

        #region Part 1 - Question 2: Encapsulation problems in the original Shipment struct
        static void Part1_Q2()
        {
            Console.WriteLine("==== Part 1 - Question 2 ====");
            Console.WriteLine("a) Problems with the original Shipment struct (all fields public):");
            Console.WriteLine("   1) No validation — Weight/DeliveryFee can be set to 0 or negative, and");
            Console.WriteLine("      Description can be set to null/empty, with nothing stopping it.");
            Console.WriteLine("   2) No read-only protection — TrackingCode should be fixed after");
            Console.WriteLine("      creation, but a public field lets any code overwrite it anytime.");
            Console.WriteLine("   3) No control over internal representation — the fields are exposed");
            Console.WriteLine("      directly, so the struct can never change how it stores data later");
            Console.WriteLine("      without breaking every piece of code that uses it.");
            Console.WriteLine();
            Console.WriteLine("b) Private fields + public properties fix this by putting a controlled");
            Console.WriteLine("   'gate' in front of each field: the property's get/set can validate");
            Console.WriteLine("   input and keep the previous valid value on failure, expose some members");
            Console.WriteLine("   as read-only from the outside (get-only or private set), and let the");
            Console.WriteLine("   internal storage evolve without changing the public API.");
            Console.WriteLine();
        }
        #endregion

        #region Part 2 - Item 1: DeliveryAddress struct copy behavior demo
        static void Part2_DeliveryAddressCopyDemo()
        {
            Console.WriteLine("==== Part 2 - DeliveryAddress copy demo ====");
            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir", 15);
            DeliveryAddress copy = original; 

            copy.City = "Cairo";
            copy.Street = "Makram Ebeid";
            copy.BuildingNumber = 20;

            Console.WriteLine($"Original Address: {original.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {copy.GetFullAddress()}");
            Console.WriteLine();
        }
        #endregion

        #region Part 2 - Item 6: Full console application (DeliveryCenter, 3 shipments, search, copy demo)
        static void RunDeliveryCenterConsoleApp()
        {
            Console.WriteLine("==== Smart Delivery Management System ====");
            DeliveryCenter center = new DeliveryCenter();

            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"Enter Shipment {i} Data");

                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine();

                Console.Write("Description: ");
                string description = Console.ReadLine();

                Console.Write("Weight: ");
                double weight = double.Parse(Console.ReadLine());

                Console.Write("Delivery Fee: ");
                decimal deliveryFee = decimal.Parse(Console.ReadLine());

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                Console.Write("Building Number: ");
                int buildingNumber = int.Parse(Console.ReadLine());

                DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
                Shipment shipment = new Shipment(trackingCode, description, weight, deliveryFee, address);

                bool added = center.AddShipment(shipment);
                Console.WriteLine(added ? "Shipment added successfully." : "Delivery center is full.");
                Console.WriteLine();
            }

            Console.WriteLine("--- All Shipments ---");
            for (int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
                Console.WriteLine();
            }

            Console.Write("Enter a tracking code to search: ");
            string searchCode = Console.ReadLine();
            Shipment found = center[searchCode];

            if (found.TrackingCode != null)
                Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
            else
                Console.WriteLine("Shipment not found.");
        }
        #endregion
    }
}
