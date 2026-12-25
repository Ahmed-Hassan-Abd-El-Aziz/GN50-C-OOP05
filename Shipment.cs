namespace GN50_C_OOP05;

// Assignment 05 - Smart Delivery Management System (object copying, shallow and deep copy, static
// members, extension methods, partial classes and methods).
// Builds on Assignment 04 (GN50-C#OOP04): the abstract Shipment, ITrackable, IInsurable,
// DeliveryReport and DeliveryCenter from that assignment are kept as they were.

#region Assignment 04 base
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

public interface ITrackable
{
    string GetTrackingStatus();
}

public interface IInsurable
{
    decimal CalculateInsurance();
}

public abstract partial class Shipment
{
    protected Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
        DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(trackingCode)) throw new ArgumentException("Tracking code cannot be empty.");
        if (weight <= 0) throw new ArgumentException("Weight must be greater than zero.");
        if (deliveryFee < 0) throw new ArgumentException("Delivery fee cannot be negative.");
        if (destination is null) throw new ArgumentNullException(nameof(destination));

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

    // Tracking state lives here so the extension methods can read it; requirement 9 moves the
    // tracking behaviour into the second part of this class.
    public string TrackingStatus { get; private set; } = "In Transit";

    public abstract decimal EstimatedCost { get; }

    public abstract void PrintShipment();

    public void UpdateWeight(decimal weight)
    {
        if (weight <= 0) throw new ArgumentException("Weight must be greater than zero.");
        Weight = weight;
    }

    public void UpdateWeight(decimal weight, decimal extraPackingWeight) => UpdateWeight(weight + extraPackingWeight);

    // Declared here, implemented in the part of the class that owns the shipment counter.
    partial void OnShipmentCreated();
}

public partial class StandardShipment : Shipment, ITrackable, IInsurable
{
    public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination) { }

    public override decimal EstimatedCost => DeliveryFee + Weight * 5;

    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment");
        Console.WriteLine();
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }

    public string GetTrackingStatus() => $"Shipment {TrackingCode} is Ready.";

    public decimal CalculateInsurance() => EstimatedCost * 0.05m;
}

public partial class ExpressShipment : Shipment, ITrackable, IInsurable
{
    public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
        DeliveryAddress destination, decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        if (extraFee < 0) throw new ArgumentException("Extra fee cannot be negative.");
        ExtraFee = extraFee;
    }

    public decimal ExtraFee { get; }

    public override decimal EstimatedCost => DeliveryFee + Weight * 5 + ExtraFee;

    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment");
        Console.WriteLine();
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }

    public string GetTrackingStatus() => $"Shipment {TrackingCode} is Out for Delivery.";

    public decimal CalculateInsurance() => EstimatedCost * 0.08m;
}

public partial class InternationalShipment : Shipment, ITrackable, IInsurable
{
    public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
        DeliveryAddress destination, string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        if (string.IsNullOrWhiteSpace(destinationCountry)) throw new ArgumentException("Destination country cannot be empty.");
        if (customsFee < 0) throw new ArgumentException("Customs fee cannot be negative.");
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    public string DestinationCountry { get; }
    public decimal CustomsFee { get; }

    public override decimal EstimatedCost => DeliveryFee + Weight * 5 + CustomsFee;

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment");
        Console.WriteLine();
        Console.WriteLine($"Tracking Code        : {TrackingCode}");
        Console.WriteLine($"Destination Country  : {DestinationCountry}");
        Console.WriteLine($"Estimated Cost       : {EstimatedCost} EGP");
    }

    public string GetTrackingStatus() => $"Shipment {TrackingCode} has been Delivered.";

    public decimal CalculateInsurance() => EstimatedCost * 0.12m;
}

public static class DeliveryReport
{
    public static void PrintShipment(ITrackable shipment) => Console.WriteLine(shipment.GetTrackingStatus());

    public static void PrintInsurance(IInsurable shipment) =>
        Console.WriteLine($"{shipment.GetType().Name} Insurance : {shipment.CalculateInsurance():N2} EGP");
}

public class DeliveryCenter
{
    private readonly List<Shipment> _shipments = new();

    public void AddShipment(Shipment shipment)
    {
        if (shipment is null) throw new ArgumentNullException(nameof(shipment));
        _shipments.Add(shipment);
    }

    public void PrintAllShipments()
    {
        foreach (Shipment shipment in _shipments)
        {
            shipment.PrintShipment();
            Console.WriteLine();
            Console.WriteLine("------------------------------------------");
            Console.WriteLine();
        }
    }

    public void PrintTrackingStatuses()
    {
        foreach (Shipment shipment in _shipments)
        {
            DeliveryReport.PrintShipment((ITrackable)shipment);
            Console.WriteLine();
        }
    }
}
#endregion

#region Requirement 1
// 1 Object Copying. Add object-copying functionality to the Shipment class. Create a method
// Shipment CopyShipment(). The method should create a copy of the current shipment. Demonstrate the
// difference between assigning one object variable to another and creating an actual copy.
public abstract partial class Shipment
{
    // A real copy: a second object with the same values. Assigning one variable to another only
    // copies the reference, so both names still point at the same object.
    public Shipment CopyShipment() => (Shipment)MemberwiseClone();
}
#endregion
#region Requirement 2
// 2 Shallow Copy. Create Shipment ShallowCopy(). Use MemberwiseClone() to create the copy. The
// original and copied Shipment objects must be different objects. Their DeliveryAddress objects
// must still reference the same object.
public abstract partial class Shipment
{
    public Shipment ShallowCopy() => (Shipment)MemberwiseClone();
}
#endregion
#region Requirement 3
// 3 Deep Copy. Create Shipment DeepCopy(). The Deep Copy must create a new Shipment and a new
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
// 4 Static Field. Add a static field to Shipment: TotalShipmentsCreated. It should keep track of the
// total number of Shipment objects created. Every time a shipment is created, increment the counter.
// The value must be shared between all shipment objects.
public abstract partial class Shipment
{
    public static int TotalShipmentsCreated;

    partial void OnShipmentCreated() => TotalShipmentsCreated++;
}
#endregion
#region Requirement 5
// 5 Static Constructor. Add a static constructor to Shipment. Initialize the shipment counter and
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
// 6 Static Method. Add: static int GetTotalShipmentsCreated(). Return the total number of shipment
// objects created. Call the method without creating a Shipment object just to access the method.
public abstract partial class Shipment
{
    public static int GetTotalShipmentsCreated() => TotalShipmentsCreated;
}
#endregion
#region Requirement 10
// 10 Partial Method. Declare a partial method: partial void OnTrackingStatusChanged(string
// newStatus). Call it from UpdateTrackingStatus(). Implement the partial method in another part of
// the Shipment class. Display a message when the tracking status changes.
public abstract partial class Shipment
{
    partial void OnTrackingStatusChanged(string newStatus);
}
#endregion
