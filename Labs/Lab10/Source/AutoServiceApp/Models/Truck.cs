namespace AutoServiceApp.Models;

public class Truck : Vehicle
{
    public double LoadCapacityTons { get; set; }

    public Truck(string brand, string model, int year, double loadCapacityTons)
        : base(brand, model, year)
    {
        if (loadCapacityTons <= 0)
            throw new ArgumentOutOfRangeException(nameof(loadCapacityTons), "Вантажопідйомність має бути більшою за 0.");
        LoadCapacityTons = loadCapacityTons;
    }

    public override decimal CalculateServiceCost()
    {
        decimal baseCost = base.CalculateServiceCost();
        return baseCost + 1500m + ((decimal)LoadCapacityTons * 400m);
    }

    public override string GetInfo() =>
        $"[Вантажівка] {base.GetInfo()} | Вантажопідйомність: {LoadCapacityTons} т";
}