namespace AutoServiceApp.Models;

public sealed class OrderStatusChangedEventArgs : EventArgs
{
    public string OldStatus { get; }
    public string NewStatus { get; }
    public DateTime ChangedAt { get; }

    public OrderStatusChangedEventArgs(string oldStatus, string newStatus)
    {
        OldStatus = oldStatus;
        NewStatus = newStatus;
        ChangedAt = DateTime.Now;
    }
}