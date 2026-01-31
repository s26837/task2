namespace task2.Models;

public enum ProductType
{
    Bananas,
    Chocolate,
    Fish,
    Meat,
    IceCream,
    FrozenPizza,
    Cheese,
    Sausages,
    Butter,
    Eggs
}

public static class ProductTemperatureRequirements
{
    public static readonly Dictionary<ProductType, double> MinimumTemperatures = new()
    {
        { ProductType.Bananas, 13.3 },
        { ProductType.Chocolate, 18.0 },
        { ProductType.Fish, -20.0 },
        { ProductType.Meat, -18.0 },
        { ProductType.IceCream, -18.0 },
        { ProductType.FrozenPizza, -20.0 },
        { ProductType.Cheese, 7.2 },
        { ProductType.Sausages, 5.0 },
        { ProductType.Butter, 4.4 },
        { ProductType.Eggs, 8.0 }
    };

    public static double GetMinimumTemperature(ProductType productType)
    {
        return MinimumTemperatures[productType];
    }
}