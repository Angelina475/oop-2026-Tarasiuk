using System.Text;
using AutoServiceApp.Models;

Console.OutputEncoding = Encoding.UTF8;

List<Vehicle> vehicles = new()
{
    new Car("Toyota", "Camry", 2021, 4),
    new Truck("MAN", "TGX", 2018, 18.5),
    new Motorcycle("Yamaha", "MT-07", 2022, false),
    new Motorcycle("Dnepr", "MT-11", 1990, true)
};

static void ProcessServiceQueue(List<Vehicle> serviceQueue)
{
    decimal totalRevenue = 0m;

    Console.WriteLine("=== Поліморфна обробка черги на обслуговування ===\n");
    foreach (Vehicle vehicle in serviceQueue)
    {
        vehicle.StartRepair();
        decimal cost = vehicle.CalculateServiceCost();
        totalRevenue += cost;

        Console.WriteLine(vehicle.GetInfo());
        Console.WriteLine($"Вартість обслуговування: {cost:F2} грн");
        vehicle.FinishRepair();
        Console.WriteLine(new string('-', 55));
    }

    Console.WriteLine($"Загальна очікувана виручка автосервісу: {totalRevenue:F2} грн");
}

ProcessServiceQueue(vehicles);