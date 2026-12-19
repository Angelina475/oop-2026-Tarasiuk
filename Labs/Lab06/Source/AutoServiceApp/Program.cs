using System.Text;
using AutoServiceApp.Models;

Console.OutputEncoding = Encoding.UTF8;

// 1. Generic-репозиторій для автомобілів
Console.WriteLine("=== 1.Список автомобілів ===");
Repository<Car> carRepository = new();
Car car1 = new("Toyota", "Camry", 2021, 4);
Car car2 = new("Volkswagen", "Golf", 2019, 5);
Car car3 = new("BMW", "X5", 2023, 5);

carRepository.Add(car1);
carRepository.Add(car2);
carRepository.Add(car3);

Console.WriteLine($"Усього автомобілів у репозиторії: {carRepository.Count}");
Console.WriteLine("Автомобілі 2020+ року:");
foreach (Car car in carRepository.Find(c => c.Year >= 2020))
{
    Console.WriteLine($"  - {car.GetInfo()}");
}

// 2. Доступу за державним номером
Console.WriteLine("\n=== 2. Пошук автомобіля за державним номером ===");
Dictionary<string, Car> carsByPlate = new()
{
    ["BC1234AA"] = car1,
    ["AA5678BB"] = car2,
    ["KA9012CC"] = car3
};

string searchPlate = "AA5678BB";
if (carsByPlate.TryGetValue(searchPlate, out Car? foundCar))
{
    Console.WriteLine($"Знайдено за номером {searchPlate}: {foundCar.GetInfo()}");
}
else
{
    Console.WriteLine($"Автомобіль з номером {searchPlate} не знайдено.");
}

// 3. Черга на обслуговування та ітерація через yield return
Console.WriteLine("\n=== 3. Черга на обслуговування ===");
Customer customer1 = new("Іван Петренко");
Customer customer2 = new("Олена Коваль");
Customer customer3 = new("Сергій Мельник");

ServiceOrder order1 = new(car1, customer1);
order1.AddOperation("Заміна масла та фільтрів");

ServiceOrder order2 = new(car2, customer2);
order2.AddOperation("Діагностика ходової");

ServiceOrder order3 = new(car3, customer3); // ще без операцій

ServiceQueue serviceQueue = new();
serviceQueue.Enqueue(order1);
serviceQueue.Enqueue(order2);
serviceQueue.Enqueue(order3);

Console.WriteLine($"У черзі замовлень: {serviceQueue.Count}");
Console.WriteLine("Перегляд черги через GetOrders() (yield return):");
foreach (ServiceOrder order in serviceQueue.GetOrders())
{
    Console.WriteLine($"  - {order.Customer.Name} | {order.Vehicle.Brand} {order.Vehicle.Model} | Операцій: {order.Operations.Count}");
}

Console.WriteLine("\nЗамовлення з доданими операціями:");
foreach (ServiceOrder order in serviceQueue.GetOrdersWithOperations())
{
    Console.WriteLine($"  - {order.Customer.Name} ({order.Vehicle.Brand} {order.Vehicle.Model})");
}

Console.WriteLine("\nОбробка першого замовлення з черги:");
ServiceOrder? nextOrder = serviceQueue.Dequeue();
if (nextOrder is not null)
{
    nextOrder.Vehicle.StartRepair();
    nextOrder.PrintOrderDetails();
    nextOrder.Vehicle.FinishRepair();
}
Console.WriteLine($"Залишилося замовлень у черзі: {serviceQueue.Count}");