using System.Text;
using AutoServiceApp.Models;

Console.OutputEncoding = Encoding.UTF8;

Customer customer1 = new("Іван Петренко");
Customer customer2 = new("Олена Коваль");

Car car = new("Toyota", "Camry", 2021, 4);
Truck truck = new("MAN", "TGX", 2018, 18.5);
Motorcycle bike = new("Yamaha", "MT-07", 2022, false);

// 1. Композиція: створення замовлень на обслуговування
ServiceOrder order1 = new(car, customer1);
order1.AddOperation("Заміна моторного масла та фільтрів");
order1.AddOperation("Комп'ютерна діагностика двигуна");

ServiceOrder order2 = new(truck, customer2);
order2.AddOperation("Регулювання гальмівної системи");
order2.AddOperation("Балансування коліс");

car.StartRepair();
order1.PrintOrderDetails();
car.FinishRepair();

Console.WriteLine();

truck.StartRepair();
order2.PrintOrderDetails();
truck.FinishRepair();

// 2. Поліморфізм на рівні інтерфейсу IServiceable
Console.WriteLine("\n=== Поліморфний розрахунок через IServiceable ===");
List<IServiceable> serviceItems = new() { car, truck, bike };

decimal totalCost = 0m;
foreach (IServiceable item in serviceItems)
{
    decimal cost = item.GetServiceCost();
    totalCost += cost;
    Console.WriteLine($"{item.GetType().Name}: {cost:F2} грн");
}

Console.WriteLine($"Загальна вартість обслуговування всіх ТЗ: {totalCost:F2} грн");