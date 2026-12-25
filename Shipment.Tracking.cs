namespace GN50_C_OOP05;

// The tracking half of the Shipment class. It is the same class as the one in Shipment.cs: the
// class is partial, so the compiler joins the two files into one type.

#region Requirement 9
// 9 Partial Shipment Class. Convert the existing Shipment class into a partial class. Split it into
// at least two files: Shipment.cs and Shipment.Tracking.cs. Shipment.cs keeps the main properties,
// constructor, EstimatedCost, PrintShipment() and the existing functionality.
// Shipment.Tracking.cs holds tracking-related members: the tracking status, GetTrackingStatus() and
// UpdateTrackingStatus(). The program must continue to work exactly as before.
public abstract partial class Shipment
{
    public string GetTrackingStatusForReport() => $"Shipment {TrackingCode} is {TrackingStatus}.";

    public void UpdateTrackingStatus(string newStatus)
    {
        if (string.IsNullOrWhiteSpace(newStatus)) throw new ArgumentException("Tracking status cannot be empty.");
        TrackingStatus = newStatus;
        OnTrackingStatusChanged(newStatus);
    }

    // The implementation of the partial method declared in Shipment.cs. Declaration and
    // implementation sit in different files but belong to the same class.
    partial void OnTrackingStatusChanged(string newStatus) =>
        Console.WriteLine($"Tracking status changed to: {newStatus}");
}
#endregion
