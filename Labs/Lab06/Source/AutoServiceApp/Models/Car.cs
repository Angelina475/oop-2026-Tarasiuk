namespace AutoServiceApp.Models;

public class Car : Vehicle
{
    public int NumberOfDoors { get; set; }

    public Car(string brand, string model, int year, int numberOfDoors = 4)
        : base(brand, model, year)
    {
        NumberOfDoors = numberOfDoors;
    }

    public override decimal CalculateServiceCost()
    {
        decimal baseCost = base.CalculateServiceCost();
        return baseCost + (NumberOfDoors * 250m);
    }

    public override string GetInfo() =>
        $"[Легковий авто] {base.GetInfo()} | Дверей: {NumberOfDoors}";
}