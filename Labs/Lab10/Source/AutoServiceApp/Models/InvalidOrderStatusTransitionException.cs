namespace AutoServiceApp.Models;

public sealed class InvalidOrderStatusTransitionException : Exception
{
    public string CurrentStatus { get; }
    public string AttemptedStatus { get; }

    public InvalidOrderStatusTransitionException(string currentStatus, string attemptedStatus)
        : base($"Недопустимий перехід статусу замовлення: з \"{currentStatus}\" у \"{attemptedStatus}\".")
    {
        CurrentStatus = currentStatus;
        AttemptedStatus = attemptedStatus;
    }
}