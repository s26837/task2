namespace task2.Models;

public class ContainerShip
{
    public string Name { get; set; }
    public double MaxSpeed { get; set; }
    public int MaxContainerNum { get; set; }
    public double MaxWeight { get; set; }
    private List<Container> _containers;

    public ContainerShip(string name, double maxSpeed, int maxContainerNum, double maxWeight)
    {
        Name = name;
        MaxSpeed = maxSpeed;
        MaxContainerNum = maxContainerNum;
        MaxWeight = maxWeight;
        _containers = new List<Container>();
    }

    public IReadOnlyList<Container> GetContainers()
    {
        return _containers.AsReadOnly();
    }

    public void LoadContainer(Container container)
    {
        if (_containers.Count >= MaxContainerNum)
        {
            throw new InvalidOperationException($"Ship is at maximum capacity ({MaxContainerNum} containers)");
        }

        double currentWeight = _containers.Sum(c => c.GetTotalWeight()) / 1000.0; 
        double newWeight = currentWeight + (container.GetTotalWeight() / 1000.0);

        if (newWeight > MaxWeight)
        {
            throw new InvalidOperationException($"Adding container would exceed maximum weight. Current: {currentWeight:F2} tons, New total: {newWeight:F2} tons, Max: {MaxWeight} tons");
        }

        if (_containers.Any(c => c.SerialNumber == container.SerialNumber))
        {
            throw new InvalidOperationException($"Container {container.SerialNumber} is already on the ship");
        }

        _containers.Add(container);
    }

    public void LoadContainers(List<Container> containers)
    {
        foreach (var container in containers)
        {
            LoadContainer(container);
        }
    }

    public void RemoveContainer(string serialNumber)
    {
        var container = _containers.FirstOrDefault(c => c.SerialNumber == serialNumber);
        if (container == null)
        {
            throw new InvalidOperationException($"Container {serialNumber} not found on ship");
        }

        _containers.Remove(container);
    }

    public void ReplaceContainer(string serialNumber, Container newContainer)
    {
        var index = _containers.FindIndex(c => c.SerialNumber == serialNumber);
        if (index == -1)
        {
            throw new InvalidOperationException($"Container {serialNumber} not found on ship");
        }

        
        double currentWeight = _containers.Sum(c => c.GetTotalWeight()) / 1000.0;
        double oldContainerWeight = _containers[index].GetTotalWeight() / 1000.0;
        double newWeight = currentWeight - oldContainerWeight + (newContainer.GetTotalWeight() / 1000.0);

        if (newWeight > MaxWeight)
        {
            throw new InvalidOperationException($"Replacing container would exceed maximum weight. New total: {newWeight:F2} tons, Max: {MaxWeight} tons");
        }

        _containers[index] = newContainer;
    }

    public Container? GetContainer(string serialNumber)
    {
        return _containers.FirstOrDefault(c => c.SerialNumber == serialNumber);
    }

    public double GetCurrentWeight()
    {
        return _containers.Sum(c => c.GetTotalWeight()) / 1000.0; // in tons
    }

    public override string ToString()
    {
        double currentWeight = GetCurrentWeight();
        return $"Ship '{Name}': Speed={MaxSpeed} knots, Containers={_containers.Count}/{MaxContainerNum}, Weight={currentWeight:F2}/{MaxWeight} tons";
    }

    public string GetDetailedInfo()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine(ToString());
        sb.AppendLine("Containers:");
        
        if (_containers.Count == 0)
        {
            sb.AppendLine("  No containers loaded");
        }
        else
        {
            foreach (var container in _containers)
            {
                sb.AppendLine($"  - {container}");
            }
        }

        return sb.ToString();
    }
}