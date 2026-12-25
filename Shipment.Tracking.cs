namespace GN50_C_OOP05;

// The tracking half of the Shipment class. It is the same class as the one in Shipment.cs: the
// class is partial, so the compiler joins the two files into one type.

#region Requirement 9
// 9 Partial Shipment Class Convert the existing Shipment class into a partial class. Split it into
// at least two files: Shipment.cs and Shipment.Tracking.cs. Shipment.cs should contain the main
// properties, constructor, EstimatedCost, PrintShipment(), and other existing functionality.
// Shipment.Tracking.cs should contain tracking-related members such as tracking status,
// GetTrackingStatus(), and UpdateTrackingStatus().
public abstract partial class Shipment
{
    private string _trackingStatus = "In Transit";

    public string TrackingStatus => _trackingStatus;

    public string GetTrackingStatus() => _trackingStatus;

    public void UpdateTrackingStatus(string newStatus)
    {
        if (string.IsNullOrWhiteSpace(newStatus)) throw new ArgumentException("Tracking status cannot be empty.");
        _trackingStatus = newStatus;
        OnTrackingStatusChanged(newStatus);
    }

    // The implementation of the partial method declared in Shipment.cs. Declaration and
    // implementation are in different files but the same class.
    partial void OnTrackingStatusChanged(string newStatus) =>
        Console.WriteLine($"Tracking status changed to: {newStatus}");
}
#endregion
