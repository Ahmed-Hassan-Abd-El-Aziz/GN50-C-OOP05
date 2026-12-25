# GN50-C#OOP05

## Source

OOP Assignment 05

## What this assignment covers

CopyShipment creates a real copy, ShallowCopy keeps the same DeliveryAddress, DeepCopy creates a new one, a static TotalShipmentsCreated counts every shipment, the extension methods GetSummary and IsDelivered add behaviour from outside, and the tracking half of the class lives in a second file of the partial Shipment class.

**The answers are on the `Assignment` branch.** `main` holds the project scaffolding only;
the pull request from `Assignment` into `Dev` is where the review happens.

Assignment 05 - Smart Delivery Management System (object copying, shallow and deep copy, static
members, extension methods, partial classes and methods).

This assignment extends the Smart Delivery Management System from Assignment 04 (GN50-C#OOP04),
which itself builds on Assignment 03. The abstract Shipment, ITrackable, IInsurable, DeliveryReport
and DeliveryCenter from Assignment 04 are kept, and the new requirements are added on top.

`Shipment.cs` and `Shipment.Tracking.cs` are two parts of one partial class; `Program.cs` holds the
static helpers, the extension methods and Main. Every answer sits inside a `#region` block with the
assignment's own text above it. `main` carries the project scaffolding, `Dev` is the working base, and
the answers are committed on `Assignment`, one commit per requirement, with a pull request from
`Assignment` into `Dev`.

Build and run:

```
dotnet run
```
