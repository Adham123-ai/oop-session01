using System.ComponentModel.DataAnnotations;

namespace oop_session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Part 01 : Theoretical Questions
            #region Q1
            ///a) When a struct variable is copied, a new independent copy of the value is created.
            ///Modifying the copy does not affect the original variable.


            ///b)When a class variable is copied, only the reference is copied, not the actual object.
            ///Both variables refer to the same object in memory.
            ///Therefore, modifying the object through one variable affects the other variable.
            #endregion
            #region Q2
            ///a) 
            ///1. Public fields allow direct access to internal data.
            ///2.There is no data validation, so invalid values can be assigned.
            ///3.There is no control over how the fields are modified, which can lead to inconsistent data.
            ///b)
            ///Private fields hide the internal data, while public properties provide controlled access to read and modify the fields.
            ///Properties can also include validation to prevent invalid values and maintain data consistency.

            #endregion
            #region Q3
           /// DeliveryCenter center = new DeliveryCenter();

            // b and c) Read data for three shipments
           /// for (int i = 0; i < 3; i++)
           /// {
            ///    Console.Write("City: ");
                ///string city = Console.ReadLine();

                ///Console.Write("Street: ");
               /// string street = Console.ReadLine();

               /// Console.Write("Building Number: ");
               /// int buildingNumber = Convert.ToInt32(Console.ReadLine());

                // Create DeliveryAddress
                ///DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);

                // Create Shipment
              ///  Shipment shipment = new Shipment( trackingCode, description,  weight, deliveryFee, address);

                // Add Shipment
               /// bool added = center.AddShipment(shipment);

               /// if (added)
               /// {
                  ///  Console.WriteLine("Shipment Added Successfully!");
                ///}
                ///else
                ///{
                    ///Console.WriteLine("Delivery Center is Full!");
                ///}
           /// }

            // d) Print three shipments using Integer Indexer
           /// Console.WriteLine("\n========== ALL SHIPMENTS ==========");

           /// for (int i = 0; i < 3; i++)
            ///{
                ///Console.WriteLine($"\nShipment {i + 1}:");

                ///Shipment currentShipment = center[i];

                ///if (currentShipment.TrackingCode != null)
                ///{
                ///    currentShipment.PrintShipment();
             ///   }
           /// }

            // e) Ask user for Tracking Code
           /// Console.WriteLine("\nEnter Tracking Code to Search:");
           /// string searchCode = Console.ReadLine();

            // f) Search using String Indexer
            ///Shipment foundShipment = center[searchCode];

            // g) Print if found
           /// Console.WriteLine("\n========== SEARCH RESULT ==========");

           /// if (foundShipment.TrackingCode != null)
           /// {
               /// foundShipment.PrintShipment();
            ///}
            ///else
            ///{
                ///Console.WriteLine("Shipment not found.");
           /// }

            // h) Demonstrate DeliveryAddress Struct Copy Behavior
           //// Console.WriteLine("\n========== STRUCT COPY DEMO ==========");

           /// DeliveryAddress address1 = new DeliveryAddress( "Alexandria","Smouha", 15 );

           /// DeliveryAddress address2 = address1;

            // Modify the copy
           /// address2 = new DeliveryAddress( "Cairo", "Nasr City",20 );

            ///Console.WriteLine("\nOriginal Address:");
            ///Console.WriteLine(address1.GetFullAddress());

            ///Console.WriteLine("\nCopied Address:");
           /// Console.WriteLine(address2.GetFullAddress());
            #endregion

        }


    }
    }

