using task2.Exceptions;

namespace task2.Models;

public abstract class Container
{
    private static int _containerCounter = 0;
    private static readonly object _lock = new object();

    public string SerialNumber { get; private set; }
    public double CargoMass { get; protected set; }
    public double Height { get; set; }
    public double TareWeight { get; set; }
    public double Depth { get; set; }
    public double MaxPayload { get; set; }

    protected Container(double height, double tareWeight, double depth, double maxPayload)
    {
        Height = height;
        TareWeight = tareWeight;
        Depth = depth;
        MaxPayload = maxPayload;
        CargoMass = 0;
        SerialNumber = GenerateSerialNumber();
    }

    private string GenerateSerialNumber()
    {
        lock (_lock)
        {
            _containerCounter++;
            return $"KON-{GetContainerTypeCode()}-{_containerCounter}";
        }
    }

    protected abstract string GetContainerTypeCode();

    public virtual void LoadCargo(double mass)
    {
        if (mass > MaxPayload)
        {
            throw new OverfillException($"Cargo mass {mass} kg exceeds maximum payload {MaxPayload} kg for container {SerialNumber}");
        }

        if (CargoMass + mass > MaxPayload)
        {
            throw new OverfillException($"Adding {mass} kg would exceed maximum payload. Current: {CargoMass} kg, Max: {MaxPayload} kg");
        }

        CargoMass += mass;
    }

    public virtual void EmptyCargo()
    {
        CargoMass = 0;
    }

    public double GetTotalWeight()
    {
        return TareWeight + CargoMass;
    }

    public override string ToString()
    {
        return $"Container {SerialNumber}: Type={GetContainerTypeCode()}, Cargo={CargoMass} kg, Tare={TareWeight} kg, Total={GetTotalWeight()} kg, Max Payload={MaxPayload} kg";
    }
}