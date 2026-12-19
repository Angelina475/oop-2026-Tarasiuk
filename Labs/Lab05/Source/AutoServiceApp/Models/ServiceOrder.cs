namespace AutoServiceApp.Models;

public class ServiceOrder
{
    private readonly List<string> _operations = new();

    public Vehicle Vehicle { get; }
    public Customer Customer { get; }
    public IReadOnlyList<string> Operations => _operations.AsReadOnly();

    public ServiceOrder(Vehicle vehicle, Customer customer)
    {
        Vehicle = vehicle ?? throw new ArgumentNullException(nameof(vehicle));
        Customer = customer ?? throw new ArgumentNullException(nameof(customer));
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

        Console.WriteLine($"Базова вартість обслуговування: {Vehicle.GetServiceCost():F2} грн");
    }
}