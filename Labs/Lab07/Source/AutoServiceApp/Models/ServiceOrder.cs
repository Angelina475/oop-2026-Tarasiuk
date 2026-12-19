namespace AutoServiceApp.Models;

public class ServiceOrder
{
    private readonly List<string> _operations = new();

    public Vehicle Vehicle { get; }
    public Customer Customer { get; }
    public string RepairType { get; set; }
    public string Status { get; set; }
    public decimal AdditionalCost { get; set; }
    public decimal TotalCost => Vehicle.GetServiceCost() + AdditionalCost;
    public IReadOnlyList<string> Operations => _operations.AsReadOnly();

    public ServiceOrder(
        Vehicle vehicle,
        Customer customer,
        string repairType = "Планове ТО",
        string status = "Нове",
        decimal additionalCost = 0m)
    {
        Vehicle = vehicle ?? throw new ArgumentNullException(nameof(vehicle));
        Customer = customer ?? throw new ArgumentNullException(nameof(customer));
        RepairType = string.IsNullOrWhiteSpace(repairType) ? "Планове ТО" : repairType.Trim();
        Status = string.IsNullOrWhiteSpace(status) ? "Нове" : status.Trim();
        AdditionalCost = additionalCost >= 0 ? additionalCost : 0m;
    }

    public void AddOperation(string operation)
    {
        if (string.IsNullOrWhiteSpace(operation))
            throw new ArgumentException("Назва операції не може бути порожньою.", nameof(operation));
        _operations.Add(operation.Trim());
    }

    public void PrintOrderDetails()
    {
        Console.WriteLine($"=== Замовлення на обслуговування ===");
        Console.WriteLine($"Власник: {Customer.Name}");
        Console.WriteLine($"Транспорт: {Vehicle.GetInfo()}");
        Console.WriteLine($"Тип ремонту: {RepairType} | Статус: {Status}");
        Console.WriteLine("Виконані операції:");

        if (_operations.Count == 0)
        {
            Console.WriteLine("  (операції ще не додані)");
        }
        else
        {
            foreach (string op in _operations)
            {
                Console.WriteLine($"  - {op}");
            }
        }

        Console.WriteLine($"Загальна вартість: {TotalCost:F2} грн");
    }
}