using task2.Models;

namespace task2.DTOs;

public class CreateLiquidContainerDto
{
    public double Height { get; set; }
    public double TareWeight { get; set; }
    public double Depth { get; set; }
    public double MaxPayload { get; set; }
    public bool IsHazardous { get; set; }
}

public class CreateGasContainerDto
{
    public double Height { get; set; }
    public double TareWeight { get; set; }
    public double Depth { get; set; }
    public double MaxPayload { get; set; }
    public double Pressure { get; set; }
}

public class CreateRefrigeratedContainerDto
{
    public double Height { get; set; }
    public double TareWeight { get; set; }
    public double Depth { get; set; }
    public double MaxPayload { get; set; }
    public double Temperature { get; set; }
}

public class LoadCargoDto
{
    public double Mass { get; set; }
}

public class LoadRefrigeratedCargoDto
{
    public double Mass { get; set; }
    public ProductType ProductType { get; set; }
}

public class CreateContainerShipDto
{
    public string Name { get; set; } = string.Empty;
    public double MaxSpeed { get; set; }
    public int MaxContainerNum { get; set; }
    public double MaxWeight { get; set; }
}

public class LoadContainerToShipDto
{
    public string ContainerSerialNumber { get; set; } = string.Empty;
}

public class LoadContainersToShipDto
{
    public List<string> ContainerSerialNumbers { get; set; } = new();
}

public class ReplaceContainerDto
{
    public string OldContainerSerialNumber { get; set; } = string.Empty;
    public string NewContainerSerialNumber { get; set; } = string.Empty;
}

public class TransferContainerDto
{
    public string ContainerSerialNumber { get; set; } = string.Empty;
    public string FromShipName { get; set; } = string.Empty;
    public string ToShipName { get; set; } = string.Empty;
}

public class ContainerDto
{
    public string SerialNumber { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public double CargoMass { get; set; }
    public double TareWeight { get; set; }
    public double TotalWeight { get; set; }
    public double MaxPayload { get; set; }
    public double Height { get; set; }
    public double Depth { get; set; }
    

    public bool? IsHazardous { get; set; }

    public double? Pressure { get; set; }
    

    public double? Temperature { get; set; }
    public string? ProductType { get; set; }
}

public class ContainerShipDto
{
    public string Name { get; set; } = string.Empty;
    public double MaxSpeed { get; set; }
    public int MaxContainerNum { get; set; }
    public double MaxWeight { get; set; }
    public int CurrentContainerCount { get; set; }
    public double CurrentWeight { get; set; }
    public List<ContainerDto> Containers { get; set; } = new();
}