using System.Text;
using AutoServiceApp.Models;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("=== Створення коректних об'єктів ===");
Car car1 = new("Toyota", "Camry", 2021);
Car car2 = new("Volkswagen", "Golf", 2019);

Customer customer1 = new("Іван Петренко");
Customer customer2 = new("Олена Коваль");

Console.WriteLine($"Автомобіль 1: {car1.Brand} {car1.Model}, {car1.Year} р. | Статус: {car1.GetStatusText()} | Власник: {customer1.Name}");
Console.WriteLine($"Автомобіль 2: {car2.Brand} {car2.Model}, {car2.Year} р. | Статус: {car2.GetStatusText()} | Власник: {customer2.Name}");

Console.WriteLine("\n=== Керування станом автомобіля ===");
car1.StartRepair();
Console.WriteLine($"Статус {car1.Brand} {car1.Model}: {car1.GetStatusText()}");

// Повторна спроба відправити в ремонт
car1.StartRepair();

car1.FinishRepair();
Console.WriteLine($"Статус {car1.Brand} {car1.Model}: {car1.GetStatusText()}");

// Спроба завершити ремонт, коли авто вже не в ремонті
car1.FinishRepair();

// Пряма зміна стану заборонена компілятором:
// car1.IsUnderRepair = true; // Помилка компіляції!

Console.WriteLine("\n=== Перевірка валідації (некоректні дані) ===");
try
{
    car1.Year = 1700;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Помилка року: {ex.Message}");
}

try
{
    car1.Brand = "   ";
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Помилка марки: {ex.Message}");
}

try
{
    customer1.Name = "";
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Помилка імені власника: {ex.Message}");
}