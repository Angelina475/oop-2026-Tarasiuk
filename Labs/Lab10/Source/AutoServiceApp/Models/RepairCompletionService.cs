namespace AutoServiceApp.Models;

public static class RepairCompletionService
{
    public static bool TryCompleteOrder(ServiceOrder order)
    {
        bool isProcessing = true;

        try
        {
            ArgumentNullException.ThrowIfNull(order);

            order.ChangeStatus("Завершено");
            order.Vehicle.FinishRepair();

            Console.WriteLine($"[Успіх] Замовлення {order.RegistrationPlate} ({order.Customer.Name}) завершено.");
            return true;
        }
        catch (InvalidOrderStatusTransitionException ex)
        {
            Console.WriteLine($"[Помилка статусу] {ex.Message} Поточний стан замовлення збережено.");
            return false;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"[Помилка даних] {ex.Message}");
            return false;
        }
        finally
        {
            isProcessing = false;
            Console.WriteLine($"[finally] Обробку замовлення завершено (isProcessing = {isProcessing}).");
        }
    }
}