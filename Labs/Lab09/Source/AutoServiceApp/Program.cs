using System.Text;
using AutoServiceApp.Models;

Console.OutputEncoding = Encoding.UTF8;

Customer c1 = new("Іван Петренко");
Customer c2 = new("Олена Коваль");
Customer c3 = new("Сергій Мельник");

ServiceOrder order1 = new(new Car("Toyota", "Camry", 2021, 4), c1, "Планове ТО", "Нове", 1200m);
ServiceOrder order2 = new(new Truck("MAN", "TGX", 2018, 18.5), c2, "Гальмівна система", "В роботі", 3500m);
ServiceOrder order3 = new(new Motorcycle("Yamaha", "MT-07", 2022, false), c3, "Двигун", "Завершено", 1800m);

// 1. Створення record-зведень (WorkOrderSnapshot) та record struct
WorkOrderSnapshot[] snapshots =
[
    WorkOrderAnalyzer.CreateSnapshot(order1, "ORD-2026-001", "JTNB11HK103001234", 45200),
    WorkOrderAnalyzer.CreateSnapshot(order2, "ORD-2026-002", null, 210500),
    WorkOrderAnalyzer.CreateSnapshot(order3, "ORD-2026-003", "JYARM17E5NA009876", 12400, DateTime.Now)
];

Console.WriteLine("=== 1. Зведення замовлень (record + nullable + pattern matching + діапазони) ===");
foreach (var s in snapshots)
{
    Console.WriteLine($"Замовлення: {s.OrderNumber} (префікс: {WorkOrderAnalyzer.GetOrderPrefix(s.OrderNumber)})");
    Console.WriteLine($"  Клієнт: {s.CustomerName} | Авто: {s.VehicleName} | Пробіг: {s.Mileage}");
    Console.WriteLine($"  VIN (останні 6): {WorkOrderAnalyzer.GetVinSuffix(s.Vin)}");
    Console.WriteLine($"  Вартість: {s.TotalCost} | Завершено: {WorkOrderAnalyzer.FormatCompletionDate(s)}");
    Console.WriteLine($"  Категорія: {WorkOrderAnalyzer.ClassifyOrder(s)}");
    Console.WriteLine();
}

// 2. Копіювання через вираз with та порівняння за значенням
Console.WriteLine("=== 2. Незмінність та копіювання через with ===");
WorkOrderSnapshot original = snapshots[0];
WorkOrderSnapshot updated = original with { Status = "Завершено", CompletedAt = DateTime.Now };
WorkOrderSnapshot exactCopy = original with { };

Console.WriteLine($"Оригінал == копія без змін: {original == exactCopy}");
Console.WriteLine($"Оригінал == оновлена копія: {original == updated}");
Console.WriteLine($"Новий статус копії: {updated.Status} ({WorkOrderAnalyzer.ClassifyOrder(updated)})");

// 3. Зріз масиву за допомогою діапазону (..)
Console.WriteLine("\n=== 3. Перші два замовлення (діапазон масиву [..2]) ===");
foreach (var s in snapshots[..2])
{
    Console.WriteLine($"  - {s.OrderNumber}: {s.VehicleName}");
}