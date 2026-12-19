using System.Text;
using AutoServiceApp.Models;

Console.OutputEncoding = Encoding.UTF8;

Customer c1 = new("Іван Петренко");
Customer c2 = new("Олена Коваль");
Customer c3 = new("Сергій Мельник");
Customer c4 = new("Марія Бондар");
Customer c5 = new("Андрій Ткаченко");

List<ServiceOrder> orders = new()
{
    new ServiceOrder(new Car("Toyota", "Camry", 2021, 4), c1, "Планове ТО", "Завершено", 1200m),
    new ServiceOrder(new Truck("MAN", "TGX", 2018, 18.5), c2, "Гальмівна система", "В роботі", 3500m),
    new ServiceOrder(new Car("Volkswagen", "Golf", 2019, 5), c3, "Планове ТО", "В роботі", 900m),
    new ServiceOrder(new Motorcycle("Yamaha", "MT-07", 2022, false), c4, "Двигун", "Нове", 1800m),
    new ServiceOrder(new Car("BMW", "X5", 2023, 5), c5, "Двигун", "Завершено", 4500m)
};

// 1. Фільтрація та сортування (методний синтаксис LINQ)
Console.WriteLine("=== 1. Замовлення зі статусом 'В роботі' або 'Завершено' (відсортовані за вартістю) ===");
var filteredOrders = orders
    .Where(o => o.Status == "В роботі" || o.Status == "Завершено")
    .OrderByDescending(o => o.TotalCost);

foreach (var order in filteredOrders)
{
    Console.WriteLine($"  - {order.Customer.Name} | {order.Vehicle.Brand} {order.Vehicle.Model} | {order.Status} | {order.TotalCost:F2} грн");
}

// 2. Проєкція даних через Select (запитний синтаксис LINQ)
Console.WriteLine("\n=== 2. Проєкція замовлень (клієнт, авто, сума ремонту) ===");
var orderSummaries =
    from o in orders
    orderby o.TotalCost
    select new
    {
        Client = o.Customer.Name,
        Vehicle = $"{o.Vehicle.Brand} {o.Vehicle.Model}",
        RepairType = o.RepairType,
        Cost = o.TotalCost
    };

foreach (var item in orderSummaries)
{
    Console.WriteLine($"  - Клієнт: {item.Client} | Авто: {item.Vehicle} | Тип: {item.RepairType} | Сума: {item.Cost:F2} грн");
}

// 3. Групування за типом ремонту та агрегування (Count, Sum)
Console.WriteLine("\n=== 3. Групування за типом ремонту ===");
var groupedByRepairType = orders
    .GroupBy(o => o.RepairType)
    .Select(g => new
    {
        RepairType = g.Key,
        Count = g.Count(),
        TotalSum = g.Sum(o => o.TotalCost)
    });

foreach (var group in groupedByRepairType)
{
    Console.WriteLine($"  - {group.RepairType}: кількість = {group.Count}, загальна вартість = {group.TotalSum:F2} грн");
}

// 4. Відкладене виконання vs негайна матеріалізація (ToList)
Console.WriteLine("\n=== 4. Відкладене виконання та ToList() ===");
var deferredQuery = orders.Where(o => o.RepairType == "Планове ТО");
var materializedList = deferredQuery.ToList(); // виконується одразу зараз

// Додаємо нове замовлення ПІСЛЯ створення запиту
orders.Add(new ServiceOrder(new Car("Skoda", "Octavia", 2020, 5), new Customer("Дмитро Савченко"), "Планове ТО", "Нове", 800m));

Console.WriteLine($"Кількість у матеріалізованому списку (ToList): {materializedList.Count}");
Console.WriteLine($"Кількість у відкладеному запиті (виконався заново): {deferredQuery.Count()}");