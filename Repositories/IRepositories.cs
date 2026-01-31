using task2.Models;

namespace task2.Repositories;

public interface IContainerRepository
{
    Container? GetBySerialNumber(string serialNumber);
    List<Container> GetAll();
    void Add(Container container);
    void Remove(string serialNumber);
}

public interface IContainerShipRepository
{
    ContainerShip? GetByName(string name);
    List<ContainerShip> GetAll();
    void Add(ContainerShip ship);
    void Remove(string name);
}