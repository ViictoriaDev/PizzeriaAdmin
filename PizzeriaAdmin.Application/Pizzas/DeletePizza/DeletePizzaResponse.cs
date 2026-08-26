namespace PizzeriaAdmin.Application.Pizzas.DeletePizza
{
    public record DeletePizzaResponse(Guid Id, string Name, string Description, decimal Price, bool IsAvailable);
}
