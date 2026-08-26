namespace PizzeriaAdmin.Requests.Pizzas
{
    public record CreatePizzaRequest(string Name, string Description, decimal Price, bool IsAvailable);
}
