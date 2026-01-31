using task2.Models;

namespace task2.Repositories;

public class ContainerRepository : IContainerRepository
{
    private readonly List<Container> _containers = new();
    private readonly object _lock = new object();

    public Container? GetBySerialNumber(string serialNumber)
    {
        lock (_lock)
        {
            return _containers.FirstOrDefault(c => c.SerialNumber == serialNumber);
        }
    }

    public List<Container> GetAll()
    {
        lock (_lock)
        {
            return new List<Container>(_containers);
        }
    }

    public void Add(Container container)
    {
        lock (_lock)
        {
            if (_containers.Any(c => c.SerialNumber == container.SerialNumber))
            {
                throw new InvalidOperationException($"Container with serial number {container.SerialNumber} already exists");
            }
            _containers.Add(container);
        }
    }

    public void Remove(string serialNumber)
    {
        lock (_lock)
        {
            var container = _containers.FirstOrDefault(c => c.SerialNumber == serialNumber);
            if (container == null)
            {
                throw new InvalidOperationException($"Container {serialNumber} not found");
            }
            _containers.Remove(container);
        }
    }
}