using System.Text;
using AutoServiceApp.Models;

Console.OutputEncoding = Encoding.UTF8;

Customer c1 = new("Іван Петренко");
Customer c2 = new("Олена Коваль");
Customer c3 = new("Сергій Мельник");

ServiceOrder order1 = new(new Car("Toyota", "Camry", 2021, 4), c1, "Планове ТО", "Нове", 1200m);
ServiceOrder order2 = new(new Truck("MAN", "TGX", 2018, 18.5), c2, "Гальмівна система", "В роботі", 3500m);
ServiceOrder order3 = new(new Motorcycle("Yamaha", "MT-07", 2022, false), c3, "Двигун", "Нове", 1800m);

List<ServiceOrder> allOrders = new() { order1, order2, order3 };

ServiceQueueManager queueManager = new();
queueManager.AddOrder(order1);
queueManager.AddOrder(order2);
queueManager.AddOrder(order3);

Console.WriteLine($"Активних замовлень у черзі: {queueManager.ActiveQueue.Count}\n");

// 1. Пошук через Predicate<ServiceOrder>
Console.WriteLine("=== 1. Пошук замовлень за вартістю (> 3000 грн) ===");
Predicate<ServiceOrder> isExpensive = o => o.TotalCost > 3000m;
List<ServiceOrder> expensiveOrders = ServiceQueueManager.FilterOrders(allOrders, isExpensive);

foreach (var o in expensiveOrders)
{
    Console.WriteLine($"  - {o.Customer.Name} | {o.Vehicle.Brand} {o.Vehicle.Model} | {o.TotalCost:F2} грн");
}

// 2. Зміна статусів (виклик події StatusChanged та оновлення черги підписником)
Console.WriteLine("\n=== 2. Зміна статусу замовлень (події) ===");
order1.ChangeStatus("В роботі");
order2.ChangeStatus("Завершено"); // автоматично видалиться з активної черги
Console.WriteLine($"Залишилося активних замовлень у черзі: {queueManager.ActiveQueue.Count}");

// 3. Обчислення загальної вартості вибраних замовлень за допомогою лямбда-виразу
Console.WriteLine("\n=== 3. Розрахунок загальної вартості (лямбда-вираз) ===");
Func<IEnumerable<ServiceOrder>, decimal> calculateTotal = list => list.Sum(o => o.TotalCost);

List<ServiceOrder> inProgressOrders = ServiceQueueManager.FilterOrders(allOrders, o => o.Status == "В роботі");
Console.WriteLine($"Вартість замовлень зі статусом 'В роботі': {calculateTotal(inProgressOrders):F2} грн");
Console.WriteLine($"Загальна вартість усіх замовлень: {calculateTotal(allOrders):F2} грн");