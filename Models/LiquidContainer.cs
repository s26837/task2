using task2.Exceptions;
using task2.Interfaces;

namespace task2.Models;

public class LiquidContainer : Container, IHazardNotifier
{
    public bool IsHazardous { get; set; }

    public LiquidContainer(double height, double tareWeight, double depth, double maxPayload, bool isHazardous)
        : base(height, tareWeight, depth, maxPayload)
    {
        IsHazardous = isHazardous;
    }

    protected override string GetContainerTypeCode()
    {
        return "L";
    }

    public override void LoadCargo(double mass)
    {
        double allowedCapacity = IsHazardous ? MaxPayload * 0.5 : MaxPayload * 0.9;

        if (mass > MaxPayload)
        {
            throw new OverfillException($"Cargo mass {mass} kg exceeds maximum payload {MaxPayload} kg for container {SerialNumber}");
        }

        if (CargoMass + mass > allowedCapacity)
        {
            string hazardType = IsHazardous ? "hazardous" : "non-hazardous";
            NotifyHazard($"Attempt to overfill {hazardType} liquid container. Allowed: {allowedCapacity} kg, Attempted: {CargoMass + mass} kg", SerialNumber);
            throw new OverfillException($"Cannot fill {hazardType} liquid container beyond {(IsHazardous ? 50 : 90)}% capacity");
        }

        CargoMass += mass;
    }

    public void NotifyHazard(string message, string containerNumber)
    {
        Console.WriteLine($" Container {containerNumber}: {message}");
    }

    public override string ToString()
    {
        return base.ToString() + $", Hazardous={IsHazardous}";
    }
}