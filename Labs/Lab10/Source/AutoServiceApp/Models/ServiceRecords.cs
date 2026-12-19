namespace AutoServiceApp.Models;

// readonly record struct для типобезпечного зберігання пробігу (value type)
public readonly record struct MileageValue(int Kilometers)
{
    public override string ToString() => $"{Kilometers:N0} км";
}

// readonly record struct для грошової суми (value type)
public readonly record struct MoneyValue(decimal Amount)
{
    public override string ToString() => $"{Amount:F2} грн";
}

// Незмінний record для зведеної інформації про замовлення
public sealed record WorkOrderSnapshot(
    string OrderNumber,
    string CustomerName,
    string VehicleName,
    string? Vin,
    string Status,
    MileageValue Mileage,
    MoneyValue TotalCost,
    DateTime? CompletedAt);

public static class WorkOrderAnalyzer
{
    // Перетворення ServiceOrder у WorkOrderSnapshot
    public static WorkOrderSnapshot CreateSnapshot(
        ServiceOrder order,
        string orderNumber,
        string? vin,
        int mileageKm,
        DateTime? completedAt = null)
    {
        ArgumentNullException.ThrowIfNull(order);

        return new WorkOrderSnapshot(
            OrderNumber: orderNumber,
            CustomerName: order.Customer.Name,
            VehicleName: $"{order.Vehicle.Brand} {order.Vehicle.Model}",
            Vin: vin,
            Status: order.Status,
            Mileage: new MileageValue(mileageKm),
            TotalCost: new MoneyValue(order.TotalCost),
            CompletedAt: completedAt);
    }

    // Pattern matching (switch expression з relational та property patterns)
    public static string ClassifyOrder(WorkOrderSnapshot snapshot) =>
        (snapshot.Status, snapshot.TotalCost.Amount) switch
        {
            ("Завершено", >= 5000m) => "Преміум-ремонт (виконано)",
            ("Завершено", _) => "Стандартний ремонт (виконано)",
            ("В роботі", >= 4000m) => "Складний ремонт у процесі",
            ("В роботі", _) => "Поточне обслуговування",
            ("Нове", >= 3000m) => "Очікує узгодження кошторису",
            ("Нове", _) => "Очікує взяття в роботу",
            _ => "Невідомий статус замовлення"
        };

    // Безпечне опрацювання nullable-дати завершення ремонту
    public static string FormatCompletionDate(WorkOrderSnapshot snapshot) =>
        snapshot.CompletedAt is DateTime date
            ? date.ToString("dd.MM.yyyy HH:mm")
            : "Ще не завершено";

    // Безпечне опрацювання nullable VIN та виділення частини коду за допомогою діапазону (..)
    public static string GetVinSuffix(string? vin) =>
        vin is { Length: >= 6 } code
            ? code[^6..] // останні 6 символів VIN (індекс з кінця)
            : "VIN відсутній або занадто короткий";

    // Виділення префікса номера замовлення через діапазон (..)
    public static string GetOrderPrefix(string orderNumber) =>
        orderNumber.Length >= 3 ? orderNumber[..3] : orderNumber;
}