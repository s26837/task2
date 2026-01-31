using task2.DTOs;
using task2.Models;
using task2.Repositories;

namespace task2.Services;

public interface IContainerService
{
    ContainerDto CreateLiquidContainer(CreateLiquidContainerDto dto);
    ContainerDto CreateGasContainer(CreateGasContainerDto dto);
    ContainerDto CreateRefrigeratedContainer(CreateRefrigeratedContainerDto dto);
    void LoadCargo(string serialNumber, LoadCargoDto dto);
    void LoadRefrigeratedCargo(string serialNumber, LoadRefrigeratedCargoDto dto);
    void EmptyCargo(string serialNumber);
    ContainerDto GetContainer(string serialNumber);
    List<ContainerDto> GetAllContainers();
    void DeleteContainer(string serialNumber);
}

public class ContainerService : IContainerService
{
    private readonly IContainerRepository _containerRepository;

    public ContainerService(IContainerRepository containerRepository)
    {
        _containerRepository = containerRepository;
    }

    public ContainerDto CreateLiquidContainer(CreateLiquidContainerDto dto)
    {
        var container = new LiquidContainer(
            dto.Height,
            dto.TareWeight,
            dto.Depth,
            dto.MaxPayload,
            dto.IsHazardous
        );

        _containerRepository.Add(container);
        return MapToDto(container);
    }

    public ContainerDto CreateGasContainer(CreateGasContainerDto dto)
    {
        var container = new GasContainer(
            dto.Height,
            dto.TareWeight,
            dto.Depth,
            dto.MaxPayload,
            dto.Pressure
        );

        _containerRepository.Add(container);
        return MapToDto(container);
    }

    public ContainerDto CreateRefrigeratedContainer(CreateRefrigeratedContainerDto dto)
    {
        var container = new RefrigeratedContainer(
            dto.Height,
            dto.TareWeight,
            dto.Depth,
            dto.MaxPayload,
            dto.Temperature
        );

        _containerRepository.Add(container);
        return MapToDto(container);
    }

    public void LoadCargo(string serialNumber, LoadCargoDto dto)
    {
        var container = _containerRepository.GetBySerialNumber(serialNumber);
        if (container == null)
        {
            throw new InvalidOperationException($"Container {serialNumber} not found");
        }

        if (container is RefrigeratedContainer)
        {
            throw new InvalidOperationException("Use LoadRefrigeratedCargo for refrigerated containers");
        }

        container.LoadCargo(dto.Mass);
    }

    public void LoadRefrigeratedCargo(string serialNumber, LoadRefrigeratedCargoDto dto)
    {
        var container = _containerRepository.GetBySerialNumber(serialNumber);
        if (container == null)
        {
            throw new InvalidOperationException($"Container {serialNumber} not found");
        }

        if (container is not RefrigeratedContainer refrigeratedContainer)
        {
            throw new InvalidOperationException("Container is not a refrigerated container");
        }

        refrigeratedContainer.LoadCargo(dto.Mass, dto.ProductType);
    }

    public void EmptyCargo(string serialNumber)
    {
        var container = _containerRepository.GetBySerialNumber(serialNumber);
        if (container == null)
        {
            throw new InvalidOperationException($"Container {serialNumber} not found");
        }

        container.EmptyCargo();
    }

    public ContainerDto GetContainer(string serialNumber)
    {
        var container = _containerRepository.GetBySerialNumber(serialNumber);
        if (container == null)
        {
            throw new InvalidOperationException($"Container {serialNumber} not found");
        }

        return MapToDto(container);
    }

    public List<ContainerDto> GetAllContainers()
    {
        return _containerRepository.GetAll().Select(MapToDto).ToList();
    }

    public void DeleteContainer(string serialNumber)
    {
        _containerRepository.Remove(serialNumber);
    }

    private ContainerDto MapToDto(Container container)
    {
        var dto = new ContainerDto
        {
            SerialNumber = container.SerialNumber,
            Type = container.GetType().Name,
            CargoMass = container.CargoMass,
            TareWeight = container.TareWeight,
            TotalWeight = container.GetTotalWeight(),
            MaxPayload = container.MaxPayload,
            Height = container.Height,
            Depth = container.Depth
        };

        if (container is LiquidContainer liquid)
        {
            dto.IsHazardous = liquid.IsHazardous;
        }
        else if (container is GasContainer gas)
        {
            dto.Pressure = gas.Pressure;
        }
        else if (container is RefrigeratedContainer refrigerated)
        {
            dto.Temperature = refrigerated.Temperature;
            dto.ProductType = refrigerated.ProductType?.ToString();
        }

        return dto;
    }
}