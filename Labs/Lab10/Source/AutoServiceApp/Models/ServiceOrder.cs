namespace AutoServiceApp.Models;

public class ServiceOrder
{
    private readonly List<string> _operations = new();
    private string _status;

    public event EventHandler<OrderStatusChangedEventArgs>? StatusChanged;

    public Vehicle Vehicle { get; }
    public Customer Customer { get; }
    public string RegistrationPlate { get; }
    public int MileageKm { get; }
    public string RepairType { get; set; }
    public string Status
    {
        get => _status;
        private set => _status = value;
    }
    public decimal AdditionalCost { get; private set; }
    public decimal TotalCost => Vehicle.GetServiceCost() + AdditionalCost;
    public IReadOnlyList<string> Operations => _operations.AsReadOnly();

    public ServiceOrder(
        Vehicle vehicle,
        Customer customer,
        string registrationPlate = "AA0000AA",
        int mileageKm = 0,
        string repairType = "Планове ТО",
        string status = "Нове",
        decimal additionalCost = 0m)
    {
        ArgumentNullException.ThrowIfNull(vehicle);
        ArgumentNullException.ThrowIfNull(customer);

        if (string.IsNullOrWhiteSpace(registrationPlate) || registrationPlate.Trim().Length < 4)
            throw new ArgumentException(
                "Реєстраційний номер має містити щонайменше 4 символи.",
                nameof(registrationPlate));

        if (mileageKm < 0 || mileageKm > 2_000_000)
            throw new ArgumentOutOfRangeException(
                nameof(mileageKm),
                "Пробіг має бути в межах від 0 до 2 000 000 км.");

        if (additionalCost < 0)
            throw new ArgumentOutOfRangeException(
                nameof(additionalCost),
                "Вартість додаткових робіт не може бути від'ємною.");

        Vehicle = vehicle;
        Customer = customer;
        RegistrationPlate = registrationPlate.Trim().ToUpperInvariant();
        MileageKm = mileageKm;
        RepairType = string.IsNullOrWhiteSpace(repairType) ? "Планове ТО" : repairType.Trim();
        _status = string.IsNullOrWhiteSpace(status) ? "Нове" : status.Trim();
        AdditionalCost = additionalCost;
    }

    public void UpdateAdditionalCost(decimal newCost)
    {
        if (newCost < 0)
            throw new ArgumentOutOfRangeException(
                nameof(newCost),
                "Вартість додаткових робіт не може бути від'ємною.");

        AdditionalCost = newCost;
    }

    public void ChangeStatus(string newStatus)
    {
        if (string.IsNullOrWhiteSpace(newStatus))
            throw new ArgumentException("Новий статус не може бути порожнім.", nameof(newStatus));

        string trimmed = newStatus.Trim();
        if (_status == trimmed)
            return;

        // Дозволені переходи:
        // "Нове" -> "В роботі"
        // "В роботі" -> "Завершено"
        // Інші переходи заборонені!
        bool isValidTransition = (_status, trimmed) switch
        {
            ("Нове", "В роботі") => true,
            ("В роботі", "Завершено") => true,
            _ => false
        };

        if (!isValidTransition)
            throw new InvalidOrderStatusTransitionException(_status, trimmed);

        // Зміна стану відбувається лише ПІСЛЯ всіх перевірок
        string oldStatus = _status;
        _status = trimmed;

        StatusChanged?.Invoke(this, new OrderStatusChangedEventArgs(oldStatus, trimmed));
    }

    public void AddOperation(string operation)
    {
        if (string.IsNullOrWhiteSpace(operation))
            throw new ArgumentException("Назва операції не може бути порожньою.", nameof(operation));
        _operations.Add(operation.Trim());
    }
}