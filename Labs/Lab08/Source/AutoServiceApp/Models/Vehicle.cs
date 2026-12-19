namespace AutoServiceApp.Models;

public abstract class Vehicle : IServiceable
{
    private string _brand = string.Empty;
    private string _model = string.Empty;
    private int _year;

    public string Brand
    {
        get => _brand;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Марка не може бути порожньою.", nameof(value));
            _brand = value.Trim();
        }
    }

    public string Model
    {
        get => _model;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Модель не може бути порожньою.", nameof(value));
            _model = value.Trim();
        }
    }

    public int Year
    {
        get => _year;
        set
        {
            int currentYear = DateTime.Now.Year;
            if (value < 1886 || value > currentYear)
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    $"Рік випуску має бути в межах від 1886 до {currentYear}.");
            _year = value;
        }
    }

    public bool IsUnderRepair { get; private set; }

    protected Vehicle(string brand, string model, int year)
    {
        Brand = brand;
        Model = model;
        Year = year;
        IsUnderRepair = false;
    }

    public void StartRepair()
    {
        if (IsUnderRepair)
        {
            Console.WriteLine($"{Brand} {Model} вже перебуває в ремонті.");
            return;
        }

        IsUnderRepair = true;
        Console.WriteLine($"{Brand} {Model} прийнято в ремонт.");
    }

    public void FinishRepair()
    {
        if (!IsUnderRepair)
        {
            Console.WriteLine($"{Brand} {Model} зараз не в ремонті.");
            return;
        }

        IsUnderRepair = false;
        Console.WriteLine($"Ремонт {Brand} {Model} завершено.");
    }

    public virtual decimal CalculateServiceCost() => 1000m;

    // Реалізація контракту IServiceable
    public decimal GetServiceCost() => CalculateServiceCost();

    public virtual string GetInfo() =>
        $"{Brand} {Model} ({Year} р.) | Статус: {(IsUnderRepair ? "В ремонті" : "Справний")}";
}