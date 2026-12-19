using System.Text;
using AutoServiceApp.Models;

Console.OutputEncoding = Encoding.UTF8;

Car car1 = new("Toyota", "Camry", 2021, 4);
Car car2 = new("Volkswagen", "Golf", 2019, 5);
Truck truck = new("MAN", "TGX", 2018, 18.5);
Motorcycle bike = new("Yamaha", "MT-07", 2022, false);

// 1. Використання OperationResult<T>
Console.WriteLine("=== 1. Результат операції (OperationResult<T>) ===");
OperationResult<Car> checkCarResult = car1.Year >= 2015
    ? OperationResult<Car>.Success(car1, "Автомобіль пройшов первинну перевірку.")
    : OperationResult<Car>.Failure("Автомобіль занадто старий для стандартного обслуговування.");

Console.WriteLine($"Успіх: {checkCarResult.IsSuccess} | {checkCarResult.Message}");
if (checkCarResult.IsSuccess && checkCarResult.Value is not null)
{
    Console.WriteLine($"Об'єкт: {VehicleHelpers.DescribeVehicle(checkCarResult.Value)}");
}

OperationResult<Truck> failedTruckResult =
    OperationResult<Truck>.Failure("Відмова: недостатньо вільних боксів для вантажівки.");
Console.WriteLine($"Успіх: {failedTruckResult.IsSuccess} | {failedTruckResult.Message}");

// 2. Використання узагальненого методу ChooseBy<T, TKey>
Console.WriteLine("\n=== 2. Вибір транспортного засобу (ChooseBy<T, TKey>) ===");
Car newerCar = VehicleHelpers.ChooseBy(car1, car2, c => c.Year);
Console.WriteLine($"Новіше авто: {VehicleHelpers.DescribeVehicle(newerCar)}");

Vehicle moreExpensiveService = VehicleHelpers.ChooseBy<Vehicle, decimal>(
    car1,
    truck,
    v => v.CalculateServiceCost());
Console.WriteLine($"Дорожче обслуговування: {VehicleHelpers.DescribeVehicle(moreExpensiveService)}");

// 3. Використання обмеження where T : Vehicle
Console.WriteLine("\n=== 3. Опис через DescribeVehicle<T> (where T : Vehicle) ===");
Console.WriteLine(VehicleHelpers.DescribeVehicle(car1));
Console.WriteLine(VehicleHelpers.DescribeVehicle(truck));
Console.WriteLine(VehicleHelpers.DescribeVehicle(bike));