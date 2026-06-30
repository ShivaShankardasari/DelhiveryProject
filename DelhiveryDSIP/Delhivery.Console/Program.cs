using System;
using Delhivery.Data;
using Delhivery.Models;
using System.Collections.Generic;

namespace DelhiveryConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ✅ TOGGLE HERE
            bool useInMemory = false;   // true = memory | false = database

            ShipmentService service =
                new ShipmentService(new ShipmentRepository(), useInMemory);

            while (true)
            {
                Console.WriteLine("\n===== DELHIVERY SHIPMENT SYSTEM =====");
                Console.WriteLine("1. Book Shipment");
                Console.WriteLine("2. List Shipments");
                Console.WriteLine("3. Update Status");
                Console.WriteLine("4. Cancel Shipment");
                Console.WriteLine("5. Get Shipment By AWB");
                Console.WriteLine("0. Exit");

                Console.Write("Enter your choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Shipment shipment = new Shipment();

                        Console.Write("Enter AWB Number: ");
                        shipment.AWBNumber = Console.ReadLine();

                        Console.Write("Enter Sender Name: ");
                        shipment.SenderName = Console.ReadLine();

                        Console.Write("Enter Receiver Name: ");
                        shipment.ReceiverName = Console.ReadLine();

                        Console.Write("Enter Origin: ");
                        shipment.Origin = Console.ReadLine();

                        Console.Write("Enter Destination: ");
                        shipment.Destination = Console.ReadLine();

                        Console.Write("Enter Weight (Kg): ");
                        shipment.WeightKg = Convert.ToDouble(Console.ReadLine());

                        Console.Write("Enter Status: ");
                        shipment.Status = Console.ReadLine();

                        PrintResult(service.BookShipment(shipment));
                        break;

                    case 2:
                        var shipments = service.GetAll();

                        if (shipments.Count == 0)
                        {
                            Console.WriteLine("No Shipments Available.");
                        }
                        else
                        {
                            Console.WriteLine("\n------ Shipment List ------");

                            foreach (Shipment s in shipments)
                            {
                                Console.WriteLine("---------------------------------");
                                Console.WriteLine("Shipment Id   : " + s.ShipmentId);
                                Console.WriteLine("AWB Number    : " + s.AWBNumber);
                                Console.WriteLine("Sender Name   : " + s.SenderName);
                                Console.WriteLine("Receiver Name : " + s.ReceiverName);
                                Console.WriteLine("Origin        : " + s.Origin);
                                Console.WriteLine("Destination   : " + s.Destination);
                                Console.WriteLine("Weight        : " + s.WeightKg);
                                Console.WriteLine("Status        : " + s.Status);
                                Console.WriteLine("Booked At     : " + s.BookedAt);
                            }
                        }
                        break;

                    case 3:
                        Console.Write("Enter AWB Number: ");
                        string awb = Console.ReadLine();

                        Console.Write("Enter New Status: ");
                        string status = Console.ReadLine();

                        PrintResult(service.UpdateStatus(awb, status));
                        break;

                    case 4:
                        Console.Write("Enter Shipment Id: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        PrintResult(service.Cancel(id));
                        break;

                    case 5:
                        try
                        {
                            Console.Write("Enter AWB Number: ");
                            string searchAwb = Console.ReadLine();

                            Shipment s = service.GetByAWB(searchAwb);

                            Console.WriteLine("\n------ Shipment Details ------");
                            Console.WriteLine("Shipment Id   : " + s.ShipmentId);
                            Console.WriteLine("AWB Number    : " + s.AWBNumber);
                            Console.WriteLine("Sender Name   : " + s.SenderName);
                            Console.WriteLine("Receiver Name : " + s.ReceiverName);
                            Console.WriteLine("Origin        : " + s.Origin);
                            Console.WriteLine("Destination   : " + s.Destination);
                            Console.WriteLine("Weight        : " + s.WeightKg);
                            Console.WriteLine("Status        : " + s.Status);
                            Console.WriteLine("Booked At     : " + s.BookedAt);
                        }
                        catch (Exception ex)
                        {
                            PrintError(ex.Message);
                        }
                        break;

                    case 0:
                        Console.WriteLine("Thank You!");
                        return;

                    default:
                        Console.WriteLine("Invalid Choice.");
                        break;
                }
            }
        }

        // ✅ Success / Error unified handler
        static void PrintResult(string msg)
        {
            if (msg.Contains("Successfully"))
                Console.ForegroundColor = ConsoleColor.Green;
            else
                Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine(msg);
            Console.ResetColor();
        }

        static void PrintError(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(msg);
            Console.ResetColor();
        }
    }
}
