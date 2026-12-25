namespace GN50_C_OOP05;

// Shape required by the instructor's recording: one repository per assignment, each numbered
// requirement inside a #region with the requirement text from the sheet above it.

#region Requirement 7
// 7 Static Class Create a static class named DeliveryUtilities. Add static methods:
// PrintSeparator() and PrintSystemTitle(). Use these methods throughout Main() instead of
// repeatedly writing the same separator/title code.
public static class DeliveryUtilities
{
    public static void PrintSeparator() => Console.WriteLine("==========================================");

    public static void PrintTitle(string title)
    {
        PrintSeparator();
        Console.WriteLine(title);
        PrintSeparator();
    }

    public static void PrintSystemTitle() => PrintTitle("Smart Delivery Management System");
}
#endregion

#region Requirement 8
// 8 Extension Methods Create a static class named ShipmentExtensions. Add string
// GetSummary(this Shipment shipment). The summary must contain Tracking Code, Shipment Type,
// Weight, and Tracking Status. Add bool IsDelivered(this Shipment shipment). Return true only when
// the tracking status is Delivered.
public static class ShipmentExtensions
{
    public static string GetSummary(this Shipment shipment) =>
        $"{shipment.TrackingCode} | {shipment.ShipmentType} | {shipment.Weight} KG | {shipment.TrackingStatus}";

    public static bool IsDelivered(this Shipment shipment) => shipment.TrackingStatus == "Delivered";
}
#endregion

internal class Program
{
    #region Requirement 11
    // 11 Main() Checklist Demonstrate reference assignment between two shipment variables. Demonstrate
    // that reference assignment does not create a new object. Create a Shallow Copy using
    // MemberwiseClone(). Demonstrate that the shallow copy shares the same DeliveryAddress. Create a
    // Deep Copy. Demonstrate that the deep copy has an independent DeliveryAddress. Add and
    // demonstrate the static shipment counter. Demonstrate the static constructor. Call
    // GetTotalShipmentsCreated(). Create and use DeliveryUtilities. Create and use
    // ShipmentExtensions. Demonstrate GetSummary(). Demonstrate IsDelivered(). Split Shipment into
    // partial class files. Implement and demonstrate the partial method. Make sure all functionality
    // from Assignment 04 still works.
    static void Main(string[] args)
    {
        DeliveryUtilities.PrintSystemTitle();

        DeliveryUtilities.PrintTitle("Creating Shipments...");
        var standard = new StandardShipment("SH001", "Laptop", 3m, 80m, new DeliveryAddress("Cairo", "Tahrir", 12));
        var express = new ExpressShipment("SH002", "Mobile Phone", 2m, 60m, new DeliveryAddress("Cairo", "Nasr City", 8), 20m);
        var international = new InternationalShipment("SH003", "Spare parts", 8m, 100m, new DeliveryAddress("Dubai", "Sheikh Zayed Rd", 5), "UAE", 150m);
        Console.WriteLine("Standard Shipment Created");
        Console.WriteLine("Express Shipment Created");
        Console.WriteLine("International Shipment Created");
        Console.WriteLine();
        Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
        Console.WriteLine();

        DeliveryUtilities.PrintTitle("Object Copying");
        var assigned = standard;
        Console.WriteLine($"Original Shipment : {standard.TrackingCode}");
        Console.WriteLine($"Assigned Shipment : {assigned.TrackingCode}");
        Console.WriteLine();
        Console.WriteLine($"Same Object : {ReferenceEquals(standard, assigned)}");
        Console.WriteLine();

        var copied = standard.CopyShipment();
        Console.WriteLine($"Copied Shipment   : {copied.TrackingCode}");
        Console.WriteLine($"Same Object : {ReferenceEquals(standard, copied)}");
        Console.WriteLine();

        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Shallow Copy");
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
        var shallow = standard.ShallowCopy();
        Console.WriteLine($"Copied Shipment Address   : {shallow.Destination.City}");
        Console.WriteLine();
        Console.WriteLine("Changing copied shipment address...");
        shallow.Destination.City = "Giza";
        Console.WriteLine();
        Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
        Console.WriteLine($"Copied Shipment Address   : {shallow.Destination.City}");
        Console.WriteLine();
        Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(standard.Destination, shallow.Destination)}");
        standard.Destination.City = "Cairo";
        Console.WriteLine();

        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Deep Copy");
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
        var deep = standard.DeepCopy();
        Console.WriteLine($"Copied Shipment Address   : {deep.Destination.City}");
        Console.WriteLine();
        Console.WriteLine("Changing copied shipment address...");
        deep.Destination.City = "Giza";
        Console.WriteLine();
        Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
        Console.WriteLine($"Copied Shipment Address   : {deep.Destination.City}");
        Console.WriteLine();
        Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(standard.Destination, deep.Destination)}");
        Console.WriteLine();

        DeliveryUtilities.PrintTitle("Extension Methods");
        express.UpdateTrackingStatus("Out For Delivery");
        international.UpdateTrackingStatus("Delivered");
        Console.WriteLine(standard.GetSummary());
        Console.WriteLine(express.GetSummary());
        Console.WriteLine(international.GetSummary());
        Console.WriteLine();
        Console.WriteLine($"SH003 delivered? {international.IsDelivered()}");
        Console.WriteLine($"SH001 delivered? {standard.IsDelivered()}");
        Console.WriteLine();

        DeliveryUtilities.PrintTitle("Existing Functionality From Assignment 04");
        Console.WriteLine($"Standard cost      : {standard.EstimatedCost:N2}");
        Console.WriteLine($"Express cost       : {express.EstimatedCost:N2}");
        Console.WriteLine($"International cost : {international.EstimatedCost:N2}");
        Console.WriteLine();
        Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
        Console.WriteLine();
        standard.PrintShipment();
        express.PrintShipment();
        international.PrintShipment();
        DeliveryUtilities.PrintSeparator();
    }
    #endregion
}
