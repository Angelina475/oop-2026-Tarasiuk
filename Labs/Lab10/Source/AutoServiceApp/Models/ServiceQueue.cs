namespace AutoServiceApp.Models;

public class ServiceQueue
{
    private readonly Queue<ServiceOrder> _queue = new();

    public int Count => _queue.Count;

    public void Enqueue(ServiceOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        _queue.Enqueue(order);
    }

    public ServiceOrder? Dequeue() =>
        _queue.Count > 0 ? _queue.Dequeue() : null;

    public ServiceOrder? Peek() =>
        _queue.Count > 0 ? _queue.Peek() : null;

    // Послідовна ітерація замовлень у черзі без створення проміжної колекції
    public IEnumerable<ServiceOrder> GetOrders()
    {
        foreach (ServiceOrder order in _queue)
        {
            yield return order;
        }
    }

    // Ітератор для замовлень, у яких уже є виконані операції
    public IEnumerable<ServiceOrder> GetOrdersWithOperations()
    {
        foreach (ServiceOrder order in _queue)
        {
            if (order.Operations.Count > 0)
            {
                yield return order;
            }
        }
    }
}