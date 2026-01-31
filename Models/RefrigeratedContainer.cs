using task2.Exceptions;

namespace task2.Models;

public class RefrigeratedContainer : Container
{
    public ProductType? ProductType { get; private set; }
    public double Temperature { get; set; }

    public RefrigeratedContainer(double height, double tareWeight, double depth, double maxPayload, double temperature)
        : base(height, tareWeight, depth, maxPayload)
    {
        Temperature = temperature;
        ProductType = null;
    }

    protected override string GetContainerTypeCode()
    {
        return "C";
    }

    public void LoadCargo(double mass, ProductType productType)
    {
        
        if (ProductType.HasValue && ProductType.Value != productType)
        {
            throw new InvalidOperationException($"Container can only store {ProductType.Value}. Cannot store {productType}");
        }

        double requiredTemp = ProductTemperatureRequirements.GetMinimumTemperature(productType);
        if (Temperature > requiredTemp)
        {
            throw new InvalidOperationException($"Container temperature {Temperature}°C is too high for {productType}. Required: {requiredTemp}°C or lower");
        }
    
        if (!ProductType.HasValue)
        {
            ProductType = productType;
        }

        base.LoadCargo(mass);
    }

    public override void LoadCargo(double mass)
    {
        throw new InvalidOperationException("Wrong type");
    }

    public override string ToString()
    {
        string productInfo = ProductType.HasValue ? $", Product={ProductType.Value}" : ", Product=None";
        return base.ToString() + $", Temperature={Temperature}°C{productInfo}";
    }
}