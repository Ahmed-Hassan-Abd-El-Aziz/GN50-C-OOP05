namespace GN50_C_OOP05;

// Shared types carried over from Assignment 03 (the Smart Delivery system this assignment extends).

#region Shared: DeliveryAddress
public class DeliveryAddress
{
    public DeliveryAddress(string city, string street, int number)
    {
        City = city;
        Street = street;
        Number = number;
    }

    public string City { get; set; }
    public string Street { get; set; }
    public int Number { get; set; }

    public override string ToString() => $"{Number} {Street}, {City}";
}
#endregion

#region Shared: tracking members (from Assignment 03)
public abstract partial class Shipment
{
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
}
#endregion

#region Shared: shipment types from Assignment 03
public class StandardShipment : Shipment
{
    public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination) { }

    public override string ShipmentType => "Standard";
    public override decimal EstimatedCost => DeliveryFee + Weight * 2.5m;
}

public class ExpressShipment : Shipment
{
    public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }

    public decimal ExtraFee { get; }

    public override string ShipmentType => "Express";
    public override decimal EstimatedCost => DeliveryFee + Weight * 5 + ExtraFee;
}

public class InternationalShipment : Shipment
{
    public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
        DeliveryAddress destination, string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    public string DestinationCountry { get; }
    public decimal CustomsFee { get; }

    public override string ShipmentType => "International";
    public override decimal EstimatedCost => DeliveryFee + Weight * 5 + CustomsFee;
}
#endregion
