namespace AutoServiceApp.Models;

public class Car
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
                throw new ArgumentException("Марка автомобіля не може бути порожньою.", nameof(value));
            _brand = value.Trim();
        }
    }

    public string Model
    {
        get => _model;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Модель автомобіля не може бути порожньою.", nameof(value));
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

    // Пряма зміна ззовні заборонена (private set) — лише через StartRepair() / FinishRepair()
    public bool IsUnderRepair { get; private set; }

    public Car(string brand, string model, int year)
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
            Console.WriteLine($"Автомобіль {Brand} {Model} вже перебуває в ремонті.");
            return;
        }

        IsUnderRepair = true;
        Console.WriteLine($"Автомобіль {Brand} {Model} прийнято в ремонт.");
    }

    public void FinishRepair()
    {
        if (!IsUnderRepair)
        {
            Console.WriteLine($"Автомобіль {Brand} {Model} зараз не в ремонті.");
            return;
        }

        IsUnderRepair = false;
        Console.WriteLine($"Ремонт автомобіля {Brand} {Model} завершено.");
    }

    public string GetStatusText() => IsUnderRepair ? "В ремонті" : "Справний / не в ремонті";
}