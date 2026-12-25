namespace GN50_C_OOP05;

// Shape required by the instructor's recording: one repository per assignment, each numbered
// requirement inside a #region with the requirement text from the sheet above it.

#region Requirement 7
// 7 Static Class. Create a static class named DeliveryUtilities. Add static methods:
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
// 8 Extension Methods. Create a static class named ShipmentExtensions. Add string
// GetSummary(this Shipment shipment). The summary must contain Tracking Code, Shipment Type,
// Weight, and Tracking Status. Add bool IsDelivered(this Shipment shipment). Return true only when
// the tracking status is Delivered.
public static class ShipmentExtensions
{
    public static string GetSummary(this Shipment shipment) =>
        $"{shipment.TrackingCode} | {shipment.GetType().Name.Replace("Shipment", string.Empty)} | {shipment.Weight} KG | {shipment.TrackingStatus}";

    public static bool IsDelivered(this Shipment shipment) => shipment.TrackingStatus == "Delivered";
}
#endregion

internal class Program
{
    static void Main(string[] args)
    {
    }
}
