namespace AutoServiceApp.Models;

public class Motorcycle : Vehicle
{
    public bool HasSidecar { get; set; }

    public Motorcycle(string brand, string model, int year, bool hasSidecar = false)
        : base(brand, model, year)
    {
        HasSidecar = hasSidecar;
    }

    public override decimal CalculateServiceCost()
    {
        decimal cost = 700m;
        if (HasSidecar)
            cost += 300m;
        return cost;
    }

    public override string GetInfo() =>
        $"[Мотоцикл] {base.GetInfo()} | Коляска: {(HasSidecar ? "так" : "ні")}";
}