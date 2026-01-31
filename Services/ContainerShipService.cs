using task2.DTOs;
using task2.Models;
using task2.Repositories;

namespace task2.Services;

public interface IContainerShipService
{
    ContainerShipDto CreateShip(CreateContainerShipDto dto);
    void LoadContainerOnShip(string shipName, LoadContainerToShipDto dto);
    void LoadContainersOnShip(string shipName, LoadContainersToShipDto dto);
    void RemoveContainerFromShip(string shipName, string containerSerialNumber);
    void ReplaceContainer(string shipName, ReplaceContainerDto dto);
    void TransferContainer(TransferContainerDto dto);
    ContainerShipDto GetShip(string shipName);
    List<ContainerShipDto> GetAllShips();
    void DeleteShip(string shipName);
}

public class ContainerShipService : IContainerShipService
{
    private readonly IContainerShipRepository _shipRepository;
    private readonly IContainerRepository _containerRepository;

    public ContainerShipService(IContainerShipRepository shipRepository, IContainerRepository containerRepository)
    {
        _shipRepository = shipRepository;
        _containerRepository = containerRepository;
    }

    public ContainerShipDto CreateShip(CreateContainerShipDto dto)
    {
        var ship = new ContainerShip(dto.Name, dto.MaxSpeed, dto.MaxContainerNum, dto.MaxWeight);
        _shipRepository.Add(ship);
        return MapToDto(ship);
    }

    public void LoadContainerOnShip(string shipName, LoadContainerToShipDto dto)
    {
        var ship = _shipRepository.GetByName(shipName);
        if (ship == null)
        {
            throw new InvalidOperationException($"Ship {shipName} not found");
        }

        var container = _containerRepository.GetBySerialNumber(dto.ContainerSerialNumber);
        if (container == null)
        {
            throw new InvalidOperationException($"Container {dto.ContainerSerialNumber} not found");
        }

        ship.LoadContainer(container);
    }

    public void LoadContainersOnShip(string shipName, LoadContainersToShipDto dto)
    {
        var ship = _shipRepository.GetByName(shipName);
        if (ship == null)
        {
            throw new InvalidOperationException($"Ship {shipName} not found");
        }

        var containers = new List<Container>();
        foreach (var serialNumber in dto.ContainerSerialNumbers)
        {
            var container = _containerRepository.GetBySerialNumber(serialNumber);
            if (container == null)
            {
                throw new InvalidOperationException($"Container {serialNumber} not found");
            }
            containers.Add(container);
        }

        ship.LoadContainers(containers);
    }

    public void RemoveContainerFromShip(string shipName, string containerSerialNumber)
    {
        var ship = _shipRepository.GetByName(shipName);
        if (ship == null)
        {
            throw new InvalidOperationException($"Ship {shipName} not found");
        }

        ship.RemoveContainer(containerSerialNumber);
    }

    public void ReplaceContainer(string shipName, ReplaceContainerDto dto)
    {
        var ship = _shipRepository.GetByName(shipName);
        if (ship == null)
        {
            throw new InvalidOperationException($"Ship {shipName} not found");
        }

        var newContainer = _containerRepository.GetBySerialNumber(dto.NewContainerSerialNumber);
        if (newContainer == null)
        {
            throw new InvalidOperationException($"Container {dto.NewContainerSerialNumber} not found");
        }

        ship.ReplaceContainer(dto.OldContainerSerialNumber, newContainer);
    }

    public void TransferContainer(TransferContainerDto dto)
    {
        var fromShip = _shipRepository.GetByName(dto.FromShipName);
        if (fromShip == null)
        {
            throw new InvalidOperationException($"Ship {dto.FromShipName} not found");
        }

        var toShip = _shipRepository.GetByName(dto.ToShipName);
        if (toShip == null)
        {
            throw new InvalidOperationException($"Ship {dto.ToShipName} not found");
        }

        var container = fromShip.GetContainer(dto.ContainerSerialNumber);
        if (container == null)
        {
            throw new InvalidOperationException($"Container {dto.ContainerSerialNumber} not found on ship {dto.FromShipName}");
        }

        // Remove from source ship and add to destination ship
        fromShip.RemoveContainer(dto.ContainerSerialNumber);
        toShip.LoadContainer(container);
    }

    public ContainerShipDto GetShip(string shipName)
    {
        var ship = _shipRepository.GetByName(shipName);
        if (ship == null)
        {
            throw new InvalidOperationException($"Ship {shipName} not found");
        }

        return MapToDto(ship);
    }

    public List<ContainerShipDto> GetAllShips()
    {
        return _shipRepository.GetAll().Select(MapToDto).ToList();
    }

    public void DeleteShip(string shipName)
    {
        _shipRepository.Remove(shipName);
    }

    private ContainerShipDto MapToDto(ContainerShip ship)
    {
        return new ContainerShipDto
        {
            Name = ship.Name,
            MaxSpeed = ship.MaxSpeed,
            MaxContainerNum = ship.MaxContainerNum,
            MaxWeight = ship.MaxWeight,
            CurrentContainerCount = ship.GetContainers().Count,
            CurrentWeight = ship.GetCurrentWeight(),
            Containers = ship.GetContainers().Select(MapContainerToDto).ToList()
        };
    }

    private ContainerDto MapContainerToDto(Container container)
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