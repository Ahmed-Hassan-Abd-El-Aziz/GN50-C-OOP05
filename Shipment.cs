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

#region Requirement 1
// 1 Object Copying Add object-copying functionality to the Shipment class. Create a method
// Shipment CopyShipment(). The method should create a copy of the current shipment. Demonstrate
// the difference between assigning one object variable to another and creating an actual copy.
public abstract partial class Shipment
{
    protected Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
        DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(trackingCode)) throw new ArgumentException("Tracking code cannot be empty.");
        if (weight <= 0) throw new ArgumentException("Weight must be greater than zero.");
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
        OnShipmentCreated();
    }

    public string TrackingCode { get; }
    public string Description { get; }
    public decimal Weight { get; protected set; }
    public decimal DeliveryFee { get; }
    public DeliveryAddress Destination { get; set; }

    public abstract string ShipmentType { get; }
    public abstract decimal EstimatedCost { get; }

    public void UpdateWeight(decimal weight)
    {
        if (weight <= 0) throw new ArgumentException("Weight must be greater than zero.");
        Weight = weight;
    }

    public void UpdateWeight(decimal weight, decimal extraPackingWeight) => UpdateWeight(weight + extraPackingWeight);

    public virtual void PrintShipment() =>
        Console.WriteLine($"  {TrackingCode} | {ShipmentType} | {Weight} KG | {EstimatedCost:N2}");

    // A real copy: a second object with the same values. Assigning one variable to another only
    // copies the reference, so both names still point at this same object.
    public Shipment CopyShipment() => (Shipment)MemberwiseClone();

    // Declared here and implemented in the part of the class that owns the counter, so a shipment
    // can register itself without this part knowing how the count is kept.
    partial void OnShipmentCreated();
}
#endregion

#region Requirement 2
// 2 Shallow Copy Create Shipment ShallowCopy(). Use MemberwiseClone() to create the copy. The
// original and copied Shipment objects must be different objects. Their DeliveryAddress objects
// must still reference the same object.
public abstract partial class Shipment
{
    public Shipment ShallowCopy() => (Shipment)MemberwiseClone();
}
#endregion

#region Requirement 3
// 3 Deep Copy Create Shipment DeepCopy(). The Deep Copy must create a new Shipment and a new
// DeliveryAddress. Change the address of the copied shipment; the original address must remain
// unchanged.
public abstract partial class Shipment
{
    public Shipment DeepCopy()
    {
        var copy = (Shipment)MemberwiseClone();
        copy.Destination = new DeliveryAddress(Destination.City, Destination.Street, Destination.Number);
        return copy;
    }
}
#endregion

#region Requirement 4
// 4 Static Field Add a static field to Shipment: TotalShipmentsCreated. It should keep track of the
// total number of Shipment objects created. Every time a shipment is created, increment the
// counter. The value must be shared between all shipment objects.
public abstract partial class Shipment
{
    public static int TotalShipmentsCreated;

    partial void OnShipmentCreated() => TotalShipmentsCreated++;
}
#endregion

#region Requirement 5
// 5 Static Constructor Add a static constructor to Shipment. Initialize the shipment counter and
// display a message indicating that static initialization has happened. The static constructor must
// not be called manually.
public abstract partial class Shipment
{
    static Shipment()
    {
        TotalShipmentsCreated = 0;
        Console.WriteLine("Shipment System Initialized");
    }
}
#endregion

#region Requirement 6
// 6 Static Method Add: static int GetTotalShipmentsCreated(). Return the total number of shipment
// objects created. Call the method without creating a Shipment object just to access the method.
public abstract partial class Shipment
{
    public static int GetTotalShipmentsCreated() => TotalShipmentsCreated;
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
