using task2.Exceptions;
using task2.Interfaces;

namespace task2.Models;

public class GasContainer : Container, IHazardNotifier
{
    public double Pressure { get; set; }

    public GasContainer(double height, double tareWeight, double depth, double maxPayload, double pressure)
        : base(height, tareWeight, depth, maxPayload)
    {
        Pressure = pressure;
    }

    protected override string GetContainerTypeCode()
    {
        return "G";
    }

    public override void LoadCargo(double mass)
    {
        if (mass > MaxPayload)
        {
            NotifyHazard($"Cargo mass {mass} kg exceeds maximum payload {MaxPayload} kg", SerialNumber);
            throw new OverfillException($"Cargo mass {mass} kg exceeds maximum payload {MaxPayload} kg for container {SerialNumber}");
        }

        if (CargoMass + mass > MaxPayload)
        {
            NotifyHazard($"Adding {mass} kg would exceed maximum payload. Current: {CargoMass} kg, Max: {MaxPayload} kg", SerialNumber);
            throw new OverfillException($"Adding {mass} kg would exceed maximum payload");
        }

        CargoMass += mass;
    }

    public override void EmptyCargo()
    {
        CargoMass = CargoMass * 0.05;
    }

    public void NotifyHazard(string message, string containerNumber)
    {
        Console.WriteLine($" Gas Container {containerNumber}: {message}");
    }

    public override string ToString()
    {
        return base.ToString() + $", Pressure={Pressure} atm";
    }
}