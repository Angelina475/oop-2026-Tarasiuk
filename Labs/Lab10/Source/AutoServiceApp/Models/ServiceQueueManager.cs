namespace AutoServiceApp.Models;

public class ServiceQueueManager
{
    private readonly List<ServiceOrder> _activeQueue = new();

    public IReadOnlyList<ServiceOrder> ActiveQueue => _activeQueue.AsReadOnly();

    public void AddOrder(ServiceOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        _activeQueue.Add(order);
        order.StatusChanged += HandleOrderStatusChanged;
    }

    public void Unsubscribe(ServiceOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        order.StatusChanged -= HandleOrderStatusChanged;
    }

    // Обробник події зміни статусу замовлення
    private void HandleOrderStatusChanged(object? sender, OrderStatusChangedEventArgs e)
    {
        if (sender is not ServiceOrder order)
            return;

        Console.WriteLine(
            $"[Подія] {order.Vehicle.Brand} {order.Vehicle.Model} ({order.Customer.Name}): " +
            $"статус змінено \"{e.OldStatus}\" -> \"{e.NewStatus}\" ({e.ChangedAt:HH:mm:ss})");

        if (e.NewStatus == "Завершено")
        {
            _activeQueue.Remove(order);
            Unsubscribe(order);
            Console.WriteLine($"[Черга] Замовлення для {order.Customer.Name} видалено з активної черги.");
        }
    }

    // Пошук замовлень за переданим Predicate<ServiceOrder>
    public static List<ServiceOrder> FilterOrders(
        IEnumerable<ServiceOrder> orders,
        Predicate<ServiceOrder> condition)
    {
        ArgumentNullException.ThrowIfNull(orders);
        ArgumentNullException.ThrowIfNull(condition);

        return orders.Where(order => condition(order)).ToList();
    }
}