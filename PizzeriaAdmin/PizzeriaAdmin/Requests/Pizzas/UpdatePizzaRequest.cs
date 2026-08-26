namespace PizzeriaAdmin.Requests.Pizzas
{
    public record UpdatePizzaRequest(string Name, string Description, decimal Price, bool IsAvailable);
}
