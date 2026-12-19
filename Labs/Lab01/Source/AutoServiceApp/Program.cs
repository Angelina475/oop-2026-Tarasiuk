using System.Text;
using AutoServiceApp.Models;

Console.OutputEncoding = Encoding.UTF8;

Car car1 = new() { Brand = "Toyota", Model = "Camry", Year = 2021 };
Car car2 = new() { Brand = "Volkswagen", Model = "Golf", Year = 2019 };

Customer customer1 = new() { Name = "Іван Петренко" };
Customer customer2 = new() { Name = "Олена Коваль" };

Console.WriteLine("Автомобілі:");
Console.WriteLine($"{car1.Brand} {car1.Model}, {car1.Year} р.");
Console.WriteLine($"{car2.Brand} {car2.Model}, {car2.Year} р.");

Console.WriteLine("\nВласники:");
Console.WriteLine(customer1.Name);
Console.WriteLine(customer2.Name);