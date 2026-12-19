namespace AutoServiceApp.Models;

public static class VehicleHelpers
{
    // Підзадача 2: узагальнений метод вибору одного з двох об'єктів за порівнюваним полем
    public static T ChooseBy<T, TKey>(T first, T second, Func<T, TKey> selector)
        where TKey : IComparable<TKey>
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(selector);

        return selector(first).CompareTo(selector(second)) >= 0
            ? first
            : second;
    }

    // Підзадача 3: узагальнений метод опису з обмеженням where T : Vehicle
    public static string DescribeVehicle<T>(T vehicle)
        where T : Vehicle
    {
        ArgumentNullException.ThrowIfNull(vehicle);
        return $"{vehicle.Brand} {vehicle.Model}, {vehicle.Year} р. (вартість ТО: {vehicle.CalculateServiceCost():F2} грн)";
    }
}