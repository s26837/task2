using task2.Models;

namespace task2.Repositories;

public class ContainerShipRepository : IContainerShipRepository
{
    private readonly List<ContainerShip> _ships = new();
    private readonly object _lock = new object();

    public ContainerShip? GetByName(string name)
    {
        lock (_lock)
        {
            return _ships.FirstOrDefault(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
    }

    public List<ContainerShip> GetAll()
    {
        lock (_lock)
        {
            return new List<ContainerShip>(_ships);
        }
    }

    public void Add(ContainerShip ship)
    {
        lock (_lock)
        {
            if (_ships.Any(s => s.Name.Equals(ship.Name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException($"Ship with name {ship.Name} already exists");
            }
            _ships.Add(ship);
        }
    }

    public void Remove(string name)
    {
        lock (_lock)
        {
            var ship = _ships.FirstOrDefault(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (ship == null)
            {
                throw new InvalidOperationException($"Ship {name} not found");
            }
            _ships.Remove(ship);
        }
    }
}