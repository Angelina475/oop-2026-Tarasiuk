namespace AutoServiceApp.Models;

public class Customer
{
    private string _name = string.Empty;

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Ім'я власника не може бути порожнім.", nameof(value));
            _name = value.Trim();
        }
    }

    public Customer(string name)
    {
        Name = name;
    }
}