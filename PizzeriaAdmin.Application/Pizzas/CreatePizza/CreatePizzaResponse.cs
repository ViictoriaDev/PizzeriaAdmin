namespace PizzeriaAdmin.Application.Pizzas.CreatePizza
{
    public record CreatePizzaResponse(
        Guid Id,
        string Name,
        string Descrption,
        decimal Price,
        bool IsAvailable,
        DateTime CreatedAt
    );
}