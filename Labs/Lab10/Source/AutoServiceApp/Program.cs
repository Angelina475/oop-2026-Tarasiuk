using System.Text;
using AutoServiceApp.Models;

Console.OutputEncoding = Encoding.UTF8;

Customer c1 = new("Іван Петренко");
Car car1 = new("Toyota", "Camry", 2021, 4);

// 1. Перевірка валідації вхідних даних (стандартні винятки)
Console.WriteLine("=== 1. Перевірка вхідних даних (некоректні аргументи) ===");
try
{
    _ = new ServiceOrder(car1, c1, registrationPlate: "A1", mileageKm: 50000);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"[ArgumentException] {ex.Message}");
}

try
{
    _ = new ServiceOrder(car1, c1, registrationPlate: "BC1234AA", mileageKm: -150);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"[ArgumentOutOfRangeException] {ex.Message}");
}

// 2. Коректне створення замовлення та перевірка власного винятку
Console.WriteLine("\n=== 2. Перевірка переходу статусу (власний виняток) ===");
ServiceOrder order = new(car1, c1, "BC1234AA", 45000, "Планове ТО", "Нове", 1200m);

// Недопустимий перехід: "Нове" -> "Завершено" (оминаючи "В роботі")
bool completed = RepairCompletionService.TryCompleteOrder(order);
Console.WriteLine($"Результат: {completed} | Поточний статус замовлення: {order.Status}");

// 3. Коректний сценарій: "Нове" -> "В роботі" -> "Завершено"
Console.WriteLine("\n=== 3. Коректний сценарій завершення ремонту ===");
order.ChangeStatus("В роботі");
car1.StartRepair();
completed = RepairCompletionService.TryCompleteOrder(order);
Console.WriteLine($"Результат: {completed} | Поточний статус замовлення: {order.Status}");

// 4. Спроба повторного завершення вже завершеного замовлення
Console.WriteLine("\n=== 4. Повторна спроба завершити замовлення ===");
RepairCompletionService.TryCompleteOrder(order);